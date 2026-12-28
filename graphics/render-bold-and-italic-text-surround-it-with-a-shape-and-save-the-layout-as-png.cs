using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 500;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "TextWithShape.png");

        try
        {
            using (var bitmap = new Bitmap(width, height))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Background
                    graphics.Clear(Color.White);

                    // High‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    string text = "Bold & Italic";

                    // Font with both Bold and Italic styles
                    using (var font = new Font(FontFamily.GenericSansSerif, 36, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point))
                    {
                        // Measure the text
                        SizeF textSize = graphics.MeasureString(text, font);

                        const int padding = 20;
                        RectangleF textRect = new RectangleF(
                            (width - textSize.Width) / 2 - padding,
                            (height - textSize.Height) / 2 - padding,
                            textSize.Width + 2 * padding,
                            textSize.Height + 2 * padding);

                        // Draw a rounded rectangle around the text
                        using (var path = new GraphicsPath())
                        {
                            const float radius = 15f;
                            AddRoundedRectangle(path, textRect, radius);
                            using (var shapePen = new Pen(Color.DarkBlue, 3))
                            {
                                graphics.DrawPath(shapePen, path);
                            }
                        }

                        // Draw the text centered inside the rectangle
                        using (var textBrush = new SolidBrush(Color.Black))
                        {
                            PointF textLocation = new PointF(
                                (width - textSize.Width) / 2,
                                (height - textSize.Height) / 2);
                            graphics.DrawString(text, font, textBrush, textLocation);
                        }
                    }
                }

                // Save as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image saved successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during image creation: {ex.Message}");
            Console.Error.WriteLine(ex);
        }
    }

    // Helper to add a rounded rectangle to a GraphicsPath
    private static void AddRoundedRectangle(GraphicsPath path, RectangleF rect, float radius)
    {
        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return;
        }

        float diameter = radius * 2;

        // Top‑left corner
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        // Top edge
        path.AddLine(rect.X + radius, rect.Y, rect.Right - radius, rect.Y);
        // Top‑right corner
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        // Right edge
        path.AddLine(rect.Right, rect.Y + radius, rect.Right, rect.Bottom - radius);
        // Bottom‑right corner
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        // Bottom edge
        path.AddLine(rect.Right - radius, rect.Bottom, rect.X + radius, rect.Bottom);
        // Bottom‑left corner
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        // Left edge
        path.AddLine(rect.X, rect.Bottom - radius, rect.X, rect.Y + radius);
        path.CloseFigure();
    }
}
