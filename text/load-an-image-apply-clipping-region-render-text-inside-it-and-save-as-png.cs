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
        // All operations are wrapped in a try block so that any failure is reported.
        try
        {
            // Prepare output directory (relative to the current working directory).
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Paths for the temporary source image and the final PNG.
            string sourcePath = Path.Combine(outputDir, "source.bmp");
            string resultPath = Path.Combine(outputDir, "clipped_text.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap that we will later load.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(400, 300))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background.
                    g.Clear(Color.LightSteelBlue);

                    // Draw a simple shape to make the source image recognizable.
                    using (var pen = new Pen(Color.DarkSlateGray, 4))
                    {
                        g.DrawRectangle(pen, 20, 20, 360, 260);
                    }

                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Orange)))
                    {
                        g.FillEllipse(brush, 100, 80, 200, 140);
                    }
                }

                // Save the source bitmap (BMP format is fine for loading later).
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the image, apply a clipping region, render text, save as PNG.
            // -----------------------------------------------------------------
            using (var image = new Bitmap(sourcePath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // High quality rendering options.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Define a clipping region – an ellipse in this case.
                    using (var clipPath = new GraphicsPath())
                    {
                        // The ellipse will be centered inside the image.
                        Rectangle clipRect = new Rectangle(50, 50, image.Width - 100, image.Height - 100);
                        clipPath.AddEllipse(clipRect);

                        // Apply the clipping region.
                        graphics.SetClip(clipPath);
                    }

                    // Prepare text drawing resources.
                    string text = "Clipped Text";
                    using (var font = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Measure the text to center it within the clipping area.
                        SizeF textSize = graphics.MeasureString(text, font);
                        PointF textPos = new PointF(
                            (image.Width - textSize.Width) / 2,
                            (image.Height - textSize.Height) / 2);

                        // Draw the text using a solid brush.
                        using (var textBrush = new SolidBrush(Color.FromArgb(200, Color.White)))
                        {
                            graphics.DrawString(text, font, textBrush, textPos);
                        }
                    }

                    // Remove clipping (optional, not required before saving).
                    graphics.ResetClip();
                }

                // Save the final image as PNG using the standard ImageFormat.
                image.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine($"Processing completed successfully. Result saved to: {resultPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report and rethrow.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex);
            throw;
        }
    }
}
