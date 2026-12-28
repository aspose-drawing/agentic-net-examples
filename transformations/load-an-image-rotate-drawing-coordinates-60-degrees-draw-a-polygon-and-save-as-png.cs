using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace AsposeDrawingExample
{
    class Program
    {
        static void Main()
        {
            // Define relative file names
            string inputFile = Path.Combine(Environment.CurrentDirectory, "input.png");
            string outputFile = Path.Combine(Environment.CurrentDirectory, "output.png");

            // Step 1: Create a simple source image and save it locally
            CreateSampleInputImage(inputFile);

            // Step 2: Load the image, rotate the drawing surface, draw a polygon, and save as PNG
            ProcessImage(inputFile, outputFile);

            Console.WriteLine($"Processing complete. Output saved to: {outputFile}");
        }

        private static void CreateSampleInputImage(string path)
        {
            const int width = 300;
            const int height = 300;

            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                // Fill background with a light gray color
                g.Clear(Color.LightGray);

                // Draw a simple rectangle to have something visible
                using (var pen = new Pen(Color.DarkGray, 3))
                {
                    g.DrawRectangle(pen, 10, 10, width - 20, height - 20);
                }

                // Save as PNG
                bmp.Save(path, ImageFormat.Png);
            }
        }

        private static void ProcessImage(string inputPath, string outputPath)
        {
            // Load the image from disk
            using (Image image = Image.FromFile(inputPath))
            {
                // Create a graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    // High quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Rotate drawing coordinates 60 degrees around the image centre
                    float cx = image.Width / 2f;
                    float cy = image.Height / 2f;
                    graphics.TranslateTransform(cx, cy);
                    graphics.RotateTransform(60);
                    graphics.TranslateTransform(-cx, -cy);

                    // Define a polygon (a five‑point star) centered in the image
                    PointF[] polygonPoints = CreateStarPoints(cx, cy, 80, 40, 5);

                    // Draw the polygon outline
                    using (Pen pen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawPolygon(pen, polygonPoints);
                    }

                    // Optionally fill the polygon with a semi‑transparent brush
                    using (Brush brush = new SolidBrush(Color.FromArgb(80, Color.Cyan)))
                    {
                        graphics.FillPolygon(brush, polygonPoints);
                    }
                }

                // Save the modified image as PNG
                image.Save(outputPath, ImageFormat.Png);
            }
        }

        /// <summary>
        /// Generates points for a regular star shape.
        /// </summary>
        private static PointF[] CreateStarPoints(float centerX, float centerY, float outerRadius, float innerRadius, int numPoints)
        {
            if (numPoints < 2) throw new ArgumentException("Star must have at least 2 points.", nameof(numPoints));

            PointF[] points = new PointF[numPoints * 2];
            double angleStep = Math.PI / numPoints;
            double angle = -Math.PI / 2; // start at the top

            for (int i = 0; i < points.Length; i++)
            {
                float radius = (i % 2 == 0) ? outerRadius : innerRadius;
                points[i] = new PointF(
                    centerX + (float)(radius * Math.Cos(angle)),
                    centerY + (float)(radius * Math.Sin(angle))
                );
                angle += angleStep;
            }

            return points;
        }
    }
}
