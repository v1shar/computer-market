using System.Drawing.Imaging;
using Microsoft.Data.Sqlite;
using computer_market.Domain;
using computer_market.Infrastructure;

namespace computer_market;

internal sealed class AddProductForm : Form
{
    private readonly SqliteCompRepo _repo;
    private readonly ComponentCategory[] _categories = Enum.GetValues<ComponentCategory>();
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _name = new() { MaxLength = 160 };
    private readonly TextBox _manufacturer = new() { MaxLength = 80 };
    private readonly NumericUpDown _price = new()
    {
        Maximum = 10_000_000, DecimalPlaces = 2, ThousandsSeparator = true
    };
    private readonly PictureBox _preview = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom };
    private readonly Label _photoName = new() { Dock = DockStyle.Fill, AutoEllipsis = true };
    private readonly Label _error = new() { Dock = DockStyle.Fill, ForeColor = Color.DarkRed, AutoEllipsis = true };
    private readonly TableLayoutPanel _specs = new() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
    private readonly List<Action<Component>> _apply = new();
    private byte[]? _photo;

    public AddProductForm(SqliteCompRepo repo)
    {
        _repo = repo;
        Text = "Добавить товар";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(800, 635);
        MinimumSize = new Size(650, 540);
        BackColor = MarketStyle.Sand;
        ForeColor = MarketStyle.Navy;

        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 4
        };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        page.Controls.Add(MarketStyle.Title("Добавить комплектующую"), 0, 0);

        var common = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        common.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        common.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        SetColumns(fields);
        _category.Items.AddRange(_categories.Select(category => (object)MarketStyle.Category(category)).ToArray());
        AddRow(fields, "Категория", _category);
        AddRow(fields, "Название модели", _name);
        AddRow(fields, "Производитель", _manufacturer);
        AddRow(fields, "Цена, ₽", _price);
        common.Controls.Add(fields, 0, 0);

        var photo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        photo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        photo.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        photo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        var choose = MarketStyle.Button("Выбрать фото");
        choose.Dock = DockStyle.Fill;
        choose.Click += (_, _) => ChoosePhoto();
        photo.Controls.Add(_preview, 0, 0);
        photo.Controls.Add(_photoName, 0, 1);
        photo.Controls.Add(choose, 0, 2);
        common.Controls.Add(photo, 1, 0);
        page.Controls.Add(common, 0, 1);

        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = MarketStyle.Cream };
        SetColumns(_specs);
        _specs.Padding = new Padding(8, 8, 12, 8);
        scroll.Controls.Add(_specs);
        page.Controls.Add(scroll, 0, 2);

        var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        footer.Controls.Add(_error, 0, 0);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var save = MarketStyle.Button("Добавить в каталог", true);
        save.Click += (_, _) => SaveProduct();
        var cancel = MarketStyle.Button("Отмена");
        cancel.DialogResult = DialogResult.Cancel;
        actions.Controls.AddRange([save, cancel]);
        footer.Controls.Add(actions, 0, 1);
        page.Controls.Add(footer, 0, 3);
        Controls.Add(page);
        AcceptButton = save;
        CancelButton = cancel;

        _category.SelectedIndexChanged += (_, _) => ShowSpecs();
        _category.SelectedIndex = 0;
        _photoName.Text = "Фото обязательно";
    }

    private ComponentCategory Category => _categories[_category.SelectedIndex];

    private void ShowSpecs()
    {
        _apply.Clear();
        while (_specs.Controls.Count > 0)
            _specs.Controls[0].Dispose();
        _specs.RowStyles.Clear();
        _specs.RowCount = 0;
        _error.Text = "";

        switch (Category)
        {
            case ComponentCategory.CPU:
                TextField("Сокет", (p, value) => p.Socket = value.ToUpperInvariant());
                Number("Потребление, Вт", (p, value) => p.PowerDrawWatts = value);
                Rating("Однопоточный рейтинг", (p, value) => p.SingleCoreScore = value);
                Rating("Многопоточный рейтинг", (p, value) => { p.MultiCoreScore = value; p.PerformanceScore = value; });
                Rating("Игровой рейтинг", (p, value) => p.GamingScore = value);
                var integrated = new CheckBox();
                AddRow(_specs, "Есть видеоядро", integrated);
                _apply.Add(p => p.HasIntegratedGraphics = integrated.Checked);
                break;
            case ComponentCategory.Motherboard:
                TextField("Сокет", (p, value) => p.Socket = value.ToUpperInvariant());
                MemoryType();
                Number("Лимит памяти, ГБ", (p, value) => p.MaxMemoryCapacityGb = value);
                Choice("Форм-фактор", ["mITX", "mATX", "ATX", "E-ATX"], (p, value) => p.MotherboardFormFactor = value);
                Multi("Интерфейсы накопителей", ["SATA", "NVMe"], (p, value) => p.SupportedStorageInterfaces = value);
                Number("Потребление, Вт", (p, value) => p.PowerDrawWatts = value);
                break;
            case ComponentCategory.RAM:
                MemoryType();
                Number("Объём комплекта, ГБ", (p, value) => p.MemoryCapacityGb = value);
                Number("Потребление, Вт", (p, value) => p.PowerDrawWatts = value);
                Rating("Оценка производительности", (p, value) => p.PerformanceScore = value);
                break;
            case ComponentCategory.GPU:
                Number("Длина, мм", (p, value) => p.GpuLengthMm = value);
                Number("Потребление, Вт", (p, value) => p.PowerDrawWatts = value);
                Rating("Игровой рейтинг", (p, value) => { p.GamingScore = value; p.PerformanceScore = value; });
                Rating("Рейтинг для монтажа", (p, value) => p.WorkloadScore = value);
                Number("Рекомендуемый БП, Вт (необязательно)", (p, value) => p.RecommendedPsuWatts = value == 0 ? null : value,
                    optional: true);
                break;
            case ComponentCategory.Storage:
                Choice("Интерфейс", ["SATA", "NVMe"], (p, value) => p.StorageInterface = value);
                Number("Ёмкость, ГБ", (p, value) => p.StorageCapacityGb = value);
                Number("Потребление, Вт", (p, value) => p.PowerDrawWatts = value);
                Rating("Оценка производительности", (p, value) => p.PerformanceScore = value);
                break;
            case ComponentCategory.PowerSupply:
                Number("Номинальная мощность, Вт", (p, value) => p.RatedPowerWatts = value);
                break;
            case ComponentCategory.Case:
                Multi("Форм-факторы плат", ["mITX", "mATX", "ATX", "E-ATX"], (p, value) => p.SupportedMotherboardFormFactors = value);
                Number("Лимит длины видеокарты, мм", (p, value) => p.MaxGpuLengthMm = value);
                Number("Лимит высоты кулера, мм", (p, value) => p.MaxCoolerHeightMm = value);
                break;
            case ComponentCategory.CpuCooler:
                TextField("Поддерживаемые сокеты через запятую", (p, value) =>
                {
                    p.SupportedSockets = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(socket => socket.ToUpperInvariant()).Distinct().ToArray();
                    if (p.SupportedSockets.Length == 0)
                        throw new InvalidOperationException("Укажи хотя бы один сокет кулера.");
                });
                Number("Высота, мм", (p, value) => p.CoolerHeightMm = value);
                Number("Потребление, Вт", (p, value) => p.PowerDrawWatts = value);
                break;
        }
    }

    private void MemoryType() => Choice("Тип памяти", ["DDR3", "DDR4", "DDR5"], (p, value) => p.MemoryType = value);

    private void TextField(string label, Action<Component, string> store)
    {
        var input = new TextBox { MaxLength = 150 };
        AddRow(_specs, label, input);
        _apply.Add(p => store(p, Required(input.Text, label)));
    }

    private void Rating(string label, Action<Component, int> store)
    {
        var input = new TextBox { MaxLength = 3 };
        AddRow(_specs, label + " (0–100)", input);
        _apply.Add(p =>
        {
            if (!int.TryParse(input.Text, out int value) || value is < 0 or > 100)
                throw new InvalidOperationException($"В поле «{label}» укажи целое число от 0 до 100.");
            store(p, value);
        });
    }

    private void Number(string label, Action<Component, int> store, int maximum = 100_000, bool optional = false)
    {
        var input = new NumericUpDown
        {
            Maximum = maximum
        };
        AddRow(_specs, label, input);
        _apply.Add(p =>
        {
            int value = decimal.ToInt32(input.Value);
            if (value < (optional ? 0 : 1))
                throw new InvalidOperationException($"Заполни поле «{label}».");
            store(p, value);
        });
    }

    private void Choice(string label, string[] options, Action<Component, string> store)
    {
        var input = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        input.Items.AddRange(options);
        AddRow(_specs, label, input);
        _apply.Add(p => store(p, input.SelectedItem as string
            ?? throw new InvalidOperationException($"Выбери значение в поле «{label}».")));
    }

    private void Multi(string label, string[] options, Action<Component, string[]> store)
    {
        var input = new CheckedListBox { CheckOnClick = true };
        input.Items.AddRange(options);
        AddRow(_specs, label, input, 94);
        _apply.Add(p =>
        {
            string[] values = input.CheckedItems.Cast<string>().ToArray();
            if (values.Length == 0)
                throw new InvalidOperationException($"Выбери хотя бы одно значение в поле «{label}».");
            store(p, values);
        });
    }

    private static void SetColumns(TableLayoutPanel table)
    {
        table.ColumnCount = 2;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
    }

    private static void AddRow(TableLayoutPanel table, string caption, Control input, int height = 35)
    {
        int row = table.RowCount++;
        input.Dock = DockStyle.Fill;
        input.AccessibleName = caption;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        table.Controls.Add(new Label
        {
            Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
        }, 0, row);
        table.Controls.Add(input, 1, row);
    }

    private void ChoosePhoto()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Выбрать фотографию комплектующей",
            Filter = "Фотографии (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var file = new FileInfo(dialog.FileName);
            if (file.Length > 10 * 1024 * 1024)
                throw new InvalidOperationException("Фото должно быть не больше 10 МБ.");

            byte[] data = File.ReadAllBytes(file.FullName);
            using var source = ProductArtwork.Decode(data) ?? throw new InvalidOperationException("Выбери файл фотографии.");
            if (source.Width > 8000 || source.Height > 8000)
                throw new InvalidOperationException("Размер фото должен быть не больше 8000 × 8000 пикселей.");

            double scale = Math.Min(1, 1200d / Math.Max(source.Width, source.Height));
            using var thumbnail = new Bitmap(source, Math.Max(1, (int)(source.Width * scale)), Math.Max(1, (int)(source.Height * scale)));
            using var buffer = new MemoryStream();
            thumbnail.Save(buffer, ImageFormat.Png);
            _photo = buffer.ToArray();
            var previous = _preview.Image;
            _preview.Image = new Bitmap(thumbnail);
            previous?.Dispose();
            _photoName.Text = file.Name;
            _error.Text = "";
        }
        catch (InvalidOperationException error)
        {
            _error.Text = error.Message;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or
                                      System.Runtime.InteropServices.ExternalException)
        {
            _error.Text = "Не удалось открыть фото. Выбери исправный файл JPEG или PNG.";
        }
    }

    private void SaveProduct()
    {
        try
        {
            var part = new Component
            {
                Name = Required(_name.Text, "Название модели"),
                Manufacturer = Required(_manufacturer.Text, "Производитель"),
                Category = Category,
                Price = _price.Value > 0m ? _price.Value : throw new InvalidOperationException("Укажи цену больше нуля."),
                ImageBytes = _photo ?? throw new InvalidOperationException("Выбери фото товара.")
            };
            foreach (var apply in _apply)
                apply(part);

            _repo.AddComponent(part);
            DialogResult = DialogResult.OK;
        }
        catch (InvalidOperationException error)
        {
            _error.Text = error.Message;
        }
        catch (SqliteException)
        {
            _error.Text = "Не удалось записать товар в SQLite.";
        }
    }

    private static string Required(string value, string label) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"Заполни поле «{label}».")
            : value.Trim();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _preview.Image?.Dispose();
        base.Dispose(disposing);
    }
}
