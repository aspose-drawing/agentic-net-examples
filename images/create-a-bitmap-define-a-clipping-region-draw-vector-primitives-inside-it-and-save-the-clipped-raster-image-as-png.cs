using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputPath = "clipped_output.png";

        try
        {
            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white.
                    graphics.Clear(Color.White);

                    // Define a clipping region – an ellipse centered in the bitmap.
                    var clipRegion = new Region(new RectangleF(width / 4f, height / 4f, width / 2f, height / 2f));
                    graphics.SetClip(clipRegion, CombineMode.Replace);

                    // Draw a red diagonal line that extends beyond the clipping region.
                    using (var penRed = new Pen(Color.Red, 5))
                    {
                        graphics.DrawLine(penRed, 0, 0, width, height);
                    }

                    // Draw a blue rectangle that also exceeds the clipping bounds.
                    using (var penBlue = Pens.Blue)
                    {
                        graphics.DrawRectangle(penBlue, new Rectangle(0, height / 2, width, height / 2));
                    }

                    // Fill a semi‑transparent green ellipse that overflows the clip.
                    using (var brushGreen = new SolidBrush(Color.FromArgb(128, 0, 255, 0)))
                    {
                        graphics.FillEllipse(brushGreen, new RectangleF(-50, -50, width + 100, height + 100));
                    }

                    // Draw an arc inside the clipping region.
                    using (var penBlack = new Pen(Color.Black, 3))
                    {
                        graphics.DrawArc(penBlack,
                                         new RectangleF(width / 4f, height / 4f, width / 2f, height / 2f),
                                         0, 270);
                    }

                    // Optionally reset clipping to draw a border around the whole image.
                    graphics.ResetClip();
                    using (var penGray = new Pen(Color.Gray, 2))
                    {
                        graphics.DrawRectangle(penGray, 0, 0, width - 1, height - 1);
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written.
            if (System.IO.File.Exists(outputPath))
            {
                Console.WriteLine($"Image saved successfully to '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine($"Failed to save image to '{outputPath}'.");
                Environment.Exit(1);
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
