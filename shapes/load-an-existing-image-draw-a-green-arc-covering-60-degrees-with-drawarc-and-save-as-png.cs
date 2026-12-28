using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        try
        {
            // Prepare a sample input image in the current directory.
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.png");
            if (!File.Exists(inputPath))
            {
                using (var bmp = new Bitmap(200, 200))
                {
                    using (var g = Graphics.FromImage(bmp))
                    {
                        // Fill background.
                        g.Clear(Color.LightGray);

                        // Draw a simple shape so the image is not completely empty.
                        using (var brush = new SolidBrush(Color.LightBlue))
                        {
                            g.FillEllipse(brush, 50, 50, 100, 100);
                        }
                    }

                    // Save the generated bitmap as PNG.
                    bmp.Save(inputPath, ImageFormat.Png);
                }

                Console.WriteLine($"Created sample input image at '{inputPath}'.");
            }

            // Load the existing image.
            using (Image img = Image.FromFile(inputPath))
            {
                // Obtain a Graphics object for drawing.
                using (Graphics graphics = Graphics.FromImage(img))
                {
                    // Create a green pen with a reasonable thickness.
                    using (Pen greenPen = new Pen(Color.Green, 5))
                    {
                        // Define the bounding rectangle for the arc.
                        RectangleF arcRect = new RectangleF(
                            20,                                   // X
                            20,                                   // Y
                            img.Width - 40,                       // Width
                            img.Height - 40);                     // Height

                        // Draw a 60‑degree arc starting at 0 degrees (clockwise).
                        graphics.DrawArc(greenPen, arcRect, 0f, 60f);
                    }
                }

                // Save the modified image as PNG.
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");
                img.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Arc drawn and saved to '{outputPath}'.");
            }

            return 0; // Success
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
            return 1; // Non‑zero exit code indicates failure
        }
    }
}
