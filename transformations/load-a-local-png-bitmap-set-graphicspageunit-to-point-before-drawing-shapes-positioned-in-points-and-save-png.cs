using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define relative file names
        string inputFile = Path.Combine(Environment.CurrentDirectory, "sample_input.png");
        string outputFile = Path.Combine(Environment.CurrentDirectory, "sample_output.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple input PNG if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(inputFile))
            {
                const int width = 300;
                const int height = 300;

                using (var bmp = new Bitmap(width, height))
                using (var g = Graphics.FromImage(bmp))
                using (var brush = new SolidBrush(Color.LightGray))
                {
                    // Fill background
                    g.Clear(Color.White);
                    g.FillRectangle(brush, 0, 0, width, height);
                    // Save the generated bitmap as PNG
                    bmp.Save(inputFile, ImageFormat.Png);
                    Console.WriteLine($"Created sample input image at '{inputFile}'.");
                }
            }

            // -----------------------------------------------------------------
            // Step 2: Load the PNG bitmap.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputFile))
            {
                // -----------------------------------------------------------------
                // Step 3: Obtain a Graphics object and set PageUnit to Point.
                // -----------------------------------------------------------------
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.PageUnit = GraphicsUnit.Point; // 1 point = 1/72 inch

                    // -----------------------------------------------------------------
                    // Step 4: Draw shapes using point coordinates.
                    // -----------------------------------------------------------------
                    float left = 72f;   // 1 inch
                    float top = 72f;    // 1 inch
                    float size = 144f;  // 2 inches

                    using (var pen = new Pen(Color.Red, 2f))
                    {
                        graphics.DrawRectangle(pen, left, top, size, size);
                    }

                    using (var pen = new Pen(Color.Blue, 2f))
                    {
                        graphics.DrawEllipse(pen, left, top, size, size);
                    }
                }

                // -----------------------------------------------------------------
                // Step 5: Save the modified bitmap as a new PNG file.
                // -----------------------------------------------------------------
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Modified image saved to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report errors clearly.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
