using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using computer_market.Domain;

namespace computer_market;

internal static class MarketStyle
{
    internal static readonly Color Navy = ColorTranslator.FromHtml("#2D354B");
    internal static readonly Color Red = ColorTranslator.FromHtml("#FF4144");
    internal static readonly Color Cyan = ColorTranslator.FromHtml("#63C9E6");
    internal static readonly Color Sand = ColorTranslator.FromHtml("#EDE8DD");
    internal static readonly Color Warning = ColorTranslator.FromHtml("#A3122B");
    internal static readonly Font Emphasis = new("Segoe UI", 10, FontStyle.Bold);
    internal static readonly Color Cream = ColorTranslator.FromHtml("#FCF8E9");

    internal static Button Button(string text, bool primary = false)
    {
        var control = new Button
        {
            Text = text, AutoSize = true, Padding = new Padding(12, 4, 12, 4),
            FlatStyle = FlatStyle.Flat, BackColor = primary ? Cyan : Cream,
            ForeColor = Navy, Cursor = Cursors.Hand, UseVisualStyleBackColor = false
        };
        control.FlatAppearance.BorderColor = primary ? Cyan : Sand;
        return control;
    }

    internal static Label Title(string text, Color? color = null) => new()
    {
        Text = text, AutoSize = true, ForeColor = color ?? Navy,
        Font = new Font("Segoe UI", 19, FontStyle.Bold)
    };

    internal static string Category(ComponentCategory category) => category switch
    {
        ComponentCategory.CPU => "Процессор",
        ComponentCategory.Motherboard => "Материнская плата",
        ComponentCategory.RAM => "Оперативная память",
        ComponentCategory.GPU => "Видеокарта",
        ComponentCategory.Storage => "Накопитель",
        ComponentCategory.PowerSupply => "Блок питания",
        ComponentCategory.Case => "Корпус",
        ComponentCategory.CpuCooler => "Кулер",
        _ => category.ToString()
    };
}

internal static class ProductArtwork
{
    private static readonly Dictionary<ComponentCategory, byte[]> CategoryImages = new();

    internal static byte[]? LoadPhoto(Component part)
    {
        string? filename = part.Name switch
        {
            "Intel Core i3-12100" => "i3-12100.jpg",
            "Intel Core i5-12400F" => "i5-12400f.jpg",
            "Intel Core i9-13900K" => "i9-13900k.jpg",
            "ASUS PRIME A520M-K" => "a520.png",
            "MSI PRO B760M-P DDR4" => "b760ddr4.png",
            "MSI PRO B760M-A WIFI DDR4" => "b760-a-ddr4.png",
            "ASRock B760M Pro RS" => "b760-pro-rs.png",
            "MSI MAG Z790 TOMAHAWK WIFI" => "z790-tomahawk.png",
            "MSI GeForce GTX 1650 D6 VENTUS XS OCV1" => "gtx1650.png",
            "ASUS Dual GeForce RTX 3050 OC 6GB" => "rtx3050.png",
            "MSI GeForce RTX 3060 VENTUS 2X 12G OC" => "rtx3060.png",
            "ASUS Dual GeForce RTX 4070 OC 12GB" => "rtx4070.png",
            "ASRock Intel Arc A380 Challenger ITX OC 6GB" => "arc-a380.jpg",
            "ASRock Intel Arc B580 Challenger 12GB OC" => "arc-b580.jpg",
            "AMD Ryzen 7 9800X3D" => "ryzen9800x3d.jpg",
            "AMD Ryzen 9 7950X" => "ryzen7950x.jpg",
            "MSI MAG A550BN" => "a550bn.png",
            "AMD Ryzen 5 5600" => "ryzen5600.jpg",
            "AMD Ryzen 5 7600" => "ryzen7600.jpg",
            "MSI B550M PRO-VDH" => "b550.png",
            "MSI PRO B650M-A WIFI" => "b650.png",
            "MSI RTX 4060 VENTUS 2X BLACK 8G OC" => "rtx4060.png",
            "Sapphire PULSE Radeon RX 7600 8 ГБ" => "rx7600.png",
            "Kingston FURY Beast KF432C16BBK2/16" => "ddr4.png",
            "Kingston FURY Beast KF556C40BBK2-32" => "ddr5.png",
            "Crucial MX500 500 ГБ CT500MX500SSD1" => "mx500.jpg",
            "Samsung 980 1 ТБ MZ-V8V1T0BW" => "samsung980.png",
            "Corsair RM750e 750W" => "rm750e.png",
            "be quiet! System Power 10 550W" => "system550.jpg",
            "Montech AIR 100 LITE" => "air100.png",
            "Montech AIR 903 BASE" => "air903.jpg",
            "DeepCool AG400" => "ag400.png",
            "DeepCool AK400" => "ak400.png",
            _ => null
        };

        if (filename is not null)
        {
            using var photoStream = typeof(ProductArtwork).Assembly.GetManifestResourceStream($"CatalogPhotos.{filename}");
            if (photoStream is not null)
            {
                try
                {
                    using var buffer = new MemoryStream();
                    photoStream.CopyTo(buffer);
                    byte[] photo = buffer.ToArray();
                    using var image = Decode(photo);
                    return photo;
                }
                catch (Exception error) when (error is IOException or ArgumentException or System.Runtime.InteropServices.ExternalException)
                {
                    // A missing or unreadable photo falls back to the category illustration.
                }
            }
        }

        return null;
    }

