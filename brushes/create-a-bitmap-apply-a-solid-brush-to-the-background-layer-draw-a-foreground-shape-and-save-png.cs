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
            const int width = 400;
            const int height = 300;
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // Create a bitmap that will serve as the canvas.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // ---------- Background ----------
                    // Fill the entire bitmap with a solid light‑blue color.
                    using (var backgroundBrush = new SolidBrush(Color.LightBlue))
                    {
                        graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                    }

                    // ---------- Foreground shape ----------
                    // Draw a yellow ellipse with a semi‑transparent fill and a red outline.
                    using (var ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                    {
                        graphics.FillEllipse(ellipseBrush, 50, 50, 300, 200);
                    }

                    using (var pen = new Pen(Color.Red, 5))
                    {
                        graphics.DrawEllipse(pen, 50, 50, 300, 200);
                    }
                }

                // Save the result as a PNG file.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written and report its dimensions.
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image saved successfully to '{outputPath}'.");
                using (var savedImage = Image.FromFile(outputPath))
                {
                    Console.WriteLine($"Saved image size: {savedImage.Width}x{savedImage.Height}.");
                }
            }
            else
            {
                Console.Error.WriteLine("Failed to save the image file.");
            }
        }
        catch (Exception ex)
        {
            // Report the error and rethrow.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
