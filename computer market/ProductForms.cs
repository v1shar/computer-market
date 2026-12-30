using computer_market.Domain;

namespace computer_market;

internal sealed class BuildSetupForm : Form
{
    private readonly NumericUpDown _budget = new()
    {
        Maximum = 10_000_000, Value = 80_000, ThousandsSeparator = true, Width = 145,
        AccessibleName = "Бюджет в рублях"
    };

    public PCbuild? Build { get; private set; }
    public BuildProfile Profile { get; private set; }
    public decimal Budget => _budget.Value;

    public BuildSetupForm(IReadOnlyList<Component> catalog)
    {
        Text = "Новая сборка";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(625, 295);
        MinimumSize = new Size(590, 330);
        BackColor = MarketStyle.Sand;
        ForeColor = MarketStyle.Navy;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        var page = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 4 };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        page.Controls.Add(MarketStyle.Title("Для чего нужен компьютер?"), 0, 0);
        var budget = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        budget.Controls.AddRange([new Label { Text = "Бюджет, ₽", AutoSize = true, Margin = new Padding(3, 6, 8, 0) }, _budget]);
        page.Controls.Add(budget, 0, 1);

        var choices = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        choices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        choices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        choices.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        choices.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        var error = new Label { ForeColor = MarketStyle.Navy, BackColor = MarketStyle.Sand, Dock = DockStyle.Fill, Padding = new Padding(3, 6, 0, 0) };
        AddChoice("Офис / учёба", BuildProfile.Office, 0, 0);
        AddChoice("Программирование", BuildProfile.Programming, 1, 0);
        AddChoice("Монтаж", BuildProfile.Editing, 0, 1);
        AddChoice("Игры", BuildProfile.Gaming, 1, 1);
        page.Controls.Add(choices, 0, 2);
        page.Controls.Add(error, 0, 3);
        Controls.Add(page);

        void AddChoice(string label, BuildProfile profile, int column, int row)
        {
            var button = MarketStyle.Button(label, true);
            button.Dock = DockStyle.Fill;
            button.Click += (_, _) =>
            {
                Build = BuildSelector.FindBest(catalog, Budget, profile);
                if (Build is null)
                {
                    error.Text = "В этом бюджете нет полной совместимой сборки.";
                    return;
                }

                Profile = profile;
                DialogResult = DialogResult.OK;
            };
            choices.Controls.Add(button, column, row);
        }
    }

    internal static string NameOf(BuildProfile profile) => profile switch
    {
        BuildProfile.Office => "Офис / учёба",
        BuildProfile.Programming => "Программирование",
        BuildProfile.Editing => "Монтаж",
        BuildProfile.Gaming => "Игры",
        _ => profile.ToString()
    };
}

internal sealed class ProductForm : Form
{
    public ProductForm(Component part, Image? image)
    {
        Text = part.Name;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(765, 455);
        MinimumSize = new Size(690, 415);
        BackColor = MarketStyle.Cream;
        ForeColor = MarketStyle.Navy;

        var page = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 2 };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 265));
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var title = MarketStyle.Title(part.Name);
        title.MaximumSize = new Size(710, 0);
        page.Controls.Add(title, 0, 0);
        page.SetColumnSpan(title, 2);
        page.Controls.Add(new PictureBox
        {
            Image = image, SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Top,
            Height = 225, Margin = new Padding(0, 0, 16, 0), BackColor = Color.White
        }, 0, 1);

        var details = new RichTextBox
        {
            Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None,
            BackColor = MarketStyle.Cream, ForeColor = MarketStyle.Navy,
            Text = string.Join(Environment.NewLine, new[]
            {
                $"{MarketStyle.Category(part.Category)}   •   {part.Price:N2} ₽", ""
            }.Concat(ProductSpecs.Lines(part)))
        };
        details.TabStop = false;
        page.Controls.Add(details, 1, 1);
        Controls.Add(page);
    }
}

