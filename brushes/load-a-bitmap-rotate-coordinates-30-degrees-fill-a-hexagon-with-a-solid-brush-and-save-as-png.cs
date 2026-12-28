using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputFile = "input.png";
        const string outputFile = "output.png";
        const int width = 400;
        const int height = 400;
        const float hexRadius = 150f;
        const float rotationDegrees = 30f;

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it (acts as our input)
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                }
                sourceBitmap.Save(inputFile, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap we just created
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputFile))
            {
                // -----------------------------------------------------------------
                // Step 3: Prepare graphics object
                // -----------------------------------------------------------------
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // -----------------------------------------------------------------
                    // Step 4: Compute hexagon points (centered) and rotate them 30°
                    // -----------------------------------------------------------------
                    var center = new PointF(width / 2f, height / 2f);
                    var points = new List<PointF>(6);
                    double angleStep = Math.PI / 3; // 60 degrees in radians
                    double rotationRad = rotationDegrees * Math.PI / 180.0;
                    double cosRot = Math.Cos(rotationRad);
                    double sinRot = Math.Sin(rotationRad);

                    for (int i = 0; i < 6; i++)
                    {
                        double angle = i * angleStep;
                        float x = center.X + hexRadius * (float)Math.Cos(angle);
                        float y = center.Y + hexRadius * (float)Math.Sin(angle);

                        // Translate to origin (center), rotate, translate back
                        float dx = x - center.X;
                        float dy = y - center.Y;
                        float rx = (float)(dx * cosRot - dy * sinRot) + center.X;
                        float ry = (float)(dx * sinRot + dy * cosRot) + center.Y;

                        points.Add(new PointF(rx, ry));
                    }

                    // -----------------------------------------------------------------
                    // Step 5: Fill the hexagon with a solid brush
                    // -----------------------------------------------------------------
                    using (var brush = new SolidBrush(Color.CornflowerBlue))
                    {
                        graphics.FillPolygon(brush, points.ToArray());
                    }
                }

                // -----------------------------------------------------------------
                // Step 6: Save the result as PNG
                // -----------------------------------------------------------------
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Hexagon drawn and saved to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
