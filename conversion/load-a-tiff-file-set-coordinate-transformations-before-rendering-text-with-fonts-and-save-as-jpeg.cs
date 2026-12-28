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
        // Define file names in the current directory (no absolute paths)
        string tiffPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.tif");
        string jpegPath = Path.Combine(Directory.GetCurrentDirectory(), "output.jpg");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple TIFF image to use as input for the demo.
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200, PixelFormat.Format24bppRgb))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    g.Clear(Color.LightGray);

                    // Draw a simple shape so the TIFF is not empty
                    using (var pen = new Pen(Color.DarkSlateBlue, 3))
                    {
                        g.DrawEllipse(pen, 20, 20, 160, 160);
                    }
                }

                // Save as TIFF using Aspose.Drawing's ImageFormat
                sourceBitmap.Save(tiffPath, ImageFormat.Tiff);
                Console.WriteLine($"Created sample TIFF at: {tiffPath}");
            }

            // ------------------------------------------------------------
            // 2. Load the TIFF, apply coordinate transformations, render text,
            //    and save the result as JPEG.
            // ------------------------------------------------------------
            using (var tiffImage = (Bitmap)Image.FromFile(tiffPath))
            {
                using (var graphics = Graphics.FromImage(tiffImage))
                {
                    // Optional: improve text rendering quality
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Set up a transformation:
                    //   - Move origin to the centre of the image
                    //   - Rotate 45 degrees
                    //   - Scale by 1.5 on both axes
                    graphics.TranslateTransform(tiffImage.Width / 2f, tiffImage.Height / 2f);
                    graphics.RotateTransform(45);
                    graphics.ScaleTransform(1.5f, 1.5f);

                    // After the transform, drawing at (0,0) will appear centred,
                    // rotated and scaled.
                    using (var font = new Font(FontFamily.GenericSansSerif, 20, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        graphics.DrawString("Hello Aspose!", font, brush, 0, 0);
                    }

                    // Reset transform if further drawing is required (not needed here)
                }

                // Save the transformed image as JPEG
                tiffImage.Save(jpegPath, ImageFormat.Jpeg);
                Console.WriteLine($"Transformed image saved as JPEG at: {jpegPath}");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and exit with error code.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