    internal static byte[] Placeholder(ComponentCategory category)
    {
        if (!CategoryImages.TryGetValue(category, out var illustration))
        {
            illustration = Create(category);
            CategoryImages.Add(category, illustration);
        }

        return illustration;
    }

    private static byte[] Create(ComponentCategory category)
    {
        using var bitmap = new Bitmap(192, 132);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(MarketStyle.Sand);
        using var dark = new SolidBrush(MarketStyle.Navy);
        using var cyan = new SolidBrush(MarketStyle.Cyan);
        using var light = new SolidBrush(MarketStyle.Cream);
        using var red = new SolidBrush(MarketStyle.Red);

        switch (category)
        {
            case ComponentCategory.CPU:
                graphics.FillRectangle(cyan, 54, 24, 84, 84);
                graphics.FillRectangle(dark, 65, 35, 62, 62);
                graphics.FillRectangle(light, 76, 46, 40, 40);
                break;
            case ComponentCategory.Motherboard:
                graphics.FillRectangle(dark, 41, 18, 110, 97);
                graphics.FillRectangle(light, 58, 31, 41, 41);
                for (int i = 0; i < 3; i++)
                    graphics.FillRectangle(cyan, 108 + i * 10, 29, 5, 53);
                graphics.FillRectangle(red, 54, 90, 84, 6);
                break;
            case ComponentCategory.RAM:
                graphics.FillRectangle(dark, 28, 48, 136, 34);
                graphics.FillRectangle(cyan, 33, 48, 126, 5);
                for (int i = 0; i < 7; i++)
                    graphics.FillRectangle(light, 38 + i * 17, 58, 11, 12);
                break;
            case ComponentCategory.GPU:
                graphics.FillRectangle(dark, 22, 36, 148, 61);
                Fan(47, 42, 48);
                Fan(103, 42, 48);
                graphics.FillRectangle(red, 22, 36, 148, 4);
                break;
            case ComponentCategory.Case:
                graphics.FillRectangle(dark, 51, 15, 90, 103);
                graphics.FillRectangle(light, 61, 25, 45, 80);
                Fan(111, 34, 24);
                Fan(111, 67, 24);
                break;
            case ComponentCategory.CpuCooler:
                for (int i = 0; i < 7; i++)
                    graphics.FillRectangle(dark, 50, 20 + i * 13, 92, 8);
                Fan(67, 36, 58);
                break;
            case ComponentCategory.PowerSupply:
                graphics.FillRectangle(dark, 34, 34, 124, 66);
                Fan(47, 43, 48);
                graphics.FillRectangle(red, 113, 56, 28, 8);
                break;
            default:
                graphics.FillRectangle(dark, 29, 50, 134, 31);
                graphics.FillRectangle(cyan, 47, 55, 85, 21);
                graphics.FillRectangle(light, 141, 54, 15, 23);
                break;
        }

        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return stream.ToArray();

        void Fan(int x, int y, int size)
        {
            graphics.FillEllipse(cyan, x, y, size, size);
            graphics.FillEllipse(dark, x + size / 4, y + size / 4, size / 2, size / 2);
            graphics.FillEllipse(light, x + size * 3 / 8, y + size * 3 / 8, size / 4, size / 4);
        }
    }

    internal static Image? Decode(byte[]? bytes)
    {
        if (bytes is null)
            return null;

        using var stream = new MemoryStream(bytes);
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}
