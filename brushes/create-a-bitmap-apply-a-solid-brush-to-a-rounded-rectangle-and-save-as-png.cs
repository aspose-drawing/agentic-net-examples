using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const float cornerRadius = 20f;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "rounded.png");

        try
        {
            // Create bitmap and graphics objects
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var brush = new SolidBrush(Color.CornflowerBlue))
            using (var path = new GraphicsPath())
            {
                // Enable high‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                float x = 0f;
                float y = 0f;
                float w = width;
                float h = height;
                float r = cornerRadius;

                // Build rounded‑rectangle path
                path.AddArc(x, y, r * 2, r * 2, 180, 90);                     // top‑left
                path.AddLine(x + r, y, x + w - r, y);                         // top edge
                path.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);        // top‑right
                path.AddLine(x + w, y + r, x + w, y + h - r);                // right edge
                path.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90); // bottom‑right
                path.AddLine(x + w - r, y + h, x + r, y + h);                // bottom edge
                path.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);         // bottom‑left
                path.CloseFigure();

                // Fill the rounded rectangle
                graphics.FillPath(brush, path);

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Rounded rectangle image saved successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
