using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define file names in the current working directory (no absolute paths)
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ellipse.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple bitmap file that we will later load.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200, PixelFormat.Format24bppRgb))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill the whole bitmap with white so we have a visible background.
                    g.Clear(Color.White);
                }

                // Save the bitmap as BMP – this will be our input file.
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
                Console.WriteLine($"Created input bitmap at: {inputPath}");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap we just created.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            {
                // Obtain a Graphics object for drawing on the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve the visual quality of the ellipse.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Create a solid brush (blue) for filling the ellipse.
                    using (var brush = new SolidBrush(Color.FromArgb(255, 0, 0, 255))) // Opaque blue
                    {
                        // Define the bounding rectangle of the ellipse.
                        // Here we draw a 100x100 ellipse centered in the 200x200 image.
                        float ellipseX = 50f;
                        float ellipseY = 50f;
                        float ellipseWidth = 100f;
                        float ellipseHeight = 100f;

                        // Fill the ellipse.
                        graphics.FillEllipse(brush, ellipseX, ellipseY, ellipseWidth, ellipseHeight);
                    }
                }

                // -----------------------------------------------------------------
                // Step 3: Save the modified bitmap as PNG.
                // -----------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Ellipse drawn and saved as PNG at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow them.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Clean up the temporary input file if you wish.
            // (Comment out the line below if you want to keep the BMP for inspection.)
            try { if (File.Exists(inputPath)) File.Delete(inputPath); } catch { }
        }
    }
}
