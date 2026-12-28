using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file name (relative to the working directory)
        const string outputFile = "rotated_shapes.png";

        // Create a bitmap to draw on
        using (var bitmap = new Bitmap(400, 400))
        {
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.White);

                // -----------------------------------------------------------------
                // Shape 1: A rectangle rotated 30 degrees around its center
                // -----------------------------------------------------------------
                using (var rectPath = new GraphicsPath())
                {
                    // Define rectangle geometry (size 120x80)
                    Rectangle rect = new Rectangle(50, 150, 120, 80);
                    rectPath.AddRectangle(rect);

                    // Create a rotation matrix (30 degrees) around rectangle center
                    using (var matrix = new Matrix())
                    {
                        // Compute rectangle center
                        float cx = rect.X + rect.Width / 2f;
                        float cy = rect.Y + rect.Height / 2f;

                        // Translate to origin, rotate, translate back
                        matrix.Translate(-cx, -cy, MatrixOrder.Append);
                        matrix.Rotate(30f, MatrixOrder.Append);
                        matrix.Translate(cx, cy, MatrixOrder.Append);

                        // Apply transformation to the path
                        rectPath.Transform(matrix);
                    }

                    // Draw the transformed rectangle
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawPath(pen, rectPath);
                    }
                }

                // -----------------------------------------------------------------
                // Shape 2: A triangle rotated -45 degrees around its centroid
                // -----------------------------------------------------------------
                using (var triPath = new GraphicsPath())
                {
                    // Define triangle points
                    PointF p1 = new PointF(250, 100);
                    PointF p2 = new PointF(350, 250);
                    PointF p3 = new PointF(150, 250);
                    triPath.AddPolygon(new[] { p1, p2, p3 });

                    // Compute centroid of the triangle
                    float cx = (p1.X + p2.X + p3.X) / 3f;
                    float cy = (p1.Y + p2.Y + p3.Y) / 3f;

                    // Create rotation matrix (-45 degrees) around centroid
                    using (var matrix = new Matrix())
                    {
                        matrix.Translate(-cx, -cy, MatrixOrder.Append);
                        matrix.Rotate(-45f, MatrixOrder.Append);
                        matrix.Translate(cx, cy, MatrixOrder.Append);
                        triPath.Transform(matrix);
                    }

                    // Fill the triangle with a semi‑transparent brush
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Orange)))
                    {
                        graphics.FillPath(brush, triPath);
                    }

                    // Outline the triangle
                    using (var pen = new Pen(Color.DarkRed, 2))
                    {
                        graphics.DrawPath(pen, triPath);
                    }
                }

                // -----------------------------------------------------------------
                // Save the resulting image as PNG
                // -----------------------------------------------------------------
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputFile}'.");
            }
        }
    }
}
