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
        const int height = 300;
        const string outputPath = "custom_shape.png";

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // ---------- Custom shape (star) ----------
                    using (var path = new GraphicsPath())
                    {
                        // Generate star points
                        PointF[] points = new PointF[10];
                        float cx = width / 2f;
                        float cy = height / 2f;
                        float outerRadius = 100f;
                        float innerRadius = 40f;

                        for (int i = 0; i < 10; i++)
                        {
                            double angle = Math.PI / 5 * i - Math.PI / 2;
                            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
                            points[i] = new PointF(
                                cx + (float)(radius * Math.Cos(angle)),
                                cy + (float)(radius * Math.Sin(angle)));
                        }

                        // Build the polygon path
                        path.AddPolygon(points);

                        // Fill the shape with a solid brush
                        using (var shapeBrush = new SolidBrush(Color.FromArgb(255, 70, 130, 180))) // SteelBlue
                        {
                            graphics.FillPath(shapeBrush, path);
                        }

                        // Optional outline
                        using (var pen = new Pen(Color.DarkBlue, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }

                    // ---------- Overlay text ----------
                    string text = "Aspose.Drawing";
                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        // Use high‑quality text rendering
                        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                        // Define font
                        using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                        {
                            // Center the text
                            var textSize = graphics.MeasureString(text, font);
                            float textX = (width - textSize.Width) / 2;
                            float textY = (height - textSize.Height) / 2;

                            graphics.DrawString(text, font, textBrush, textX, textY);
                        }
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
