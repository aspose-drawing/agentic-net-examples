using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputFile = "output.png";

        try
        {
            // Create a bitmap that will serve as the canvas.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white.
                    graphics.Clear(Color.White);

                    // Set a high‑quality text rendering mode.
                    graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

                    // Define a font to be used for both strings.
                    using (var font = new Font("Arial", 24f, FontStyle.Regular, GraphicsUnit.Point))
                    {
                        // First string – black color.
                        using (var blackBrush = new SolidBrush(Color.Black))
                        {
                            graphics.DrawString("Hello", font, blackBrush, new PointF(10f, 10f));
                        }

                        // Second string – red color.
                        using (var redBrush = new SolidBrush(Color.Red))
                        {
                            graphics.DrawString("World", font, redBrush, new PointF(10f, 60f));
                        }
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occurred during processing.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
