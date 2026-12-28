using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define canvas size
            const int canvasWidth = 400;
            const int canvasHeight = 300;

            // Create a bitmap that will serve as the drawing canvas
            using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white
                    graphics.Clear(Color.White);

                    // Use the built‑in blue pen for simplicity
                    Pen bluePen = Pens.Blue;

                    // Horizontal lines
                    for (int y = 20; y <= canvasHeight - 20; y += 40)
                    {
                        graphics.DrawLine(bluePen, 10, y, canvasWidth - 10, y);
                    }

                    // Diagonal lines
                    graphics.DrawLine(bluePen, 0, 0, canvasWidth, canvasHeight);
                    graphics.DrawLine(bluePen, canvasWidth, 0, 0, canvasHeight);

                    // Vertical line in the center
                    graphics.DrawLine(bluePen, canvasWidth / 2, 0, canvasWidth / 2, canvasHeight);
                }

                // Determine output path (relative to the current directory)
                string outputFileName = "lines.png";
                string outputPath = Path.Combine(Environment.CurrentDirectory, outputFileName);

                // Save the bitmap as a PNG image
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
