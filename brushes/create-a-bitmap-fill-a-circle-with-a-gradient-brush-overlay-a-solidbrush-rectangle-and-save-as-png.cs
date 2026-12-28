using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gradient_circle.png");

        try
        {
            const int width = 400;
            const int height = 400;

            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Define the bounding rectangle for the circle
                    Rectangle circleRect = new Rectangle(50, 50, 300, 300);

                    // Create a path that contains the ellipse (circle)
                    using (GraphicsPath ellipsePath = new GraphicsPath())
                    {
                        ellipsePath.AddEllipse(circleRect);

                        // Create a PathGradientBrush for a radial gradient
                        using (PathGradientBrush gradientBrush = new PathGradientBrush(ellipsePath))
                        {
                            // Center color (inner) and surrounding color (outer)
                            gradientBrush.CenterColor = Color.FromArgb(255, 30, 144, 255); // DodgerBlue
                            gradientBrush.SurroundColors = new[] { Color.FromArgb(255, 173, 216, 230) }; // LightBlue

                            // Fill the ellipse with the gradient brush
                            graphics.FillEllipse(gradientBrush, circleRect);
                        }
                    }

                    // Overlay a semi‑transparent solid rectangle
                    using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        Rectangle overlayRect = new Rectangle(150, 150, 100, 100);
                        graphics.FillRectangle(solidBrush, overlayRect);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
