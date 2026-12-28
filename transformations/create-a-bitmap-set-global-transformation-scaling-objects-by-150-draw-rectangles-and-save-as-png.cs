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
            const int width = 200;
            const int height = 200;

            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: make drawing smoother.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Clear the background.
                    graphics.Clear(Color.White);

                    // Apply a global scaling transformation of 150% (1.5x).
                    graphics.ScaleTransform(1.5f, 1.5f);

                    // Draw a couple of rectangles with a blue pen.
                    using (var pen = new Pen(Color.Blue, 2))
                    {
                        // These coordinates are interpreted after the scaling transform.
                        graphics.DrawRectangle(pen, 10, 10, 50, 30);
                        graphics.DrawRectangle(pen, 70, 50, 80, 40);
                    }

                    // Draw a semi‑transparent filled rectangle.
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        graphics.FillRectangle(brush, 30, 80, 60, 60);
                    }
                }

                // Determine an output path relative to the current directory.
                string outputPath = Path.Combine(Environment.CurrentDirectory, "scaled_rectangles.png");

                // Save the bitmap as a PNG file.
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any error and exit with a non‑zero code.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
