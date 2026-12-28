using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define file names (relative to the executable's working directory)
        const string backgroundPath = "background.png";
        const string outputPath = "leaf_filled.png";

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple background image and save it to disk.
            // ------------------------------------------------------------
            const int width = 400;
            const int height = 400;

            using (var backgroundBmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(backgroundBmp))
            {
                // Fill with a light gradient for visual contrast
                using (var brush = new LinearGradientBrush(
                    new Point(0, 0),
                    new Point(width, height),
                    Color.LightYellow,
                    Color.LightBlue))
                {
                    g.FillRectangle(brush, 0, 0, width, height);
                }

                // Save the background so we can demonstrate loading it later
                backgroundBmp.Save(backgroundPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // 2. Load the background image.
            // ------------------------------------------------------------
            using (var background = new Bitmap(backgroundPath))
            using (var graphics = Graphics.FromImage(background))
            {
                // ------------------------------------------------------------
                // 3. Define a leaf shape using a GraphicsPath.
                // ------------------------------------------------------------
                using (var leafPath = new GraphicsPath())
                {
                    // Approximate a simple leaf with Bezier curves.
                    // Starting point (center bottom of the leaf)
                    leafPath.StartFigure();

                    // Left side curve
                    leafPath.AddBezier(
                        new PointF(width / 2f, height * 0.75f),          // start point
                        new PointF(width * 0.15f, height * 0.55f),      // control point 1
                        new PointF(width * 0.15f, height * 0.25f),      // control point 2
                        new PointF(width / 2f, height * 0.15f));        // end point (top tip)

                    // Right side curve (mirror of left)
                    leafPath.AddBezier(
                        new PointF(width / 2f, height * 0.15f),          // start point (top tip)
                        new PointF(width * 0.85f, height * 0.25f),      // control point 1
                        new PointF(width * 0.85f, height * 0.55f),      // control point 2
                        new PointF(width / 2f, height * 0.75f));        // end point (back to start)

                    leafPath.CloseFigure();

                    // ------------------------------------------------------------
                    // 4. Clip the drawing area to the leaf shape.
                    // ------------------------------------------------------------
                    graphics.SetClip(leafPath, CombineMode.Replace);

                    // ------------------------------------------------------------
                    // 5. Fill the clipped area with a solid brush (green).
                    // ------------------------------------------------------------
                    using (var solidBrush = new SolidBrush(Color.ForestGreen))
                    {
                        // Because the clip is active, filling the whole bitmap
                        // will affect only the leaf shape.
                        graphics.FillRectangle(solidBrush, 0, 0, width, height);
                    }

                    // Optional: draw the leaf outline for visual reference
                    using (var pen = new Pen(Color.DarkGreen, 2))
                    {
                        graphics.DrawPath(pen, leafPath);
                    }
                }

                // ------------------------------------------------------------
                // 6. Save the final image.
                // ------------------------------------------------------------
                background.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Successfully created '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
