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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "ellipse_scaled.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(400, 300))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Create a GraphicsPath and add an ellipse (untransformed)
                using (var path = new GraphicsPath())
                {
                    // Ellipse fits inside the rectangle (50,50)-(350,250)
                    var ellipseRect = new RectangleF(50f, 50f, 300f, 200f);
                    path.AddEllipse(ellipseRect);

                    // Create a scaling matrix (e.g., 1.5× width, 0.5× height)
                    using (var scaleMatrix = new Matrix())
                    {
                        scaleMatrix.Scale(1.5f, 0.5f);
                        // Apply the transformation to the path geometry
                        path.Transform(scaleMatrix);
                    }

                    // Draw the transformed path using a blue pen
                    graphics.DrawPath(Pens.Blue, path);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
