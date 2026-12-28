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
        // Prepare a working folder in the user's temporary directory
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        try
        {
            Directory.CreateDirectory(workFolder);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create working directory '{workFolder}': {ex.Message}");
            return;
        }

        string gifPath = Path.Combine(workFolder, "sample.gif");
        string tiffPath = Path.Combine(workFolder, "result.tiff");

        // -----------------------------------------------------------------
        // Step 1: Create a simple GIF image programmatically (no external files)
        // -----------------------------------------------------------------
        try
        {
            using (var bmp = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    // Fill background
                    g.Clear(Color.LightBlue);

                    // Draw a border rectangle
                    using (var pen = new Pen(Color.DarkBlue, 3))
                    {
                        g.DrawRectangle(pen, 10, 10, 180, 180);
                    }
                }

                // Save as GIF
                bmp.Save(gifPath, ImageFormat.Gif);
                Console.WriteLine($"Created sample GIF at: {gifPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error while creating GIF: {ex.Message}");
            return;
        }

        // -----------------------------------------------------------------
        // Step 2: Load the GIF, draw a filled shape and some text, then save as TIFF
        // -----------------------------------------------------------------
        try
        {
            using (var image = Image.FromFile(gifPath))
            {
                using (var g = Graphics.FromImage(image))
                {
                    // Enable high quality rendering
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Fill an ellipse with a semi‑transparent yellow brush
                    using (var ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                    {
                        g.FillEllipse(ellipseBrush, 50, 50, 100, 100);
                    }

                    // Draw a string over the image
                    using (var textBrush = new SolidBrush(Color.Black))
                    {
                        // Use a system font; you can replace with any installed font family
                        using (var font = new Font(SystemFonts.DefaultFont.FontFamily, 16, FontStyle.Bold))
                        {
                            string text = "Hello Aspose!";
                            PointF textLocation = new PointF(20, 150);
                            g.DrawString(text, font, textBrush, textLocation);
                        }
                    }
                }

                // Save the modified image as TIFF
                image.Save(tiffPath, ImageFormat.Tiff);
                Console.WriteLine($"Saved TIFF image at: {tiffPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
            return;
        }

        // -----------------------------------------------------------------
        // Step 3: Verify the output file exists
        // -----------------------------------------------------------------
        if (File.Exists(tiffPath))
        {
            Console.WriteLine("Operation completed successfully. TIFF file is ready for use.");
        }
        else
        {
            Console.Error.WriteLine("Failed to create the TIFF file.");
        }
    }
}
