using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const string outputFile = "hexagon.png";

        try
        {
            // Create a new bitmap with a white background
            using (var bitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);

                    // Define the six points of a regular hexagon centered in the bitmap
                    float radius = Math.Min(width, height) * 0.35f;
                    float centerX = width / 2f;
                    float centerY = height / 2f;
                    var points = new PointF[6];
                    for (int i = 0; i < 6; i++)
                    {
                        double angle = Math.PI / 3 * i - Math.PI / 2; // start at top
                        points[i] = new PointF(
                            centerX + radius * (float)Math.Cos(angle),
                            centerY + radius * (float)Math.Sin(angle));
                    }

                    // Fill the hexagon with a solid brush (e.g., teal)
                    using (var brush = new SolidBrush(Color.Teal))
                    {
                        g.FillPolygon(brush, points);
                    }

                    // Optional: draw the outline
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        g.DrawPolygon(pen, points);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputFile))
            {
                var fileInfo = new FileInfo(outputFile);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Hexagon image successfully saved to '{outputFile}' ({fileInfo.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"Error: The file '{outputFile}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: The file '{outputFile}' was not created.");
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
