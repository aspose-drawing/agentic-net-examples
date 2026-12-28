using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const string outputPath = "output.png";

        try
        {
            // Create a new bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Create a green pen (you can adjust width if desired)
                    using (var pen = new Pen(Color.Green, 2))
                    {
                        // Build a path that represents a single line from top‑left to bottom‑right
                        using (var path = new GraphicsPath())
                        {
                            path.StartFigure();
                            path.AddLine(0, 0, width, height);
                            path.CloseFigure();

                            // Draw the path onto the bitmap
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG using Aspose.Drawing's ImageFormat
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and report its size
            if (System.IO.File.Exists(outputPath))
            {
                var fileInfo = new System.IO.FileInfo(outputPath);
                Console.WriteLine($"Image successfully saved to '{outputPath}'. Size: {fileInfo.Length} bytes.");
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the output file '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
