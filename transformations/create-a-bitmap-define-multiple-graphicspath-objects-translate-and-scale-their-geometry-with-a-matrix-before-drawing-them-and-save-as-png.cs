using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AsposeDrawingDemo
{
    class Program
    {
        static void Main()
        {
            // Define output file path relative to the current directory
            string outputPath = Path.Combine(Environment.CurrentDirectory, "transformed_paths.png");

            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(400, 400))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // ---------- First GraphicsPath ----------
                    using (GraphicsPath path1 = new GraphicsPath())
                    {
                        // Add an ellipse shape
                        path1.AddEllipse(50, 50, 100, 100);

                        // Create a matrix that translates and then scales the geometry
                        using (Matrix matrix1 = new Matrix())
                        {
                            matrix1.Translate(30f, 20f);   // move right 30, down 20
                            matrix1.Scale(1.5f, 1.5f);     // enlarge 150%
                            path1.Transform(matrix1);
                        }

                        // Draw the transformed path with a thick pen
                        using (Pen pen1 = new Pen(Color.DarkBlue, 3))
                        {
                            graphics.DrawPath(pen1, path1);
                        }
                    }

                    // ---------- Second GraphicsPath ----------
                    using (GraphicsPath path2 = new GraphicsPath())
                    {
                        // Add a rectangle shape
                        path2.AddRectangle(new Rectangle(200, 150, 120, 80));

                        // Create a matrix that rotates around the rectangle's center and then scales
                        using (Matrix matrix2 = new Matrix())
                        {
                            // Compute rectangle center
                            float cx = 200 + 120 / 2f;
                            float cy = 150 + 80 / 2f;

                            matrix2.Translate(-cx, -cy);   // move origin to center
                            matrix2.Rotate(45f);           // rotate 45 degrees
                            matrix2.Scale(0.8f, 0.8f);     // shrink to 80%
                            matrix2.Translate(cx, cy);     // move back
                            path2.Transform(matrix2);
                        }

                        // Fill the transformed rectangle with a semi‑transparent brush
                        using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(128, Color.OrangeRed)))
                        {
                            graphics.FillPath(brush2, path2);
                        }

                        // Outline the rectangle with a contrasting pen
                        using (Pen pen2 = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(pen2, path2);
                        }
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
    }
}
