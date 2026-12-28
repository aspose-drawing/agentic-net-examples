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
        const int width = 800;
        const int height = 600;
        const string outputPath = "output.png";

        try
        {
            // Create a new bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Fill background with a vertical linear gradient (light blue to dark blue)
                    var rect = new Rectangle(0, 0, width, height);
                    using (var bgBrush = new LinearGradientBrush(
                        rect,
                        Color.LightBlue,
                        Color.DarkBlue,
                        LinearGradientMode.Vertical))
                    {
                        graphics.FillRectangle(bgBrush, rect);
                    }

                    // Draw a semi‑transparent yellow rectangle
                    using (var rectBrush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                    using (var rectPen = new Pen(Color.Orange, 3))
                    {
                        var innerRect = new Rectangle(100, 100, 300, 200);
                        graphics.FillRectangle(rectBrush, innerRect);
                        graphics.DrawRectangle(rectPen, innerRect);
                    }

                    // Draw a red ellipse with a thick border
                    using (var ellipsePen = new Pen(Color.Red, 5))
                    {
                        var ellipseRect = new Rectangle(450, 100, 250, 150);
                        graphics.DrawEllipse(ellipsePen, ellipseRect);
                    }

                    // Draw a diagonal green line
                    using (var linePen = new Pen(Color.Green, 2))
                    {
                        graphics.DrawLine(linePen, 0, height, width, 0);
                    }

                    // Render text with a shadow effect
                    string text = "Aspose.Drawing Demo";
                    using (var textFont = new Font("Arial", 48, FontStyle.Bold, GraphicsUnit.Point))
                    using (var shadowBrush = new SolidBrush(Color.FromArgb(150, Color.Black)))
                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        // Measure text size
                        var textSize = graphics.MeasureString(text, textFont);
                        float textX = (width - textSize.Width) / 2;
                        float textY = (height - textSize.Height) / 2;

                        // Shadow
                        graphics.DrawString(text, textFont, shadowBrush, textX + 4, textY + 4);
                        // Main text
                        graphics.DrawString(text, textFont, textBrush, textX, textY);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}'. Size: {fileInfo.Length} bytes.");
                }
                else
                {
                    Console.Error.WriteLine($"Error: The file '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: The file '{outputPath}' was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report the error
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
