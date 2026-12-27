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
        // Define file names in the current working directory
        string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "source.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple source image programmatically
            // -------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    g.Clear(Color.LightGray);

                    // Draw a blue ellipse for visual interest
                    using (var ellipseBrush = new SolidBrush(Color.Blue))
                    {
                        g.FillEllipse(ellipseBrush, 50, 50, 100, 100);
                    }
                }

                // Save the bitmap as BMP (any format works for the demo)
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -------------------------------------------------
            // Step 2: Load the image, overlay rectangle and text
            // -------------------------------------------------
            using (var image = Image.FromFile(sourcePath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Optional: improve text rendering quality
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define a semi‑transparent yellow rectangle
                    var overlayRect = new Rectangle(20, 20, 160, 160);
                    using (var rectBrush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                    {
                        graphics.FillRectangle(rectBrush, overlayRect);
                    }

                    // Draw sample text inside the rectangle
                    using (var textBrush = new SolidBrush(Color.Black))
                    using (var font = new Font("Arial", 16, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        string text = "Sample Text";
                        var textLocation = new PointF(30, 30);
                        graphics.DrawString(text, font, textBrush, textLocation);
                    }

                    // Save the modified image as PNG
                    image.Save(outputPath, ImageFormat.Png);
                }
            }

            // -------------------------------------------------
            // Step 3: Verify that the output file was created
            // -------------------------------------------------
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Success: output image saved to \"{outputPath}\"");
            }
            else
            {
                Console.Error.WriteLine("Error: output image was not created.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine($"Exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Clean up the temporary source file (optional)
            try
            {
                if (File.Exists(sourcePath))
                {
                    File.Delete(sourcePath);
                }
            }
            catch
            {
                // Ignored – not critical for the demo
            }
        }
    }
}
