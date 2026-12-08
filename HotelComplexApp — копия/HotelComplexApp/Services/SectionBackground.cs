using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace HotelComplexApp.Services;

// Фоновая картинка вокруг таблиц. Файл table_bg.jpg (или .png) лежит рядом с exe.
// При запуске программы (Preload) картинка в фоне один раз подгоняется под размер экрана.
// После этого при открытии и изменении размера раздела она только вырезается из готовой
// картинки без масштабирования, поэтому раздел открывается без задержки.
// Если файла нет, разделы выглядят как раньше (цвет темы).
public static class SectionBackground
{
    private static readonly string? FilePath = FindFile();
    private static Task<Bitmap?>? _fitTask;

    // Только проверка наличия файла: мгновенно, картинку не загружает
    public static bool HasImage => FilePath != null;

    // Вызывается при запуске: подготовка картинки идёт в фоне, пока пользователь входит в программу
    public static void Preload()
    {
        if (_fitTask != null || FilePath == null) return;

        int w = 0, h = 0;
        foreach (var screen in Screen.AllScreens)
        {
            w = Math.Max(w, screen.Bounds.Width);
            h = Math.Max(h, screen.Bounds.Height);
        }
        int width = Math.Max(w, 1280), height = Math.Max(h, 720);

        _fitTask = Task.Run(() => BuildFit(FilePath, width, height));
    }

    private static string? FindFile()
    {
        string[] extensions = { ".jpg", ".jpeg", ".png", ".bmp", ".webp" };
        foreach (var ext in extensions)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "table_bg" + ext);
            if (File.Exists(path)) return path;
        }
        return null;
    }

    // Картинка по принципу «cover» на весь экран (лишнее обрезано), в быстром формате
    private static Bitmap? BuildFit(string path, int width, int height)
    {
        try
        {
            using var fs = File.OpenRead(path);
            using var source = Image.FromStream(fs);

            float scale = Math.Max((float)width / source.Width, (float)height / source.Height);
            int fw = (int)Math.Ceiling(source.Width * scale);
            int fh = (int)Math.Ceiling(source.Height * scale);

            var bmp = new Bitmap(fw, fh, PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(source, new Rectangle(0, 0, fw, fh), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel);
            return bmp;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки фона таблиц: {ex.Message}");
            return null;
        }
    }

    public static void Paint(Graphics g, Size size)
    {
        if (FilePath == null || size.Width <= 0 || size.Height <= 0) return;

        Preload();                       // на случай, если при запуске не вызвали
        var fit = _fitTask?.Result;      // обычно уже готова
        if (fit == null || fit.Width < size.Width || fit.Height < size.Height) return;

        // вырезаем центральную часть готовой картинки 1 к 1, без масштабирования
        int x = (fit.Width - size.Width) / 2;
        int y = (fit.Height - size.Height) / 2;
        g.DrawImage(fit, new Rectangle(Point.Empty, size), x, y, size.Width, size.Height, GraphicsUnit.Pixel);
    }
}
