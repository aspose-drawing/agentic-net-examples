using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputFile = Path.Combine(Environment.CurrentDirectory, "vertical_lines.png");

        try
        {
            // Create a 300x600 bitmap with a white background
            using (var bitmap = new Bitmap(300, 600))
            {
                // Fill the background
                using (var bgGraphics = Graphics.FromImage(bitmap))
                {
                    bgGraphics.Clear(Color.White);
                }

                // Prepare a set of pens with different widths and colors
                var penDefinitions = new (Color color, float width)[]
                {
                    (Color.Red,    1f),
                    (Color.Green,  3f),
                    (Color.Blue,   5f),
                    (Color.Orange, 7f),
                    (Color.Purple, 9f)
                };

                // Draw vertical lines using DrawPath
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable high quality rendering (optional)
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    int lineCount = penDefinitions.Length;
                    // Distribute lines evenly across the width
                    for (int i = 0; i < lineCount; i++)
                    {
                        float x = (float)(bitmap.Width - 1) * i / (lineCount - 1);
                        var (color, width) = penDefinitions[i];

                        using (var pen = new Pen(color, width))
                        using (var path = new GraphicsPath())
                        {
                            // Add a vertical line from top to bottom
                            path.StartFigure();
                            path.AddLine(x, 0, x, bitmap.Height);
                            path.CloseFigure();

                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputFile) && new FileInfo(outputFile).Length > 0)
            {
                Console.WriteLine($"Image successfully created: {outputFile}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the PNG file or the file is empty.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
