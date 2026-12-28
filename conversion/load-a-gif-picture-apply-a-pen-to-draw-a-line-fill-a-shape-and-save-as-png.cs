using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define file names in the system temporary folder (no absolute hard‑coded paths)
        string tempFolder = Path.GetTempPath();
        string gifPath = Path.Combine(tempFolder, "sample_input.gif");
        string pngPath = Path.Combine(tempFolder, "sample_output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple GIF image to use as input.
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(200, 200))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Draw a small blue ellipse just to have some content
                    using (var brush = new SolidBrush(Color.LightBlue))
                    {
                        graphics.FillEllipse(brush, new Rectangle(30, 30, 140, 140));
                    }
                }

                // Save as GIF using the Aspose.Drawing ImageFormat.Gif property
                bitmap.Save(gifPath, ImageFormat.Gif);
            }

            // Verify that the GIF was created
            if (!File.Exists(gifPath))
                throw new FileNotFoundException("Failed to create the sample GIF image.", gifPath);

            // ------------------------------------------------------------
            // Step 2: Load the GIF, convert to a non‑indexed bitmap, draw, and save as PNG.
            // ------------------------------------------------------------
            using (var original = Image.FromFile(gifPath))
            {
                // Create a 32‑bpp ARGB bitmap to allow drawing operations
                using (var bitmap = new Bitmap(original.Width, original.Height, PixelFormat.Format32bppArgb))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        // Copy original GIF content onto the new bitmap
                        graphics.DrawImage(original, 0, 0, original.Width, original.Height);

                        // Optional: improve quality for drawing
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;

                        // Draw a red diagonal line
                        using (var pen = new Pen(Color.Red, 3))
                        {
                            graphics.DrawLine(pen, 10, 10, bitmap.Width - 10, bitmap.Height - 10);
                        }

                        // Fill a semi‑transparent green rectangle
                        using (var brush = new SolidBrush(Color.FromArgb(128, Color.Green)))
                        {
                            var rect = new Rectangle(50, 50, 100, 100);
                            graphics.FillRectangle(brush, rect);
                        }
                    }

                    // Save the modified image as PNG
                    bitmap.Save(pngPath, ImageFormat.Png);
                }
            }

            // ------------------------------------------------------------
            // Step 3: Verify the PNG output.
            // ------------------------------------------------------------
            if (File.Exists(pngPath))
            {
                Console.WriteLine("Success! PNG image saved to:");
                Console.WriteLine(pngPath);
            }
            else
            {
                throw new IOException("PNG image was not saved as expected.");
            }
        }
        catch (Exception ex)
        {
            // Report errors and exit with a non‑zero code.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
        finally
        {
            // Optional cleanup of the intermediate GIF file:
            // if (File.Exists(gifPath)) File.Delete(gifPath);
        }
    }
}
