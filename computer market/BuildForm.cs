using computer_market.Domain;

namespace computer_market;

internal sealed class BuildForm : Form
{
    private static readonly ComponentCategory[] Slots =
    [
        ComponentCategory.CPU, ComponentCategory.Motherboard, ComponentCategory.RAM,
        ComponentCategory.GPU, ComponentCategory.Storage, ComponentCategory.Case,
        ComponentCategory.CpuCooler, ComponentCategory.PowerSupply
    ];

    private readonly IReadOnlyList<Component> _catalog;
    private readonly IReadOnlyDictionary<int, Image?> _images;
    private readonly TableLayoutPanel _slots = new() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1 };
    private readonly decimal _budget;
    private readonly Label _price = MarketStyle.Title("");
    private readonly Label _status = new() { AutoSize = true, MaximumSize = new Size(245, 0) };
    private readonly Label _warnings = new()
    {
        AutoSize = true, MaximumSize = new Size(245, 0), ForeColor = MarketStyle.Warning
    };
    private PCbuild _build;
    private readonly Button _rebuild = MarketStyle.Button("Подбор под процессор");
    private readonly BuildProfile _profile;

    public BuildForm(IReadOnlyList<Component> catalog, IReadOnlyDictionary<int, Image?> images, PCbuild build, BuildProfile profile, decimal budget)
    {
        _catalog = catalog;
        _images = images;
        _build = build;
        _profile = profile;
        _budget = budget;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Text = "Конфигуратор ПК";
        BackColor = MarketStyle.Sand;
        ForeColor = MarketStyle.Navy;
        ClientSize = new Size(1030, 690);
        MinimumSize = new Size(790, 495);
        StartPosition = FormStartPosition.CenterParent;

        var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var header = new Panel { Dock = DockStyle.Fill, BackColor = MarketStyle.Navy, Margin = Padding.Empty };
        var title = MarketStyle.Title("Конфигуратор ПК", MarketStyle.Cream);
        title.Location = new Point(22, 16);
        header.Controls.Add(title);
        page.Controls.Add(header, 0, 0);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(15) };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 275));
        var list = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        list.Controls.Add(_slots);
        body.Controls.Add(list, 0, 0);

        var sidebar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            AutoScroll = true, BackColor = MarketStyle.Cream, Padding = new Padding(13), Margin = new Padding(10, 0, 0, 0)
        };
        var save = MarketStyle.Button("Сохранить сборку", true);
        _rebuild.MaximumSize = new Size(233, 0);
        _rebuild.Padding = new Padding(6, 3, 6, 3);
        save.Click += (_, _) => SaveBuild();
        _rebuild.Click += (_, _) => RebuildForCpu();
        sidebar.Controls.AddRange([
            new Label { Text = BuildSetupForm.NameOf(_profile), AutoSize = true },
            new Label { Text = $"Бюджет: {_budget:N0} ₽", AutoSize = true },
            save, _rebuild,
            new Label { Text = "Стоимость сборки", AutoSize = true, Margin = new Padding(3, 18, 3, 3) },
            _price, _status, _warnings
        ]);
        body.Controls.Add(sidebar, 1, 0);
        page.Controls.Add(body, 0, 1);
        Controls.Add(page);
        RefreshBuild();
    }

    private bool IntegratedGraphics => _build.Components.Any(p => p.Category == ComponentCategory.CPU && p.HasIntegratedGraphics);

    private void RebuildForCpu()
    {
        var cpu = _build.Components.FirstOrDefault(part => part.Category == ComponentCategory.CPU);
        if (cpu is null)
            return;

        var result = BuildSelector.FindBest(_catalog, _budget, _profile, requiredCpu: cpu);
        if (result is null)
        {
            MessageBox.Show(this, $"Для {cpu.Name} нет полной совместимой сборки в бюджете {_budget:N0} ₽.",
                "Подбор под процессор", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(this, $"Оставить {cpu.Name} и поставить остальные детали из нового подбора за {result.TotalPrice:N0} ₽?",
                "Подбор под процессор", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        _build = result;
        RefreshBuild();
    }

    private void SaveBuild()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Текстовый файл (*.txt)|*.txt",
            DefaultExt = "txt", AddExtension = true, FileName = "Сборка ПК.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var lines = new List<string>
        {
            "Компьютерный рынок — сборка ПК",
            $"Профиль: {BuildSetupForm.NameOf(_profile)}",
            $"Бюджет: {_budget:N2} ₽",
            ""
        };
        var parts = _build.Components.ToDictionary(part => part.Category);
        foreach (var category in Slots)
        {
            string item = parts.TryGetValue(category, out var part)
                ? $"{part.Name} — {part.Price:N2} ₽"
                : category == ComponentCategory.GPU && IntegratedGraphics ? "Встроенная графика" : "Не выбрано";
            lines.Add($"{MarketStyle.Category(category)}: {item}");
        }
        lines.Add("");
        lines.Add($"Итого: {_build.TotalPrice:N2} ₽");
        if (_build.TotalPrice > _budget)
            lines.Add($"Сверх бюджета: {_build.TotalPrice - _budget:N2} ₽");
        if (_build.Components.Count > 0 && _build.RequiredPowerWatts is long watts)
            lines.Add($"Мощность БП по расчёту: {watts:N0} Вт");
        lines.AddRange(BuildWarnings());

        try
        {
            File.WriteAllLines(dialog.FileName, lines, new System.Text.UTF8Encoding(true));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, error.Message, "Не удалось сохранить сборку", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshBuild()
    {
        _slots.SuspendLayout();
        while (_slots.Controls.Count > 0)
            _slots.Controls[0].Dispose();
        _slots.RowStyles.Clear();
        _slots.RowCount = Slots.Length;
        var parts = _build.Components.ToDictionary(part => part.Category);

        foreach (var category in Slots)
        {
            parts.TryGetValue(category, out var part);
            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0, 0, 7, 7),
                Padding = new Padding(8), BackColor = MarketStyle.Cream
            };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var image = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
            if (part is not null)
                image.Image = _images.GetValueOrDefault(part.Id);
            card.Controls.Add(image, 0, 0);

            var details = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false
            };
            details.Controls.Add(new Label { Text = MarketStyle.Category(category), AutoSize = true });
            if (part is not null)
            {
                details.Controls.Add(new Label { Text = part.Name, AutoSize = true });
                details.Controls.Add(new Label { Text = $"{part.Price:N0} ₽", AutoSize = true, Font = MarketStyle.Emphasis });
            }
            else
            {
                bool usesIntegrated = category == ComponentCategory.GPU && IntegratedGraphics;
                details.Controls.Add(new Label
                {
                    Text = usesIntegrated ? "Встроенная графика" : "Компонент не выбран",
                    ForeColor = usesIntegrated ? MarketStyle.Navy : MarketStyle.Warning,
                    AutoSize = true
                });
            }
            card.Controls.Add(details, 1, 0);

            var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Right, Margin = Padding.Empty };
            var choose = MarketStyle.Button(part is null ? "Выбрать" : "Заменить", part is null);
            choose.Padding = new Padding(6, 2, 6, 2);
            choose.Click += (_, _) => ChoosePart(category, part);
            actions.Controls.Add(choose);
            if (part is not null)
            {
                var remove = MarketStyle.Button("×");
                remove.Padding = new Padding(2);
                remove.AutoSize = false;
                remove.Size = new Size(32, choose.GetPreferredSize(Size.Empty).Height);
                remove.AccessibleName = $"Убрать: {MarketStyle.Category(category)}";
                remove.Click += (_, _) =>
                {
                    _build.RemoveComponent(category);
                    RefreshBuild();
                };
                actions.Controls.Add(remove);
            }
            card.Controls.Add(actions, 2, 0);
            _slots.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            _slots.Controls.Add(card);
        }
        _slots.ResumeLayout();
        RefreshSummary();
    }

    private ComponentCategory[] MissingSlots()
    {
        var selected = _build.Components.Select(part => part.Category).ToHashSet();
        return Slots.Where(category => !selected.Contains(category) &&
            (category != ComponentCategory.GPU || !IntegratedGraphics)).ToArray();
    }

    private IEnumerable<string> BuildWarnings()
    {
        var missing = MissingSlots();
        if (missing.Length > 0)
            yield return "Не выбрано: " + string.Join(", ", missing.Select(MarketStyle.Category)) + ".";

        foreach (string error in _build.GetCompatibility())
            yield return error;
    }

    private void RefreshSummary()
    {
        _rebuild.Enabled = _build.Components.Any(part => part.Category == ComponentCategory.CPU);
        _price.Text = $"{_build.TotalPrice:N0} ₽";
        var lines = new List<string> { $"Позиции: {Slots.Length - MissingSlots().Length} из {Slots.Length}" };
        if (_build.Components.Count > 0 && _build.RequiredPowerWatts is long watts)
            lines.Add($"Расчётное требование к БП: {watts:N0} Вт");

        var warnings = BuildWarnings().ToList();
        if (_build.TotalPrice > _budget)
            warnings.Add($"Сверх бюджета: {_build.TotalPrice - _budget:N0} ₽");

        if (warnings.Count == 0)
            lines.Add("Проверки совместимости пройдены.");
        _status.Text = string.Join(Environment.NewLine, lines);
        _warnings.Text = string.Join(Environment.NewLine, warnings);
        _warnings.Visible = warnings.Count > 0;
    }

    private void ChoosePart(ComponentCategory category, Component? current)
    {
        using var picker = new PartPicker(category, current, _catalog, _images, _profile, _build.GetReplacementConflict);
        if (picker.ShowDialog(this) != DialogResult.OK || picker.Selected is not Component selected)
            return;

        _build.SetComponent(selected);
        RefreshBuild();
    }
}