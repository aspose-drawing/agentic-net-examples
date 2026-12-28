using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const string bmpFileName = "sample.bmp";
        const string tiffFileName = "output.tiff";

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple BMP image to work with.
            // ------------------------------------------------------------
            using (var bmp = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    // Fill background with a light gray color.
                    g.Clear(Color.LightGray);

                    // Draw a thin black rectangle border.
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        g.DrawRectangle(pen, 0, 0, bmp.Width - 1, bmp.Height - 1);
                    }
                }

                // Save the bitmap as BMP.
                bmp.Save(bmpFileName, ImageFormat.Bmp);
                Console.WriteLine($"Created BMP file: {bmpFileName}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the BMP, fill a shape with a brush, and save as TIFF.
            // ------------------------------------------------------------
            using (var image = new Bitmap(bmpFileName))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define a semi‑transparent blue brush.
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        // Define the ellipse bounds (centered).
                        var ellipseRect = new Rectangle(50, 50, 100, 100);
                        graphics.FillEllipse(brush, ellipseRect);
                    }

                    // Save the modified image as TIFF.
                    image.Save(tiffFileName, ImageFormat.Tiff);
                    Console.WriteLine($"Saved TIFF file: {tiffFileName}");
                }
            }

            // ------------------------------------------------------------
            // Step 3: Verify that the TIFF file exists and report its size.
            // ------------------------------------------------------------
            if (File.Exists(tiffFileName))
            {
                var fileInfo = new FileInfo(tiffFileName);
                Console.WriteLine($"TIFF file verified. Size: {fileInfo.Length} bytes.");
                return 0; // success
            }
            else
            {
                Console.Error.WriteLine("Error: TIFF file was not created.");
                return 1; // failure
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"Exception: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
