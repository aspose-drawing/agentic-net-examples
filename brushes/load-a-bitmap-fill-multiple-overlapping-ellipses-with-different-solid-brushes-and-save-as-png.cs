using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare file paths (relative to the current working directory)
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.bmp");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a blank bitmap and store it as the input file.
            // -----------------------------------------------------------------
            const int canvasWidth = 400;
            const int canvasHeight = 400;

            using (var tempBitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                using (var g = Graphics.FromImage(tempBitmap))
                {
                    // Fill the background with white so the ellipses are visible.
                    g.Clear(Color.White);
                }

                // Save as BMP – this will be the file we later load.
                tempBitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap, draw overlapping ellipses, and save as PNG.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define semi‑transparent brushes with distinct colors.
                    using (var redBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    using (var greenBrush = new SolidBrush(Color.FromArgb(128, Color.Green)))
                    using (var blueBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        // Draw three overlapping ellipses.
                        graphics.FillEllipse(redBrush,   50,  50, 300, 200);
                        graphics.FillEllipse(greenBrush,100, 100, 300, 200);
                        graphics.FillEllipse(blueBrush, 150, 150, 300, 200);
                    }
                }

                // Save the result as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Successfully created '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and exit with a non‑zero code.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
