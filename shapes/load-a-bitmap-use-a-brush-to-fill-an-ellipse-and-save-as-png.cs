using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.bmp";
        const string outputPath = "ellipse.png";

        try
        {
            // Step 1: Create a simple input bitmap (white background) and save it as BMP.
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                }

                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // Verify the input file was created.
            if (!File.Exists(inputPath))
                throw new FileNotFoundException($"Failed to create the input bitmap at '{inputPath}'.");

            // Step 2: Load the bitmap from the file.
            using (var bitmap = new Bitmap(inputPath))
            {
                // Step 3: Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve text rendering quality (not needed for ellipse but shown for completeness).
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Step 4: Create a solid brush (e.g., semi‑transparent red) and fill an ellipse.
                    using (var brush = new SolidBrush(Color.FromArgb(180, 255, 0, 0))) // Red with alpha
                    {
                        // Define the ellipse bounds (leaving a margin).
                        float margin = 20f;
                        float x = margin;
                        float y = margin;
                        float width = bitmap.Width - 2 * margin;
                        float height = bitmap.Height - 2 * margin;

                        graphics.FillEllipse(brush, x, y, width, height);
                    }
                }

                // Step 5: Save the modified bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Step 6: Verify the output file.
            if (File.Exists(outputPath))
            {
                using (var result = new Bitmap(outputPath))
                {
                    Console.WriteLine($"Successfully created '{outputPath}'.");
                    Console.WriteLine($"Dimensions: {result.Width}x{result.Height} pixels.");
                }
            }
            else
            {
                throw new IOException($"The output file '{outputPath}' was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
