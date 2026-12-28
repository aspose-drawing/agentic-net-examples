using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        const string inputFile = "input.png";
        const string outputFile = "output.png";

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it locally.
            // -----------------------------------------------------------------
            const int width = 400;
            const int height = 300;

            using (var sourceBitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                }

                sourceBitmap.Save(inputFile, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap, draw shapes, and save the result.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputFile))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Anti-alias for smoother edges
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // -----------------------------------------------------------------
                    // Fill and outline an elliptical pie sector.
                    // -----------------------------------------------------------------
                    var pieRect = new Rectangle(50, 50, 200, 150);
                    using (var pieBrush = new SolidBrush(Color.FromArgb(128, Color.LightBlue)))
                    using (var piePen = new Pen(Color.Blue, 2))
                    {
                        graphics.FillPie(pieBrush, pieRect, 0f, 120f);
                        graphics.DrawPie(piePen, pieRect, 0f, 120f);
                    }

                    // -----------------------------------------------------------------
                    // Fill and outline a separate ellipse.
                    // -----------------------------------------------------------------
                    var ellipseRect = new RectangleF(150f, 120f, 180f, 120f);
                    using (var ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.LightGreen)))
                    using (var ellipsePen = new Pen(Color.Green, 2))
                    {
                        graphics.FillEllipse(ellipseBrush, ellipseRect);
                        graphics.DrawEllipse(ellipsePen, ellipseRect);
                    }
                }

                // Save the modified image.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image processing completed successfully. Output saved to '{outputFile}'.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
