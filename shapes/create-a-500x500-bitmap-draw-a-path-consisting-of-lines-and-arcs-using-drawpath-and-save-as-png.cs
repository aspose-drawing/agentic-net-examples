using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 500;
        const int height = 500;
        const string outputFile = "output.png";

        try
        {
            // Create a blank bitmap.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white.
                    graphics.Clear(Color.White);

                    // Create a blue pen.
                    using (var pen = new Pen(Color.Blue, 2))
                    {
                        // Build a path consisting of lines and an arc.
                        using (var path = new GraphicsPath())
                        {
                            // Start at (50,250), draw a line to (250,50).
                            path.StartFigure();
                            path.AddLine(50, 250, 250, 50);

                            // Add a semi‑circular arc (radius ~50) from the top of the line.
                            // Rectangle defines the bounding box of the full ellipse.
                            // Start angle -90° (top) sweep 180° (downwards).
                            path.AddArc(250, 50, 100, 100, -90, 180);

                            // Continue with a line to (450,250).
                            path.AddLine(350, 150, 450, 250);
                            path.CloseFigure();

                            // Draw the constructed path.
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any error without swallowing it.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
