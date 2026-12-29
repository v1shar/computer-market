using System.Globalization;
using computer_market.Domain;

namespace computer_market;

public partial class Form1 : Form
{
    private static readonly Color Surface = Color.FromArgb(24, 34, 50);
    private static readonly Color Ink = Color.FromArgb(233, 240, 250);
    private static readonly Color Muted = Color.FromArgb(168, 185, 207);
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    private readonly TextBox _search = new() { PlaceholderText = "Название или сокет", Dock = DockStyle.Fill };
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly DataGridView _grid = new();
    private readonly Label _status = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly IReadOnlyList<Component> _catalog;

    public Form1() : this(Array.Empty<Component>()) { }

    public Form1(IReadOnlyList<Component> catalog)
    {
        _catalog = catalog;
        InitializeComponent();
        BuildLayout();
        RefreshCatalog();
    }

    private void BuildLayout()
    {
        Text = "Компьютерный рынок";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(960, 600);
        MinimumSize = new Size(680, 430);
        BackColor = Color.FromArgb(13, 21, 34);
        ForeColor = Ink;
        Font = new Font("Segoe UI", 11);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(28, 20, 28, 14),
            ColumnCount = 1, RowCount = 5
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 51));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        Controls.Add(layout);

        layout.Controls.Add(new Label
        {
            Text = "Компьютерный рынок", Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 24), ForeColor = Ink
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Text = "Каталог комплектующих", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(95, 220, 195)
        }, 0, 1);

        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = Padding.Empty };
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        filters.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        filters.Controls.Add(new Label { Text = "Поиск", AutoSize = true, ForeColor = Muted }, 0, 0);
        filters.Controls.Add(new Label { Text = "Категория", AutoSize = true, ForeColor = Muted }, 1, 0);
        _search.Margin = new Padding(0, 0, 14, 0);
        filters.Controls.Add(_search, 0, 1);
        filters.Controls.Add(_category, 1, 1);
        layout.Controls.Add(filters, 0, 2);

        _category.Items.Add(new CategoryOption(null, "Все категории"));
        foreach (var category in Enum.GetValues<ComponentCategory>())
            _category.Items.Add(new CategoryOption(category, CategoryName(category)));
        _category.SelectedIndex = 0;
        _category.SelectedIndexChanged += (_, _) => RefreshCatalog();
        _search.TextChanged += (_, _) => RefreshCatalog();

        _grid.Dock = DockStyle.Fill;
        _grid.Margin = Padding.Empty;
        _grid.BackgroundColor = Surface;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.GridColor = Color.FromArgb(45, 60, 81);
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 50, 71);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(35, 50, 71);
        _grid.ColumnHeadersHeight = 42;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        _grid.DefaultCellStyle.BackColor = Surface;
        _grid.DefaultCellStyle.ForeColor = Ink;
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(39, 76, 96);
        _grid.DefaultCellStyle.SelectionForeColor = Ink;
        _grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(28, 39, 56);
        _grid.RowTemplate.Height = 42;
        _grid.RowHeadersVisible = false;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        _grid.ReadOnly = true;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        AddColumn("Комплектующая", 43);
        AddColumn("Категория", 26);
        AddColumn("Сокет", 13);
        AddColumn("Цена", 18);
        _grid.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        layout.Controls.Add(_grid, 0, 3);

        _status.ForeColor = Muted;
        layout.Controls.Add(_status, 0, 4);
    }

    private void AddColumn(string title, float weight)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = title, FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    private void RefreshCatalog()
    {
        var category = (_category.SelectedItem as CategoryOption)?.Category;
        string query = _search.Text.Trim();

        _grid.Rows.Clear();
        foreach (var part in _catalog)
        {
            if (category.HasValue && part.Category != category.Value)
                continue;

            if (!part.Name.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                !(part.Socket?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false))
                continue;

            _grid.Rows.Add(part.Name, CategoryName(part.Category),
                string.IsNullOrWhiteSpace(part.Socket) ? "—" : part.Socket,
                part.Price.ToString("C2", Russian));
        }

        _grid.ClearSelection();
        _status.Text = _grid.Rows.Count == 0
            ? "Комплектующие не найдены"
            : $"Показано: {_grid.Rows.Count} из {_catalog.Count}";
    }

    private static string CategoryName(ComponentCategory category) => category switch
    {
        ComponentCategory.CPU => "Процессоры",
        ComponentCategory.Motherboard => "Материнские платы",
        ComponentCategory.RAM => "Оперативная память",
        ComponentCategory.GPU => "Видеокарты",
        ComponentCategory.Storage => "Накопители",
        ComponentCategory.PowerSupply => "Блоки питания",
        ComponentCategory.Case => "Корпуса",
        ComponentCategory.CpuCooler => "Кулеры",
        _ => category.ToString()
    };

    private sealed record CategoryOption(ComponentCategory? Category, string Title)
    {
        public override string ToString() => Title;
    }
}
