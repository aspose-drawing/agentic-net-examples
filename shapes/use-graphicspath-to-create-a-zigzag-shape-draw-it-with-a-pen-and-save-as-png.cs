using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 150;
        const int segmentCount = 10;          // number of zig‑zag segments
        const int segmentWidth = width / segmentCount;
        const int amplitude = 40;             // height of each peak/trough

        // Create a bitmap that will hold the drawing
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Build the points for the zigzag path
                var points = new Point[segmentCount + 1];
                for (int i = 0; i <= segmentCount; i++)
                {
                    int x = i * segmentWidth;
                    // Alternate between top and bottom of the central line
                    int y = height / 2 + ((i % 2 == 0) ? -amplitude : amplitude);
                    points[i] = new Point(x, y);
                }

                // Create the GraphicsPath and add the line segments
                using (var path = new GraphicsPath())
                {
                    path.StartFigure();
                    path.AddLines(points);
                    path.CloseFigure();

                    // Create a pen for drawing the path
                    using (var pen = new Pen(Color.Black, 3))
                    {
                        // Make the joins look nicer
                        pen.LineJoin = LineJoin.Round;

                        // Draw the zigzag shape
                        graphics.DrawPath(pen, path);
                    }
                }
            }

            // Save the result as PNG
            const string outputFile = "zigzag.png";
            try
            {
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Zigzag image saved successfully to '{outputFile}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to save image: {ex.Message}");
                return;
            }

            // Verify that the file exists and has a reasonable size
            try
            {
                var fileInfo = new FileInfo(outputFile);
                if (fileInfo.Exists && fileInfo.Length > 0)
                {
                    Console.WriteLine($"Verification passed: file size = {fileInfo.Length} bytes.");
                }
                else
                {
                    Console.Error.WriteLine("Verification failed: file does not exist or is empty.");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Verification error: {ex.Message}");
            }
        }
    }
}
