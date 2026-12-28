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
        try
        {
            const int width = 400;
            const int height = 200;
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "colored_text.png");

            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics surface from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Fill background
                    graphics.Clear(Color.White);

                    // Font used for all characters
                    using (var font = new Font("Arial", 48, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        string text = "Hello";

                        // Define a distinct color for each character
                        Color[] colors = { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Blue };

                        // Starting position (some padding from left)
                        float x = 10f;
                        // Vertically center the text
                        float y = (height - font.GetHeight(graphics)) / 2f;

                        for (int i = 0; i < text.Length; i++)
                        {
                            string ch = text[i].ToString();

                            // Brush for the current character
                            using (var brush = new SolidBrush(colors[i % colors.Length]))
                            {
                                // Measure the character to know how much to advance the X coordinate
                                SizeF charSize = graphics.MeasureString(ch, font);

                                // Draw the single character at the calculated position
                                graphics.DrawString(ch, font, brush, new PointF(x, y));

                                // Advance X for the next character
                                x += charSize.Width;
                            }
                        }
                    }
                }

                // Save the resulting image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any error and exit with a non‑zero code
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
