using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define file names in the current directory
        string baseDir = Directory.GetCurrentDirectory();
        string jpegPath = Path.Combine(baseDir, "sample_input.jpg");
        string pngPath = Path.Combine(baseDir, "result_output.png");

        try
        {
            // -------------------------------------------------
            // 1. Create a simple JPEG image to act as input.
            // -------------------------------------------------
            using (var bmp = new Bitmap(400, 300))
            {
                // Fill background with light gray
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);

                    // Draw a red rectangle for visual reference
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        g.DrawRectangle(pen, new Rectangle(50, 50, 300, 200));
                    }
                }

                // Save as JPEG
                bmp.Save(jpegPath, ImageFormat.Jpeg);
            }

            // -------------------------------------------------
            // 2. Load the JPEG, render text and an arc, then save as PNG.
            // -------------------------------------------------
            using (var image = new Bitmap(jpegPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Render some text
                    string text = "Aspose.Drawing Demo";
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        // Measure text to center it
                        var textSize = graphics.MeasureString(text, font);
                        float textX = (image.Width - textSize.Width) / 2;
                        float textY = 10; // top margin
                        graphics.DrawString(text, font, brush, textX, textY);
                    }

                    // Draw an arc (a semi‑circle at the bottom)
                    using (var arcPen = Pens.Blue) // ready‑made Pen
                    {
                        // Define the bounding rectangle for the arc
                        float arcX = 100;
                        float arcY = 150;
                        float arcWidth = 200;
                        float arcHeight = 100;
                        float startAngle = 0;    // start at 0 degrees (rightmost point)
                        float sweepAngle = 180;  // sweep 180 degrees counter‑clockwise (upper half)

                        graphics.DrawArc(arcPen, arcX, arcY, arcWidth, arcHeight, startAngle, sweepAngle);
                    }
                }

                // Save the modified image as PNG
                image.Save(pngPath, ImageFormat.Png);
            }

            // -------------------------------------------------
            // 3. Verify output
            // -------------------------------------------------
            if (File.Exists(pngPath))
            {
                Console.WriteLine($"PNG image successfully created at: {pngPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the PNG output file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any errors and exit with a non‑zero code
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
