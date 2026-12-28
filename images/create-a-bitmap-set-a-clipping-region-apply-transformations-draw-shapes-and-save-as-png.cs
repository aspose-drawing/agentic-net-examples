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
        const int height = 400;
        const string outputPath = "output.png";

        try
        {
            // Create a new bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background.
                    graphics.Clear(Color.White);

                    // -------------------------------------------------
                    // 1. Define a clipping region (an ellipse in the centre).
                    // -------------------------------------------------
                    using (var clipPath = new GraphicsPath())
                    {
                        // Add an ellipse that occupies the central 80% of the bitmap.
                        var ellipseRect = new Rectangle(
                            width / 10,
                            height / 10,
                            width * 8 / 10,
                            height * 8 / 10);
                        clipPath.AddEllipse(ellipseRect);
                        using (var clipRegion = new Region(clipPath))
                        {
                            graphics.SetClip(clipRegion, CombineMode.Replace);
                        }
                    }

                    // -------------------------------------------------
                    // 2. Apply transformations.
                    // -------------------------------------------------
                    // Move origin to centre, rotate 45°, then scale.
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(45f);
                    graphics.ScaleTransform(0.8f, 0.8f);
                    // After transformations, draw relative to the new origin.

                    // -------------------------------------------------
                    // 3. Draw shapes inside the clipped area.
                    // -------------------------------------------------
                    // Fill a rectangle (will be clipped by the ellipse).
                    using (var fillBrush = new SolidBrush(Color.FromArgb(128, Color.LightCoral)))
                    {
                        var rect = new Rectangle(-150, -100, 300, 200);
                        graphics.FillRectangle(fillBrush, rect);
                    }

                    // Draw a rotated ellipse.
                    using (var penEllipse = new Pen(Color.DarkBlue, 4))
                    {
                        var ellipse = new Rectangle(-100, -150, 200, 300);
                        graphics.DrawEllipse(penEllipse, ellipse);
                    }

                    // Draw a diagonal line crossing the centre.
                    using (var penLine = new Pen(Color.Green, 3))
                    {
                        graphics.DrawLine(penLine, -200, -200, 200, 200);
                    }

                    // Reset transformations so that subsequent drawing (if any) uses original coordinates.
                    graphics.ResetTransform();
                }

                // -------------------------------------------------
                // 4. Save the bitmap as PNG.
                // -------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created.
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to '{Path.GetFullPath(outputPath)}'.");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image file.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
