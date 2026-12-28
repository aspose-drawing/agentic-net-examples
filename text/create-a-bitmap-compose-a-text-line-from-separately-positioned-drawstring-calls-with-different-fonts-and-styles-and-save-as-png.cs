using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define output path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "composed_text.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(500, 150))
            // Obtain a graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background
                graphics.Clear(Color.White);

                // Improve visual quality
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // Draw first word with bold Arial
                using (var font1 = new Font("Arial", 36, FontStyle.Bold))
                using (var brush1 = new SolidBrush(Color.DarkBlue))
                {
                    graphics.DrawString("Hello", font1, brush1, new PointF(10, 30));
                }

                // Draw second word with italic Times New Roman
                using (var font2 = new Font("Times New Roman", 36, FontStyle.Italic))
                using (var brush2 = new SolidBrush(Color.DarkGreen))
                {
                    graphics.DrawString("World", font2, brush2, new PointF(150, 30));
                }

                // Draw third word with regular Courier New
                using (var font3 = new Font("Courier New", 36, FontStyle.Regular))
                using (var brush3 = new SolidBrush(Color.Maroon))
                {
                    graphics.DrawString("2023", font3, brush3, new PointF(340, 30));
                }

                // Save the composed image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
