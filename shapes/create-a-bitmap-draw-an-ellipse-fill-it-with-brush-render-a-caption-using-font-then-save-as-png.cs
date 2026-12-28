using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputFileName = "ellipse_caption.png";

        // Ensure any previous file is removed to avoid false positives.
        if (File.Exists(outputFileName))
        {
            try
            {
                File.Delete(outputFileName);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to delete existing file '{outputFileName}': {ex.Message}");
                return 1;
            }
        }

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white.
                    graphics.Clear(Color.White);

                    // Set high‑quality text rendering.
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Define the ellipse bounds.
                    var ellipseRect = new RectangleF(50, 30, 300, 200);

                    // Fill the ellipse with a light blue brush.
                    using (var fillBrush = new SolidBrush(Color.FromArgb(173, 216, 230))) // LightBlue
                    {
                        graphics.FillEllipse(fillBrush, ellipseRect);
                    }

                    // Draw the ellipse outline with a dark blue pen.
                    using (var outlinePen = new Pen(Color.DarkBlue, 2))
                    {
                        graphics.DrawEllipse(outlinePen, ellipseRect.X, ellipseRect.Y, ellipseRect.Width, ellipseRect.Height);
                    }

                    // Prepare caption text.
                    const string caption = "Aspose.Drawing Ellipse";
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Measure the text to center it.
                        var textSize = graphics.MeasureString(caption, font);
                        float textX = (width - textSize.Width) / 2;
                        float textY = (height - textSize.Height) / 2;

                        // Draw the caption using a solid black brush.
                        using (var textBrush = new SolidBrush(Color.Black))
                        {
                            graphics.DrawString(caption, font, textBrush, textX, textY);
                        }
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputFileName, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty.
            if (!File.Exists(outputFileName))
            {
                Console.Error.WriteLine($"Failed to create output file '{outputFileName}'.");
                return 1;
            }

            var fileInfo = new FileInfo(outputFileName);
            if (fileInfo.Length == 0)
            {
                Console.Error.WriteLine($"Output file '{outputFileName}' is empty.");
                return 1;
            }

            Console.WriteLine($"Image successfully created: {outputFileName} ({fileInfo.Length} bytes)");
            return 0;
        }
        catch (Exception ex)
        {
            // Report the error and exit with error code.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
