using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        try
        {
            // Define output file path (relative to the current directory)
            string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

            // Create a bitmap with ARGB pixel format
            using (var bitmap = new Bitmap(400, 200, PixelFormat.Format32bppArgb))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill the entire bitmap with a light gray background
                using (var backgroundBrush = new SolidBrush(Color.LightGray))
                {
                    graphics.FillRectangle(backgroundBrush, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
                }

                // Draw a semi‑transparent blue rectangle as an overlay
                using (var overlayBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                {
                    var overlayRect = new Rectangle(50, 50, 300, 100);
                    graphics.FillRectangle(overlayBrush, overlayRect);
                }

                // Choose a font. Prefer Arial if installed; otherwise fall back to the first available family.
                Font font;
                try
                {
                    font = new Font("Arial", 24f, FontStyle.Bold, GraphicsUnit.Point);
                }
                catch
                {
                    var installedFonts = new InstalledFontCollection();
                    if (installedFonts.Families.Length == 0)
                        throw new InvalidOperationException("No installed fonts are available.");
                    var fallbackFamily = installedFonts.Families[0];
                    font = new Font(fallbackFamily, 24f, FontStyle.Bold, GraphicsUnit.Point);
                }

                using (font)
                using (var textBrush = new SolidBrush(Color.White))
                {
                    // Improve text quality
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Draw the text inside the overlay rectangle
                    var text = "Hello Aspose.Drawing!";
                    var layoutRect = new RectangleF(60f, 80f, 280f, 40f);
                    graphics.DrawString(text, font, textBrush, layoutRect);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
