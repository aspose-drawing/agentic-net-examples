using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputFileName = "arc.png";

        try
        {
            // Ensure the output directory exists (current directory is fine)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

            // Create a new bitmap with a white background
            using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear with white so the arc is visible
                    graphics.Clear(Color.White);

                    // Optional: improve quality
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    // Define the rectangle that bounds the ellipse from which the arc will be taken
                    RectangleF arcRect = new RectangleF(20, 20, width - 40, height - 40);

                    // Use a predefined pen (blue) – Pens.Blue is a static property that returns a disposable Pen.
                    // We clone it to own the instance and be able to dispose it explicitly.
                    using (Pen pen = (Pen)Pens.Blue.Clone())
                    {
                        pen.Width = 5; // make the arc more visible
                        // Draw an arc from 45 degrees sweeping 270 degrees
                        graphics.DrawArc(pen, arcRect, 45f, 270f);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Arc image saved successfully to: {outputPath}");
            }

            // Verify that the file was created and report its size
            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                Console.WriteLine($"File size: {info.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Error: The PNG file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
