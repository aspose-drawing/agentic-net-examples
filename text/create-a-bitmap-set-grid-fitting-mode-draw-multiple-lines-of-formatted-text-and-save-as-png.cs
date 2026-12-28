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
        const int height = 600;
        const string outputPath = "grid_fitted_text.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with a light color.
                    graphics.Clear(Color.LightYellow);

                    // Set the grid fitting mode for text rendering.
                    graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;

                    // Optional: improve overall rendering quality.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Prepare a font and brush.
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        // Define a rectangle that will contain the text.
                        var layoutRect = new RectangleF(50, 50, width - 100, height - 100);

                        // Create a StringFormat to control alignment and line spacing.
                        var format = new StringFormat
                        {
                            Alignment = StringAlignment.Near,          // Left align
                            LineAlignment = StringAlignment.Near,      // Top align
                            Trimming = StringTrimming.Word,
                            FormatFlags = StringFormatFlags.LineLimit
                        };

                        // Sample multiline text.
                        string[] lines =
                        {
                            "Aspose.Drawing Demo",
                            "-------------------",
                            "This image demonstrates:",
                            "• Grid‑fitted text rendering",
                            "• Multiple formatted lines",
                            "• Proper disposal of GDI+ objects"
                        };

                        // Draw each line manually to control vertical spacing.
                        float lineHeight = font.GetHeight(graphics) * 1.2f; // 20% extra spacing
                        float y = layoutRect.Y;

                        foreach (var line in lines)
                        {
                            var lineRect = new RectangleF(layoutRect.X, y, layoutRect.Width, lineHeight);
                            graphics.DrawString(line, font, brush, lineRect, format);
                            y += lineHeight;
                        }
                    }

                    // Draw a border around the text area.
                    using (var pen = new Pen(Color.DarkGray, 2))
                    {
                        graphics.DrawRectangle(pen, 45, 45, width - 90, height - 90);
                    }

                    // Save the bitmap as PNG.
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
