using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");

        try
        {
            // Create a new bitmap with the desired size.
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Enable anti‑aliasing for smoother edges.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Clear background to white.
                    graphics.Clear(Color.White);

                    // Define a circular path to fill.
                    using (GraphicsPath circlePath = new GraphicsPath())
                    {
                        // Add an ellipse that fits inside the bitmap.
                        circlePath.AddEllipse(20, 20, width - 40, height - 40);

                        // Fill the ellipse with a solid blue brush.
                        using (Brush fillBrush = Brushes.Blue)
                        {
                            graphics.FillPath(fillBrush, circlePath);
                        }
                    }

                    // Draw an arc (half circle) over the same area using a blue pen.
                    using (Pen arcPen = Pens.Blue)
                    {
                        Rectangle arcRect = new Rectangle(20, 20, width - 40, height - 40);
                        // Start at 0 degrees, sweep 180 degrees (top half of the circle).
                        graphics.DrawArc(arcPen, arcRect, 0, 180);
                    }

                    // Save the resulting image as PNG.
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully created at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
