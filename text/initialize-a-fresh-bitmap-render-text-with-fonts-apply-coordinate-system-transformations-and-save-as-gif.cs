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
        // Define output path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "transformed_text.gif");

        try
        {
            const int width = 400;
            const int height = 200;

            // Create a fresh bitmap with 32‑bit ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Apply coordinate system transformations:
                    // 1. Move origin to the centre of the image
                    // 2. Rotate 45 degrees
                    // 3. Scale uniformly by 1.2
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(45f);
                    graphics.ScaleTransform(1.2f, 1.2f);

                    // Prepare text drawing resources
                    using (var fontFamily = new FontFamily("Arial"))
                    using (var font = new Font(fontFamily, 24f, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        const string text = "Aspose.Drawing GIF";

                        // Measure the string so we can centre it at the transformed origin (0,0)
                        SizeF textSize = graphics.MeasureString(text, font);
                        float drawX = -textSize.Width / 2f;
                        float drawY = -textSize.Height / 2f;

                        // Render the text
                        graphics.DrawString(text, font, brush, drawX, drawY);
                    }
                }

                // Save the bitmap as a GIF image
                bitmap.Save(outputPath, ImageFormat.Gif);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"GIF image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the GIF image – file is missing or empty.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors without swallowing them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
