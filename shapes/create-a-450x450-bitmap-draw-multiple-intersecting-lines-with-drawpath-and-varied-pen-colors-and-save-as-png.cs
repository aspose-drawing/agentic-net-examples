using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "intersecting_lines.png");

        try
        {
            // Create a 450x450 bitmap.
            using (Bitmap bitmap = new Bitmap(450, 450))
            {
                // Obtain a Graphics object for drawing.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings (optional but nice).
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Define several intersecting lines.
                    // We'll create separate paths so each can be drawn with a different pen.
                    var pathsAndPens = new (GraphicsPath path, Pen pen)[]
                    {
                        // Diagonal from top‑left to bottom‑right (red).
                        (CreateLinePath(0, 0, 450, 450), new Pen(Color.Red, 3)),

                        // Diagonal from bottom‑left to top‑right (green).
                        (CreateLinePath(0, 450, 450, 0), new Pen(Color.Green, 3)),

                        // Vertical line through the centre (blue).
                        (CreateLinePath(225, 0, 225, 450), new Pen(Color.Blue, 3)),

                        // Horizontal line through the centre (purple).
                        (CreateLinePath(0, 225, 450, 225), new Pen(Color.Purple, 3)),

                        // A short diagonal cross (orange) for visual interest.
                        (CreateLinePath(100, 100, 350, 350), new Pen(Color.Orange, 2)),
                        (CreateLinePath(100, 350, 350, 100), new Pen(Color.Orange, 2))
                    };

                    // Draw each path with its associated pen.
                    foreach (var (path, pen) in pathsAndPens)
                    {
                        using (path)
                        using (pen)
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any error – do not swallow it.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }

    // Helper method to create a simple line path.
    private static GraphicsPath CreateLinePath(int x1, int y1, int x2, int y2)
    {
        GraphicsPath path = new GraphicsPath();
        path.StartFigure();
        path.AddLine(x1, y1, x2, y2);
        path.CloseFigure();
        return path;
    }
}
