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
        const string outputPath = "output.png";

        // Create a bitmap that will hold the drawing.
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill the background with white.
                graphics.Clear(Color.White);

                // Enable grid fitting for text rendering.
                graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;

                // Retrieve the installed fonts on the system.
                using (var installedFonts = new InstalledFontCollection())
                {
                    // Pick the first regular style font family that is available.
                    FontFamily chosenFamily = null;
                    foreach (var family in installedFonts.Families)
                    {
                        if (family.IsStyleAvailable(FontStyle.Regular))
                        {
                            chosenFamily = family;
                            break;
                        }
                    }

                    if (chosenFamily == null)
                    {
                        Console.Error.WriteLine("No suitable installed font found on this machine.");
                        return;
                    }

                    // Create a Font object from the chosen family.
                    using (var font = new Font(chosenFamily, 48f, FontStyle.Regular, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        const string text = "GridFit Text";
                        // Draw the text at a convenient location.
                        graphics.DrawString(text, font, brush, new PointF(10f, 60f));
                    }
                }
            }

            // Save the bitmap as a PNG file.
            bitmap.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Image successfully saved to '{outputPath}'.");
        }
    }
}
