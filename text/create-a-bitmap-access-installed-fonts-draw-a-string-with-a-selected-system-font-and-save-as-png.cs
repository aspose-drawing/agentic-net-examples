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
        const int width = 800;
        const int height = 200;
        const string outputFileName = "sample_text.png";

        // Build a safe output path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

        try
        {
            // Create a bitmap that will serve as the canvas
            using (Bitmap bitmap = new Bitmap(width, height))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Fill the background with a light color
                graphics.Clear(Color.LightYellow);

                // Retrieve installed fonts
                using (InstalledFontCollection fontCollection = new InstalledFontCollection())
                {
                    if (fontCollection.Families.Length == 0)
                    {
                        Console.Error.WriteLine("No installed fonts were found on this system.");
                        return 1;
                    }

                    // Choose the first font family that supports the regular style
                    FontFamily chosenFamily = null;
                    foreach (var family in fontCollection.Families)
                    {
                        if (family.IsStyleAvailable(FontStyle.Regular))
                        {
                            chosenFamily = family;
                            break;
                        }
                    }

                    if (chosenFamily == null)
                    {
                        Console.Error.WriteLine("No suitable font family with Regular style was found.");
                        return 1;
                    }

                    // Create a Font object (size 48 points) and draw the text
                    using (Font font = new Font(chosenFamily, 48, FontStyle.Regular, GraphicsUnit.Point))
                    using (SolidBrush textBrush = new SolidBrush(Color.DarkBlue))
                    {
                        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        string text = $"Sample using \"{chosenFamily.Name}\"";
                        PointF location = new PointF(20, (height - font.GetHeight(graphics)) / 2);
                        graphics.DrawString(text, font, textBrush, location);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
                return 0;
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
