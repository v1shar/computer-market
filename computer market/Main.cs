using computer_market.Domain;
using computer_market.Infrastructure;

namespace computer_market;

public partial class Main : Form
{
    private readonly SqliteCompRepo? _repo;
    private IReadOnlyList<Component> _catalog = [];
    private readonly Dictionary<int, Image?> _images = new();
    private readonly DataGridView _grid = new();
    private readonly TextBox _search = new() { Width = 225, AccessibleName = "Поиск модели" };
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 185 };
    private readonly NumericUpDown _minimum = new()
    {
        Maximum = decimal.MaxValue, DecimalPlaces = 2, ThousandsSeparator = true, Width = 115
    };
    private readonly NumericUpDown _maximum = new()
    {
        Maximum = decimal.MaxValue, DecimalPlaces = 2, ThousandsSeparator = true, Width = 125
    };

    public Main() : this(null) { }

    public Main(SqliteCompRepo? repo)
    {
        InitializeComponent();
        _repo = repo;
        if (repo is not null)
            LoadCatalog(repo.GetAll());
        FormClosed += (_, _) =>
        {
            foreach (var image in _images.Values)
                image?.Dispose();
        };

        Text = "Компьютерный рынок";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1080, 690);
        MinimumSize = new Size(850, 495);
        BackColor = MarketStyle.Sand;
        ForeColor = MarketStyle.Navy;

        var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(page);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(23, 18, 23, 12),
            BackColor = MarketStyle.Navy, Margin = Padding.Empty
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var title = MarketStyle.Title("Компьютерный рынок", MarketStyle.Cream);
        title.Anchor = AnchorStyles.Left;
        header.Controls.Add(title);
        var configure = MarketStyle.Button("Собрать компьютер", true);
        configure.Anchor = AnchorStyles.Right;
        configure.Click += (_, _) =>
        {
            using var setup = new BuildSetupForm(_catalog);
            if (setup.ShowDialog(this) != DialogResult.OK || setup.Build is null)
                return;
            using var form = new BuildForm(_catalog, _images, setup.Build, setup.Profile, setup.Budget);
            form.ShowDialog(this);
        };
        var headerActions = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Right };
        var add = MarketStyle.Button("Добавить товар");
        add.Enabled = _repo is not null;
        add.Click += (_, _) => AddProduct();
        headerActions.Controls.AddRange([add, configure]);
        header.Controls.Add(headerActions);
        header.Paint += (_, e) =>
        {
            using var stripe = new SolidBrush(MarketStyle.Red);
            e.Graphics.FillRectangle(stripe, 0, header.Height - 4, header.Width, 4);
        };
        page.Controls.Add(header, 0, 0);

        _category.Items.Add("Все категории");
        foreach (var category in Enum.GetValues<ComponentCategory>())
            _category.Items.Add(MarketStyle.Category(category));
        _category.SelectedIndex = 0;

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 12, 0, 0) };
        toolbar.Controls.AddRange([
            _search, _category,
            new Label { Text = "От", AutoSize = true, Margin = new Padding(10, 7, 0, 0) },
            _minimum,
            new Label { Text = "До", AutoSize = true, Margin = new Padding(5, 7, 0, 0) }, _maximum
        ]);
        page.Controls.Add(toolbar, 0, 1);

        _grid.Dock = DockStyle.Fill;
        _grid.Margin = new Padding(22, 0, 22, 0);
        _grid.BackgroundColor = MarketStyle.Cream;
        _grid.BorderStyle = BorderStyle.None;
        _grid.GridColor = MarketStyle.Sand;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = MarketStyle.Navy;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = MarketStyle.Cream;
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = MarketStyle.Navy;
        _grid.ColumnHeadersHeight = 38;
        _grid.DefaultCellStyle.BackColor = MarketStyle.Cream;
        _grid.DefaultCellStyle.ForeColor = MarketStyle.Navy;
        _grid.DefaultCellStyle.SelectionBackColor = MarketStyle.Cyan;
        _grid.DefaultCellStyle.SelectionForeColor = MarketStyle.Navy;
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
        _grid.RowTemplate.Height = 64;
        _grid.RowHeadersVisible = false;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Columns.Add(new DataGridViewImageColumn
        {
            HeaderText = "", Width = 94, ImageLayout = DataGridViewImageCellLayout.Zoom,
            DefaultCellStyle = new DataGridViewCellStyle { NullValue = null, Padding = new Padding(6) }
        });
        AddColumn("Модель", 50);
        AddColumn("Категория", 22);
        AddColumn("Цена", 12);
        _grid.Columns[^1].DefaultCellStyle.Font = MarketStyle.Emphasis;
        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                OpenProduct(_grid.Rows[e.RowIndex]);
        };
        _grid.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && _grid.CurrentRow is { } row)
            {
                e.SuppressKeyPress = true;
                OpenProduct(row);
            }
        };
        page.Controls.Add(_grid, 0, 2);

        _maximum.Value = _catalog.Count > 0 ? _catalog[^1].Price : 0m;
        _search.TextChanged += (_, _) => RefreshCatalog();
        _category.SelectedIndexChanged += (_, _) => RefreshCatalog();
        _minimum.ValueChanged += (_, _) => RefreshCatalog();
        _maximum.ValueChanged += (_, _) => RefreshCatalog();
        RefreshCatalog();
    }

    private void AddProduct()
    {
        if (_repo is null)
            return;
        using var form = new AddProductForm(_repo);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        _grid.Rows.Clear();
        LoadCatalog(_repo.GetAll());
        _search.Clear();
        _category.SelectedIndex = 0;
        _minimum.Value = 0;
        _maximum.Value = _catalog.Count > 0 ? _catalog[^1].Price : 0m;
        RefreshCatalog();
    }

    private void LoadCatalog(IReadOnlyList<Component> catalog)
    {
        foreach (var image in _images.Values)
            image?.Dispose();
        _images.Clear();
        _catalog = CatalogAlgorithms.SortByPrice(catalog);
        foreach (var part in _catalog)
            _images[part.Id] = ProductArtwork.Decode(part.ImageBytes);
    }

    private void OpenProduct(DataGridViewRow row)
    {
        if (row.Tag is not Component part)
            return;
        using var card = new ProductForm(part, _images[part.Id]);
        card.ShowDialog(this);
    }

    private void AddColumn(string title, float weight) =>
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = title, FillWeight = weight,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });

    private void RefreshCatalog()
    {
        _grid.Rows.Clear();
        var priceMatches = CatalogAlgorithms.FindInPriceRange(_catalog, _minimum.Value, _maximum.Value);
        string query = _search.Text.Trim();
        foreach (var part in priceMatches)
        {
            if (_category.SelectedIndex > 0 && (int)part.Category != _category.SelectedIndex - 1)
                continue;
            if (!part.Name.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                part.Socket?.Contains(query, StringComparison.OrdinalIgnoreCase) != true)
                continue;

            int row = _grid.Rows.Add(_images[part.Id]!, part.Name, MarketStyle.Category(part.Category), $"{part.Price:N2} ₽");
            _grid.Rows[row].Tag = part;
        }
        _grid.ClearSelection();
    }
}
