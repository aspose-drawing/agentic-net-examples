using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        // Define working directory (relative to the executable)
        string workDir = Path.Combine(Directory.GetCurrentDirectory(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workDir);

        // File names
        string pngPath = Path.Combine(workDir, "sample_input.png");
        string gifPath = Path.Combine(workDir, "sample_output.gif");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple PNG image to use as input
            // ------------------------------------------------------------
            using (var bmp = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    using (var brush = new SolidBrush(Color.LightCoral))
                    {
                        g.FillEllipse(brush, 25, 25, 150, 150);
                    }
                }
                bmp.Save(pngPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // 2. Load the PNG, apply transformations, draw a line, save as GIF
            // ------------------------------------------------------------
            using (var image = (Bitmap)Image.FromFile(pngPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Apply a translation and a rotation
                    graphics.TranslateTransform(50f, 50f);
                    graphics.RotateTransform(45f);
                    graphics.ScaleTransform(1.2f, 1.2f);

                    // Use a blue pen, 3 pixels wide
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Draw a horizontal line; the transformation will affect its final position
                        graphics.DrawLine(pen, 0, 0, 100, 0);
                    }
                }

                // Save the modified image as GIF
                image.Save(gifPath, ImageFormat.Gif);
            }

            // ------------------------------------------------------------
            // 3. Verify that the GIF was created
            // ------------------------------------------------------------
            if (File.Exists(gifPath))
            {
                Console.WriteLine($"Success! GIF saved to: {gifPath}");
                // Optionally, report image dimensions
                using (var resultImg = Image.FromFile(gifPath))
                {
                    Console.WriteLine($"Result image size: {resultImg.Width}x{resultImg.Height} pixels");
                }
                return 0; // success exit code
            }
            else
            {
                Console.Error.WriteLine("Error: GIF file was not created.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them and exit with error code
            Console.Error.WriteLine($"Exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
        finally
        {
            // Clean up intermediate PNG if desired (optional)
            // Uncomment the following line to delete the temporary PNG after processing
            // File.Delete(pngPath);
        }
    }
}
