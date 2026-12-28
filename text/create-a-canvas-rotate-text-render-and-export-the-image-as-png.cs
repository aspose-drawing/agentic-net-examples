using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputFileName = "rotated_text.png";

        try
        {
            // Ensure the output directory exists (current directory is safe)
            string outputPath = Path.Combine(Environment.CurrentDirectory, outputFileName);

            // Create a bitmap that will serve as the canvas
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                    // Fill background
                    using (var backgroundBrush = new SolidBrush(Color.LightYellow))
                    {
                        g.FillRectangle(backgroundBrush, 0, 0, width, height);
                    }

                    // Define the text to draw
                    const string text = "Rotated Text";
                    using (var font = new Font(FontFamily.GenericSansSerif, 32, FontStyle.Bold, GraphicsUnit.Point))
                    using (var textBrush = new SolidBrush(Color.DarkBlue))
                    {
                        // Measure the text size
                        SizeF textSize = g.MeasureString(text, font);

                        // Move origin to the center of the canvas
                        g.TranslateTransform(width / 2f, height / 2f);

                        // Rotate 45 degrees clockwise
                        g.RotateTransform(45f);

                        // Draw the text centered at the origin
                        g.DrawString(
                            text,
                            font,
                            textBrush,
                            -textSize.Width / 2f,
                            -textSize.Height / 2f);
                    }
                }

                // Save the bitmap as PNG using the Aspose.Drawing ImageFormat
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");

                // Simple verification that the file exists and has size > 0
                FileInfo fi = new FileInfo(outputPath);
                if (fi.Exists && fi.Length > 0)
                {
                    Console.WriteLine("Verification passed: file exists and is non‑empty.");
                }
                else
                {
                    Console.Error.WriteLine("Verification failed: file was not created correctly.");
                    Environment.Exit(1);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
