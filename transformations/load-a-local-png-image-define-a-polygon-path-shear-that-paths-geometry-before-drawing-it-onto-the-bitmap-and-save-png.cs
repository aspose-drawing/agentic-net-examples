using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define working folder and file names
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingSample");
        string inputPath = Path.Combine(workFolder, "input.png");
        string outputPath = Path.Combine(workFolder, "output.png");

        try
        {
            // Ensure the working folder exists
            Directory.CreateDirectory(workFolder);

            // ------------------------------------------------------------
            // Step 1: Create a simple source PNG image programmatically
            // ------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with light gray
                    g.Clear(Color.LightGray);

                    // Draw a filled blue circle in the center
                    using (SolidBrush brush = new SolidBrush(Color.Blue))
                    {
                        g.FillEllipse(brush, 50, 50, 100, 100);
                    }
                }

                // Save the source image
                sourceBitmap.Save(inputPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 2: Load the PNG image we just created
            // ------------------------------------------------------------
            using (Bitmap bitmap = (Bitmap)Image.FromFile(inputPath))
            {
                // ------------------------------------------------------------
                // Step 3: Prepare a polygon path (a simple triangle)
                // ------------------------------------------------------------
                Point[] trianglePoints = new Point[]
                {
                    new Point(60, 150),
                    new Point(140, 150),
                    new Point(100, 70)
                };

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(trianglePoints);

                    // ------------------------------------------------------------
                    // Step 4: Apply a shear transformation to the path geometry
                    // ------------------------------------------------------------
                    using (Matrix shearMatrix = new Matrix())
                    {
                        // Shear X by 0.5 (45 degrees approx), Y unchanged
                        shearMatrix.Shear(0.5f, 0f);
                        path.Transform(shearMatrix);
                    }

                    // ------------------------------------------------------------
                    // Step 5: Draw the transformed polygon onto the bitmap
                    // ------------------------------------------------------------
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    using (Pen pen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }

                // ------------------------------------------------------------
                // Step 6: Save the modified bitmap as a new PNG file
                // ------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine("Processing completed successfully.");
            Console.WriteLine($"Input image:  {inputPath}");
            Console.WriteLine($"Output image: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred during processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
