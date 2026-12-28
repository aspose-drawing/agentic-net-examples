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
        const string outputPath = "gradient_path.png";

        // Create a bitmap to draw on
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background
                graphics.Clear(Color.White);

                // Build a complex star-shaped path
                PointF[] starPoints = CreateStarPoints(
                    numPoints: 8,
                    center: new PointF(width / 2f, height / 2f),
                    outerRadius: 150f,
                    innerRadius: 60f);

                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(starPoints);

                    // Create a PathGradientBrush based on the star points
                    using (var brush = new PathGradientBrush(starPoints))
                    {
                        brush.CenterColor = Color.Yellow;
                        brush.SurroundColors = new Color[]
                        {
                            Color.Red, Color.Orange, Color.Gold, Color.Green,
                            Color.Cyan, Color.Blue, Color.Indigo, Color.Violet
                        };

                        // Fill the star with the gradient
                        graphics.FillPath(brush, path);
                    }

                    // Optionally draw the outline of the star
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }
            }

            // Save the resulting image as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Image successfully saved to '{outputPath}'.");
        }
    }

    // Generates points for a star shape (alternating outer/inner radii)
    static PointF[] CreateStarPoints(int numPoints, PointF center, float outerRadius, float innerRadius)
    {
        if (numPoints < 2)
            throw new ArgumentException("numPoints must be at least 2.", nameof(numPoints));

        int totalPoints = numPoints * 2;
        var points = new PointF[totalPoints];
        double angleStep = Math.PI / numPoints; // half step because we have twice as many points

        for (int i = 0; i < totalPoints; i++)
        {
            double radius = (i % 2 == 0) ? outerRadius : innerRadius;
            double angle = i * angleStep - Math.PI / 2; // start at the top

            float x = center.X + (float)(radius * Math.Cos(angle));
            float y = center.Y + (float)(radius * Math.Sin(angle));
            points[i] = new PointF(x, y);
        }

        return points;
    }
}
