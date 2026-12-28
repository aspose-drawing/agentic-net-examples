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
        const int height = 200;
        const string outputFileName = "output.png";

        try
        {
            // Ensure the output directory exists (current directory is safe)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

            // Create a new bitmap with the desired size
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with a light color
                    graphics.Clear(Color.LightYellow);

                    // Enable high quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Define the text to draw
                    string text = "Hello, Aspose.Drawing!";

                    // Choose a font (fallback to a generic family if not installed)
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        // Measure the text to center it
                        SizeF textSize = graphics.MeasureString(text, font);
                        PointF location = new PointF(
                            (width - textSize.Width) / 2f,
                            (height - textSize.Height) / 2f);

                        // Draw the text
                        graphics.DrawString(text, font, brush, location);
                    }
                }

                // Save the bitmap as PNG using the built‑in ImageFormat
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }

            return 0; // success
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
