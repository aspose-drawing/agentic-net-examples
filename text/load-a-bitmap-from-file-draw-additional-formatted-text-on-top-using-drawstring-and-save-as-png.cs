using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const string inputFileName = "input.bmp";
        const string outputFileName = "output.png";

        try
        {
            // Create a sample bitmap to work with.
            CreateSampleInputImage(inputFileName);

            // Load the bitmap, draw text, and save as PNG.
            using (var bitmap = new Bitmap(inputFileName))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                using (var font = new Font("Arial", 24, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.DarkRed))
                {
                    var text = "Hello Aspose!";
                    var location = new PointF(10, 30);
                    graphics.DrawString(text, font, brush, location);
                }

                bitmap.Save(outputFileName, ImageFormat.Png);
            }

            // Verify output.
            if (File.Exists(outputFileName))
                Console.WriteLine($"Success: '{outputFileName}' has been created.");
            else
                Console.Error.WriteLine($"Error: Expected output file '{outputFileName}' was not found.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }

    /// <summary>
    /// Creates a simple bitmap file that will be used as the input image.
    /// The image is a 200x100 rectangle filled with a light‑blue background.
    /// </summary>
    /// <param name="path">Relative path where the bitmap will be saved.</param>
    private static void CreateSampleInputImage(string path)
    {
        const int width = 200;
        const int height = 100;

        using (var bmp = new Bitmap(width, height))
        using (var g = Graphics.FromImage(bmp))
        {
            // Fill background.
            g.Clear(Color.LightBlue);

            // Draw a border.
            using (var pen = new Pen(Color.Navy, 2))
            {
                g.DrawRectangle(pen, 0, 0, width - 1, height - 1);
            }

            // Save as BMP.
            bmp.Save(path, ImageFormat.Bmp);
        }
    }
}
