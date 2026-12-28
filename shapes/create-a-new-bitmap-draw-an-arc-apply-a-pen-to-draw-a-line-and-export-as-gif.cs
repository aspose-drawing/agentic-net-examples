using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputFile = "arc_line.gif";

        try
        {
            // Create a new bitmap that will serve as the canvas.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white.
                    graphics.Clear(Color.White);

                    // Create a blue pen with a reasonable thickness.
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Draw an arc (portion of an ellipse) inside the rectangle (20,20,160,160)
                        // starting at 45 degrees and sweeping 270 degrees.
                        var arcRect = new RectangleF(20, 20, 160, 160);
                        graphics.DrawArc(pen, arcRect, 45, 270);

                        // Draw a straight line across the bitmap from (20,180) to (180,20).
                        graphics.DrawLine(pen, 20, 180, 180, 20);
                    }
                }

                // Save the bitmap as a GIF file.
                bitmap.Save(outputFile, ImageFormat.Gif);
            }

            // Verify that the file was created.
            if (File.Exists(outputFile))
            {
                Console.WriteLine($"Image successfully saved as '{outputFile}'.");
                var fileInfo = new FileInfo(outputFile);
                Console.WriteLine($"File size: {fileInfo.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the output file '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
