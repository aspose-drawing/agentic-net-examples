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
            // Prepare a simple input bitmap and save it to a relative file.
            string inputPath = Path.Combine(Environment.CurrentDirectory, "input.png");
            CreateSampleInputImage(inputPath);

            // Load the bitmap from the file.
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                // Create a graphics object for drawing.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Translate all subsequent drawing operations by (50,50) pixels.
                    graphics.TranslateTransform(50f, 50f);

                    // Define the rectangle that will be drawn (after translation it starts at (50,50) in the original image).
                    float rectX = 0f;
                    float rectY = 0f;
                    float rectWidth = 120f;
                    float rectHeight = 80f;
                    float cornerRadius = 20f;

                    // Build a rounded rectangle path.
                    using (GraphicsPath path = CreateRoundedRectanglePath(rectX, rectY, rectWidth, rectHeight, cornerRadius))
                    {
                        // Create a horizontal linear gradient brush from blue to green.
                        using (LinearGradientBrush brush = new LinearGradientBrush(
                            new RectangleF(rectX, rectY, rectWidth, rectHeight),
                            Color.Blue,
                            Color.Green,
                            LinearGradientMode.Horizontal))
                        {
                            // Fill the rounded rectangle.
                            graphics.FillPath(brush, path);
                        }
                    }
                }

                // Save the modified bitmap as PNG.
                string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    // Creates a simple 200x200 solid‑color bitmap and writes it to the specified path.
    private static void CreateSampleInputImage(string path)
    {
        const int width = 200;
        const int height = 200;

        using (Bitmap bmp = new Bitmap(width, height))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
            }

            bmp.Save(path, ImageFormat.Png);
        }
    }

    // Generates a GraphicsPath representing a rectangle with rounded corners.
    private static GraphicsPath CreateRoundedRectanglePath(float x, float y, float width, float height, float radius)
    {
        GraphicsPath path = new GraphicsPath();

        // Ensure the radius does not exceed half the width/height.
        float r = Math.Min(radius, Math.Min(width / 2f, height / 2f));

        // Top‑left arc
        path.AddArc(x, y, r * 2, r * 2, 180, 90);
        // Top edge
        path.AddLine(x + r, y, x + width - r, y);
        // Top‑right arc
        path.AddArc(x + width - r * 2, y, r * 2, r * 2, 270, 90);
        // Right edge
        path.AddLine(x + width, y + r, x + width, y + height - r);
        // Bottom‑right arc
        path.AddArc(x + width - r * 2, y + height - r * 2, r * 2, r * 2, 0, 90);
        // Bottom edge
        path.AddLine(x + width - r, y + height, x + r, y + height);
        // Bottom‑left arc
        path.AddArc(x, y + height - r * 2, r * 2, r * 2, 90, 90);
        // Left edge
        path.AddLine(x, y + height - r, x, y + r);
        // Close the figure
        path.CloseFigure();

        return path;
    }
}
