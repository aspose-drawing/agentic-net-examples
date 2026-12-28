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
        // Define image size and output path
        const int width = 400;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        // Create a bitmap and draw two strings in different colors
        using (var bitmap = new Bitmap(width, height))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background
                graphics.Clear(Color.White);

                // Define a font to use for both strings
                using (var font = new Font("Arial", 32, FontStyle.Bold, GraphicsUnit.Point))
                {
                    // Draw first string in red
                    using (var redBrush = new SolidBrush(Color.Red))
                    {
                        graphics.DrawString("Hello", font, redBrush, new PointF(10, 10));
                    }

                    // Draw second string in blue
                    using (var blueBrush = new SolidBrush(Color.Blue))
                    {
                        graphics.DrawString("World", font, blueBrush, new PointF(10, 70));
                    }
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created successfully
        if (File.Exists(outputPath))
        {
            var info = new FileInfo(outputPath);
            Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
        }
        else
        {
            Console.Error.WriteLine("Failed to save the image.");
        }
    }
}
