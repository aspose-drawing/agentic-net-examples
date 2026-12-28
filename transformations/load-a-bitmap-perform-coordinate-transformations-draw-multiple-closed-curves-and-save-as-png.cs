using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // All file operations are performed relative to the current directory.
        string inputFile = Path.Combine(Environment.CurrentDirectory, "sample_input.bmp");
        string outputFile = Path.Combine(Environment.CurrentDirectory, "sample_output.png");

        try
        {
            // -----------------------------------------------------------------
            // 1. Create a simple bitmap that will serve as the source image.
            // -----------------------------------------------------------------
            CreateSampleInputBitmap(inputFile);

            // -----------------------------------------------------------------
            // 2. Load the bitmap from disk.
            // -----------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(inputFile))
            {
                // -----------------------------------------------------------------
                // 3. Prepare a destination bitmap (same size as source for simplicity).
                // -----------------------------------------------------------------
                using (Bitmap destBitmap = new Bitmap(sourceBitmap.Width, sourceBitmap.Height))
                {
                    using (Graphics g = Graphics.FromImage(destBitmap))
                    {
                        // Clear background.
                        g.Clear(Color.White);

                        // -----------------------------------------------------------------
                        // 4. Apply a composite transformation: translate, rotate, then scale.
                        // -----------------------------------------------------------------
                        using (Matrix transform = new Matrix())
                        {
                            transform.Translate(30f, 20f);   // Move right 30, down 20
                            transform.Rotate(45f);           // Rotate 45 degrees
                            transform.Scale(1.2f, 1.2f);     // Enlarge by 20%
                            g.Transform = transform;
                        }

                        // -----------------------------------------------------------------
                        // 5. Draw the loaded bitmap onto the transformed graphics surface.
                        // -----------------------------------------------------------------
                        g.DrawImage(sourceBitmap, new Point(0, 0));

                        // -----------------------------------------------------------------
                        // 6. Define points for several closed curves.
                        // -----------------------------------------------------------------
                        PointF[] triangle = new PointF[]
                        {
                            new PointF(50, 150),
                            new PointF(150, 150),
                            new PointF(100, 50)
                        };

                        PointF[] pentagon = new PointF[]
                        {
                            new PointF(60, 60),
                            new PointF(140, 60),
                            new PointF(170, 120),
                            new PointF(100, 170),
                            new PointF(30, 120)
                        };

                        PointF[] star = new PointF[]
                        {
                            new PointF(100, 20),
                            new PointF(120, 80),
                            new PointF(180, 80),
                            new PointF(130, 120),
                            new PointF(150, 180),
                            new PointF(100, 140),
                            new PointF(50, 180),
                            new PointF(70, 120),
                            new PointF(20, 80),
                            new PointF(80, 80)
                        };

                        // -----------------------------------------------------------------
                        // 7. Draw the closed curves with different pens.
                        // -----------------------------------------------------------------
                        using (Pen redPen = new Pen(Color.Red, 2))
                        using (Pen greenPen = new Pen(Color.Green, 2))
                        using (Pen bluePen = new Pen(Color.Blue, 2))
                        {
                            g.DrawClosedCurve(redPen, triangle);
                            g.DrawClosedCurve(greenPen, pentagon);
                            g.DrawClosedCurve(bluePen, star);
                        }
                    }

                    // -----------------------------------------------------------------
                    // 8. Save the result as PNG.
                    // -----------------------------------------------------------------
                    destBitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Processing completed successfully. Output saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine("An error occurred during processing:");
            Console.Error.WriteLine(ex);
            // Rethrow to signal failure to the runtime (optional).
            throw;
        }
    }

    /// <summary>
    /// Creates a simple BMP file used as input for the demo.
    /// </summary>
    /// <param name="path">File path where the bitmap will be saved.</param>
    private static void CreateSampleInputBitmap(string path)
    {
        // Ensure the directory exists.
        string dir = Path.GetDirectoryName(path);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        using (Bitmap bmp = new Bitmap(200, 200))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Fill background.
                g.Clear(Color.LightGray);

                // Draw a simple ellipse.
                using (SolidBrush brush = new SolidBrush(Color.LightBlue))
                {
                    g.FillEllipse(brush, 20, 20, 160, 160);
                }
            }

            // Save as BMP.
            bmp.Save(path, ImageFormat.Bmp);
        }
    }
}
