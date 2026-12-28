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
            // Create a temporary bitmap that will be loaded later.
            string tempPath = Path.Combine(Directory.GetCurrentDirectory(), "temp_image.png");
            const int canvasWidth = 400;
            const int canvasHeight = 200;

            using (var tempBitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                using (var g = Graphics.FromImage(tempBitmap))
                {
                    g.Clear(Color.White);
                }

                // Save the temporary bitmap as PNG.
                tempBitmap.Save(tempPath, ImageFormat.Png);
            }

            // Load the bitmap we just created.
            using (var bitmap = new Bitmap(tempPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    const string text = "Hello Aspose!";
                    // Define a specific font.
                    using (var font = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Measure the text to centre it.
                        SizeF textSize = graphics.MeasureString(text, font);
                        float textX = (bitmap.Width - textSize.Width) / 2f;
                        float textY = (bitmap.Height - textSize.Height) / 2f;

                        // Render the text.
                        graphics.DrawString(text, font, Brushes.Blue, textX, textY);

                        // Build a closed curve that surrounds the text.
                        var textRect = new RectangleF(textX, textY, textSize.Width, textSize.Height);
                        var curvePoints = new PointF[]
                        {
                            new PointF(textRect.Left - 10, textRect.Top - 10),
                            new PointF(textRect.Right + 10, textRect.Top - 10),
                            new PointF(textRect.Right + 10, textRect.Bottom + 10),
                            new PointF(textRect.Left - 10, textRect.Bottom + 10)
                        };

                        // Draw the closed curve.
                        graphics.DrawClosedCurve(Pens.Blue, curvePoints);
                    }
                }

                // Save the final image as PNG.
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }

            // Clean up the temporary file.
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
        catch (Exception ex)
        {
            // Report any errors.
            Console.Error.WriteLine("An error occurred while processing the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
