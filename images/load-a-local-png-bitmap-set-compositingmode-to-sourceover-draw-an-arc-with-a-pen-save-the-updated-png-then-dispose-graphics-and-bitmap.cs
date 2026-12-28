using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the program's working directory
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.png");
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");

        try
        {
            // -------------------------------------------------
            // Step 1: Create a sample PNG bitmap to work with
            // -------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var bitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    // Fill background with a light gray color
                    g.Clear(Color.LightGray);
                }

                // Save the freshly created bitmap as PNG
                bitmap.Save(inputFile, ImageFormat.Png);
            }

            // -------------------------------------------------
            // Step 2: Load the PNG, set compositing mode, draw an arc
            // -------------------------------------------------
            using (var bitmap = new Bitmap(inputFile))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Ensure the compositing mode is SourceOver (the default, but set explicitly)
                    graphics.CompositingMode = CompositingMode.SourceOver;

                    // Create a red pen with a thickness of 3 pixels
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        // Define the rectangle that bounds the arc
                        var arcRect = new Rectangle(20, 20, width - 40, height - 40);

                        // Draw an arc from 0 to 270 degrees (counter‑clockwise)
                        graphics.DrawArc(pen, arcRect, 0, 270);
                    }
                }

                // Save the modified bitmap
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // -------------------------------------------------
            // Step 3: Verify that the output file was created
            // -------------------------------------------------
            if (File.Exists(outputFile))
            {
                Console.WriteLine($"Success: Arc drawn and saved to '{outputFile}'.");
            }
            else
            {
                Console.Error.WriteLine("Error: Output file was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine($"Unhandled exception: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
