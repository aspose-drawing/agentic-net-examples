using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputPath = "ellipse_text.png";

        try
        {
            // Create a bitmap that serves as the drawing canvas.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing operations.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white.
                    graphics.Clear(Color.White);

                    // Use high‑quality text rendering.
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Define the ellipse bounds.
                    var ellipseRect = new RectangleF(50, 30, 300, 140);

                    // Fill the ellipse with a solid brush.
                    using (var ellipseBrush = new SolidBrush(Color.CornflowerBlue))
                    {
                        graphics.FillEllipse(ellipseBrush, ellipseRect);
                    }

                    // Draw centered text inside the ellipse.
                    using (var font = new Font("Arial", 28, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        const string text = "Hello Aspose!";

                        // Measure text size for centering.
                        var textSize = graphics.MeasureString(text, font);
                        float textX = ellipseRect.X + (ellipseRect.Width - textSize.Width) / 2;
                        float textY = ellipseRect.Y + (ellipseRect.Height - textSize.Height) / 2;

                        using (var textBrush = new SolidBrush(Color.White))
                        {
                            graphics.DrawString(text, font, textBrush, textX, textY);
                        }
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created.
            if (System.IO.File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the image file '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
