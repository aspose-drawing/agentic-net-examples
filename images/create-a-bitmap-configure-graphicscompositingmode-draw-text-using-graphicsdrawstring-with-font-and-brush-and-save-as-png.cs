using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_output.png");

        // Create a bitmap with a defined size
        using (Bitmap bitmap = new Bitmap(400, 200))
        {
            // Obtain a Graphics object from the bitmap
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Configure compositing mode (SourceOver blends with background)
                graphics.CompositingMode = CompositingMode.SourceOver;

                // Optional: improve text rendering quality
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Fill the background with a light color
                graphics.Clear(Color.LightGray);

                // Create a font (ensure the family exists on the host machine)
                using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                {
                    // Create a brush for the text color
                    using (Brush brush = new SolidBrush(Color.DarkBlue))
                    {
                        // Draw the string onto the bitmap
                        string text = "Hello Aspose.Drawing!";
                        PointF location = new PointF(10, 70);
                        graphics.DrawString(text, font, brush, location);
                    }
                }
            }

            // Save the bitmap as a PNG file
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created
        if (File.Exists(outputPath))
        {
            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        else
        {
            // Do not swallow the failure; throw an exception to indicate the problem
            throw new InvalidOperationException($"Failed to create the image file at {outputPath}");
        }
    }
}
