using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Determine working directory and file paths
            string baseDir = Directory.GetCurrentDirectory();
            string sourcePath = Path.Combine(baseDir, "source.png");
            string resultPath = Path.Combine(baseDir, "result.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it to disk.
            // -----------------------------------------------------------------
            using (var sourceBmp = new Bitmap(200, 200))
            {
                // Obtain a Graphics object from the bitmap
                using (var g = Graphics.FromImage(sourceBmp))
                {
                    // Fill background with a light gray color
                    g.Clear(Color.LightGray);
                }

                // Save the bitmap as PNG
                sourceBmp.Save(sourcePath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap, apply a PathGradientBrush to a central square,
            //         and save the modified image.
            // -----------------------------------------------------------------
            using (var bmp = new Bitmap(sourcePath))
            {
                // Obtain a Graphics object from the loaded bitmap
                using (var graphics = Graphics.FromImage(bmp))
                {
                    // Define the central square dimensions
                    int squareSize = 80;
                    int left = (bmp.Width - squareSize) / 2;
                    int top = (bmp.Height - squareSize) / 2;

                    // Create the four corner points of the square
                    Point[] squarePoints = new Point[]
                    {
                        new Point(left, top),
                        new Point(left + squareSize, top),
                        new Point(left + squareSize, top + squareSize),
                        new Point(left, top + squareSize)
                    };

                    // Initialize the PathGradientBrush with the square points
                    using (var gradientBrush = new PathGradientBrush(squarePoints))
                    {
                        // Set the center color and the surrounding colors
                        gradientBrush.CenterColor = Color.Yellow;
                        gradientBrush.SurroundColors = new Color[]
                        {
                            Color.Blue, Color.Blue, Color.Blue, Color.Blue
                        };

                        // Fill the central square with the gradient brush
                        graphics.FillRectangle(gradientBrush, left, top, squareSize, squareSize);
                    }
                }

                // Save the resulting image as PNG
                bmp.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine($"Result image successfully saved to: {resultPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
