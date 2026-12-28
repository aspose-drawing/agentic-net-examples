using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare working directory
        string workDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(workDir);

        // Paths for the source and result images (relative, no absolute paths)
        string sourcePath = Path.Combine(workDir, "source.png");
        string resultPath = Path.Combine(workDir, "result.png");

        // 1️⃣ Create a simple PNG bitmap that will be used as input
        CreateSampleSourceImage(sourcePath, 200, 200);

        // 2️⃣ Load the PNG, set PageUnit to Pixel, draw a grid of shapes, and save the result
        ProcessImage(sourcePath, resultPath);
    }

    /// <summary>
    /// Generates a basic PNG image with a background colour and a diagonal line.
    /// </summary>
    static void CreateSampleSourceImage(string path, int width, int height)
    {
        using (var bitmap = new Bitmap(width, height))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background
                graphics.Clear(Color.LightBlue);

                // Draw a reference diagonal line
                using (var pen = new Pen(Color.DarkBlue, 2))
                {
                    graphics.DrawLine(pen, 0, 0, width, height);
                }
            }

            // Save as PNG
            bitmap.Save(path, ImageFormat.Png);
        }

        Console.WriteLine($"Source image created at: {path}");
    }

    /// <summary>
    /// Loads a PNG, configures the graphics object, draws shapes on a calculated grid,
    /// and writes the modified image back to disk.
    /// </summary>
    static void ProcessImage(string inputPath, string outputPath)
    {
        // Load the existing bitmap
        using (var bitmap = new Bitmap(inputPath))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Ensure coordinates are interpreted as pixels
                graphics.PageUnit = GraphicsUnit.Pixel;

                // Define a 4×4 grid
                int columns = 4;
                int rows = 4;
                float cellWidth = bitmap.Width / (float)columns;
                float cellHeight = bitmap.Height / (float)rows;

                // Iterate over each cell and draw a coloured ellipse with a black border
                for (int row = 0; row < rows; row++)
                {
                    for (int col = 0; col < columns; col++)
                    {
                        float x = col * cellWidth;
                        float y = row * cellHeight;

                        // Choose a fill colour that varies by column/row
                        Color fillColor = Color.FromArgb(
                            255,
                            (byte)(50 + col * 50),   // Red component
                            (byte)(50 + row * 50),   // Green component
                            150);                    // Blue component (constant)

                        // Fill an ellipse inside the cell with a small padding
                        using (var brush = new SolidBrush(fillColor))
                        {
                            float padding = Math.Min(cellWidth, cellHeight) * 0.1f;
                            graphics.FillEllipse(
                                brush,
                                x + padding,
                                y + padding,
                                cellWidth - 2 * padding,
                                cellHeight - 2 * padding);
                        }

                        // Outline the cell rectangle
                        using (var pen = new Pen(Color.Black, 1))
                        {
                            graphics.DrawRectangle(pen, x, y, cellWidth, cellHeight);
                        }
                    }
                }
            }

            // Save the modified bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Processed image saved at: {outputPath}");
    }
}
