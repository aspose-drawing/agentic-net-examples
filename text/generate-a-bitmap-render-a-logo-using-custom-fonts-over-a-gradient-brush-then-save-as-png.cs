using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 800;
        const int height = 400;
        const string outputPath = "logo.png";

        try
        {
            // Create a bitmap that will hold the final image
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // ---------- Background: diagonal gradient ----------
                    var rect = new Rectangle(0, 0, width, height);
                    using (var gradientBrush = new LinearGradientBrush(
                               rect,
                               Color.FromArgb(255, 70, 130, 180),   // SteelBlue
                               Color.FromArgb(255, 255, 215, 0),    // Gold
                               LinearGradientMode.ForwardDiagonal))
                    {
                        graphics.FillRectangle(gradientBrush, rect);
                    }

                    // ---------- Draw a simple logo (white circle) ----------
                    int iconSize = 128;
                    int iconX = (width - iconSize) / 2;
                    int iconY = (height - iconSize) / 2 - 30; // slightly above center
                    using (var logoBrush = new SolidBrush(Color.White))
                    {
                        graphics.FillEllipse(logoBrush, iconX, iconY, iconSize, iconSize);
                    }

                    // ---------- Render custom text over the gradient ----------
                    string text = "Aspose.Drawing Demo";
                    using (var font = new Font("Arial", 48, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Measure text to center it
                        var textSize = graphics.MeasureString(text, font);
                        float textX = (width - textSize.Width) / 2;
                        float textY = (height / 2f) + 30; // position below the logo

                        // Semi‑transparent brush for the text
                        using (var textBrush = new SolidBrush(Color.FromArgb(200, Color.White)))
                        {
                            graphics.DrawString(text, font, textBrush, textX, textY);
                        }
                    }

                    // ---------- Optional border ----------
                    using (var borderPen = new Pen(Color.DarkSlateGray, 4))
                    {
                        graphics.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Report the error and rethrow
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
