using computer_market.Domain;

namespace computer_market;

internal sealed class PartPicker : Form
{
    public Component? Selected { get; private set; }

    public PartPicker(ComponentCategory category, Component? current, IReadOnlyList<Component> catalog,
        IReadOnlyDictionary<int, Image?> images, BuildProfile profile, Func<Component, string?> explainConflict)
    {
        Text = MarketStyle.Category(category);
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ClientSize = new Size(800, 490);
        MinimumSize = new Size(665, 370);
        BackColor = MarketStyle.Sand;
        ForeColor = MarketStyle.Navy;
        StartPosition = FormStartPosition.CenterParent;

        var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(16) };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Insert(1, new RowStyle(SizeType.Absolute, 32));
        var heading = MarketStyle.Title(MarketStyle.Category(category));
        page.Controls.Add(heading, 0, 0);
        var compatibleOnly = new CheckBox
        {
            Text = "Только совместимые", AutoSize = true, Checked = true
        };
        page.Controls.Add(compatibleOnly, 0, 1);
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var cards = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1 };
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        scroll.Controls.Add(cards);
        page.Controls.Add(scroll, 0, 2);
        Controls.Add(page);

        int target = current is null ? 0 : BuildSelector.Score(current, profile);
        var options = catalog.Where(part => part.Category == category)
            .Select(part => (Part: part, IsCurrent: current?.Id == part.Id, Conflict: explainConflict(part)))
            .OrderBy(option => option.IsCurrent ? 0 : 1)
            .ThenBy(option => current is null ? 0 : Math.Abs(BuildSelector.Score(option.Part, profile) - target))
            .ThenBy(option => option.Part.Price)
            .ToArray();

        compatibleOnly.CheckedChanged += (_, _) => RenderCards();
        RenderCards();

        void RenderCards()
        {
            cards.SuspendLayout();
            while (cards.Controls.Count > 0)
                cards.Controls[0].Dispose();
            cards.RowStyles.Clear();
            cards.RowCount = 0;
            scroll.AutoScrollPosition = Point.Empty;

            foreach (var (part, isCurrent, conflict) in options)
            {
                if (compatibleOnly.Checked && conflict is not null)
                    continue;

                var card = new TableLayoutPanel
                {
                    ColumnCount = 3, RowCount = 1, Dock = DockStyle.Fill, Padding = new Padding(8),
                    Margin = new Padding(0, 0, 5, 8), BackColor = MarketStyle.Cream
                };
                card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
                card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                card.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                card.Controls.Add(new PictureBox
                {
                    Image = images.GetValueOrDefault(part.Id), Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom, Margin = new Padding(0, 2, 8, 2)
                }, 0, 0);
                var lines = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false
                };
                lines.Controls.Add(new Label
                {
                    Text = part.Name + (isCurrent ? " · Сейчас в сборке" : ""),
                    AutoSize = true, Font = MarketStyle.Emphasis
                });
                lines.Controls.Add(new Label { Text = ProductSpecs.Summary(part), AutoSize = true });
                lines.Controls.Add(new Label { Text = $"{part.Price:N2} ₽", AutoSize = true, Font = MarketStyle.Emphasis });
                if (conflict is not null)
                {
                    var issue = new Label
                    {
                        Text = conflict, AutoSize = true, MaximumSize = new Size(330, 42),
                        AutoEllipsis = true, ForeColor = MarketStyle.Warning
                    };
                    lines.Controls.Add(issue);
                }
                card.Controls.Add(lines, 1, 0);

                var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Right };
                var details = MarketStyle.Button("Карточка");
                details.Padding = new Padding(6, 2, 6, 2);
                details.Click += (_, _) =>
                {
                    using var product = new ProductForm(part, images.GetValueOrDefault(part.Id));
                    product.ShowDialog(this);
                };
                var choose = MarketStyle.Button("Выбрать", conflict is null);
                choose.Padding = new Padding(6, 2, 6, 2);
                choose.Enabled = !isCurrent;
                choose.Click += (_, _) => { Selected = part; DialogResult = DialogResult.OK; };
                actions.Controls.AddRange([details, choose]);
                card.Controls.Add(actions, 2, 0);
                int row = cards.RowCount++;
                cards.RowStyles.Add(new RowStyle(SizeType.Absolute, conflict is null ? 104 : 140));
                cards.Controls.Add(card, 0, row);
            }

            if (cards.RowCount == 0)
            {
                cards.Controls.Add(new Label
                {
                    Text = compatibleOnly.Checked && options.Length > 0
                        ? "Совместимых вариантов нет. Сними галочку, чтобы увидеть все модели."
                        : "Нет моделей в каталоге.",
                    AutoSize = true
                });
            }

            cards.ResumeLayout();
        }
    }
}