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
        // Define output file name (relative to the current working directory)
        const string outputFileName = "output.png";

        try
        {
            // Create a bitmap with a white background
            using (var bitmap = new Bitmap(400, 200))
            {
                // Draw on the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);
                    // Improve text rendering quality
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // First word – Arial, bold, red
                    using (var font1 = new Font("Arial", 24, FontStyle.Bold))
                    using (var brush1 = new SolidBrush(Color.Red))
                    {
                        graphics.DrawString("Hello", font1, brush1, new PointF(20, 20));
                    }

                    // Second word – Times New Roman, italic, green
                    using (var font2 = new Font("Times New Roman", 20, FontStyle.Italic))
                    using (var brush2 = new SolidBrush(Color.Green))
                    {
                        graphics.DrawString("World", font2, brush2, new PointF(20, 70));
                    }

                    // Third word – Courier New, regular, blue
                    using (var font3 = new Font("Courier New", 22, FontStyle.Regular))
                    using (var brush3 = new SolidBrush(Color.Blue))
                    {
                        graphics.DrawString("Aspose.Drawing", font3, brush3, new PointF(20, 120));
                    }
                }

                // Ensure the output directory exists
                string outputPath = Path.GetFullPath(outputFileName);
                string outputDir = Path.GetDirectoryName(outputPath);
                if (!Directory.Exists(outputDir))
                {
                    Directory.CreateDirectory(outputDir);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex);
            throw;
        }
    }
}