internal static class ProductSpecs
{
    public static IEnumerable<string> Lines(Component part)
    {
        var lines = new List<string>();
        Add("Производитель", part.Manufacturer);
        Add("Сокет", part.Socket);
        Add("Тип памяти", part.MemoryType);
        Add("Объём памяти", Format(part.MemoryCapacityGb, "ГБ"));
        Add("Максимум памяти", Format(part.MaxMemoryCapacityGb, "ГБ"));
        Add("Форм-фактор платы", part.MotherboardFormFactor);
        Add("Форм-факторы", string.Join(", ", part.SupportedMotherboardFormFactors));
        Add("Поддерживаемые сокеты", string.Join(", ", part.SupportedSockets));
        Add("Интерфейс накопителя", part.StorageInterface);
        Add("Интерфейсы накопителей", string.Join(", ", part.SupportedStorageInterfaces));
        Add("Ёмкость накопителя", Format(part.StorageCapacityGb, "ГБ"));
        Add("Мощность в расчёте", Format(part.PowerDrawWatts, "Вт"));
        Add("Рекомендуемый БП", Format(part.RecommendedPsuWatts, "Вт"));
        Add("Мощность БП", Format(part.RatedPowerWatts, "Вт"));
        Add("Длина видеокарты", Format(part.GpuLengthMm, "мм"));
        Add("Лимит длины видеокарты", Format(part.MaxGpuLengthMm, "мм"));
        Add("Высота кулера", Format(part.CoolerHeightMm, "мм"));
        Add("Лимит высоты кулера", Format(part.MaxCoolerHeightMm, "мм"));
        if (part.Category == ComponentCategory.CPU)
            Add("Видеоядро", Graphics(part) ?? "Нет");
        Add("Однопоточный рейтинг", Format(part.SingleCoreScore, "/ 100"));
        Add("Многопоточный рейтинг", Format(part.MultiCoreScore, "/ 100"));
        Add("Игровой рейтинг", Format(part.GamingScore, "/ 100"));
        Add("Рабочий рейтинг", Format(part.WorkloadScore, "/ 100"));
        return lines;

        void Add(string name, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                lines.Add($"{name}: {value}");
        }
    }

    public static string Summary(Component part) => part.Category switch
    {
        ComponentCategory.CPU => $"1 ядро {part.SingleCoreScore?.ToString() ?? "—"} · Много ядер {part.MultiCoreScore?.ToString() ?? "—"} · Игры {part.GamingScore?.ToString() ?? "—"}" +
            (Graphics(part) is string graphics ? $" · {graphics}" : ""),
        ComponentCategory.GPU => $"Игры {part.GamingScore?.ToString() ?? "—"} · Монтаж {part.WorkloadScore?.ToString() ?? "—"} · {part.GpuLengthMm} мм",
        ComponentCategory.Motherboard => $"{part.Socket} · {part.MemoryType} · {part.MotherboardFormFactor}",
        ComponentCategory.RAM => $"{part.MemoryType} · {part.MemoryCapacityGb} ГБ",
        ComponentCategory.Storage => $"{part.StorageInterface} · {part.StorageCapacityGb} ГБ",
        ComponentCategory.PowerSupply => $"{part.RatedPowerWatts} Вт",
        ComponentCategory.Case => $"Видеокарта до {part.MaxGpuLengthMm} мм · кулер до {part.MaxCoolerHeightMm} мм",
        ComponentCategory.CpuCooler => $"{part.CoolerHeightMm} мм · {string.Join(", ", part.SupportedSockets)}",
        _ => ""
    };

    private static string? Graphics(Component part)
    {
        if (!part.HasIntegratedGraphics)
            return null;

        return part.Name switch
        {
            "Intel Core i3-12100" => "Intel UHD Graphics 730",
            "Intel Core i9-13900K" => "Intel UHD Graphics 770",
            "AMD Ryzen 5 5600G" => "AMD Radeon Vega 7",
            "AMD Ryzen 5 8600G" => "AMD Radeon 760M",
            _ => "AMD Radeon Graphics"
        };
    }

    private static string? Format(int? value, string unit) => value.HasValue ? $"{value} {unit}" : null;
}
