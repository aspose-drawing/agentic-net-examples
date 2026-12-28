using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 800;
        const int height = 200;
        const float scaleX = 1.0f;
        const float scaleY = 1.0f;

        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "wave.png");

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Apply a scaling transformation (optional – here we keep 1:1)
                    graphics.ScaleTransform(scaleX, scaleY);

                    // Build a closed wave‑shaped path
                    using (var wavePath = new GraphicsPath())
                    {
                        int waveCount = 4;                     // number of full waves
                        float waveWidth = width / (float)waveCount;
                        float amplitude = height / 4f;         // height of the wave peaks
                        float yBase = height / 2f;             // vertical centre line

                        // Start at the left side, just below the base line
                        wavePath.StartFigure();
                        wavePath.AddLine(0, yBase + amplitude, 0, yBase);

                        // Add the sinusoidal top using Bézier curves
                        for (int i = 0; i < waveCount; i++)
                        {
                            float startX = i * waveWidth;
                            float endX = (i + 1) * waveWidth;

                            // Control points create an up‑down wave pattern
                            float cp1X = startX + waveWidth / 4f;
                            float cp2X = startX + 3f * waveWidth / 4f;
                            float cpY = (i % 2 == 0) ? yBase - amplitude : yBase + amplitude;

                            wavePath.AddBezier(
                                new PointF(startX, yBase),
                                new PointF(cp1X, cpY),
                                new PointF(cp2X, cpY),
                                new PointF(endX, yBase));
                        }

                        // Close the shape by drawing down to the bottom and back to the start
                        wavePath.AddLine(width, yBase, width, yBase + amplitude);
                        wavePath.AddLine(width, yBase + amplitude, 0, yBase + amplitude);
                        wavePath.CloseFigure();

                        // Fill the path with a solid brush
                        using (var brush = new SolidBrush(Color.CornflowerBlue))
                        {
                            graphics.FillPath(brush, wavePath);
                        }
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Wave image saved successfully to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to save the wave image.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
