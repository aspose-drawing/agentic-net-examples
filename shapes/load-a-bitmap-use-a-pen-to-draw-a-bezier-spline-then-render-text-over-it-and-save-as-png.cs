using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Prepare output folder
        string outputFolder = Path.Combine(Environment.CurrentDirectory, "output");
        Directory.CreateDirectory(outputFolder);

        // Paths for the temporary source bitmap and the final PNG
        string sourcePath = Path.Combine(outputFolder, "source.bmp");
        string resultPath = Path.Combine(outputFolder, "result.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source bitmap (white background)
        // -----------------------------------------------------------------
        using (var sourceBitmap = new Bitmap(400, 200))
        {
            using (Graphics g = Graphics.FromImage(sourceBitmap))
            {
                g.Clear(Color.White);
            }

            // Save the bitmap so we can demonstrate loading it later
            sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the bitmap, draw a Bezier spline, render text, save PNG
        // -----------------------------------------------------------------
        try
        {
            using (Bitmap bitmap = (Bitmap)Image.FromFile(sourcePath))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Draw a blue Bezier spline
                    Pen bluePen = Pens.Blue; // shared pen, no need to dispose
                    PointF p1 = new PointF(50, 150);
                    PointF p2 = new PointF(150, 50);
                    PointF p3 = new PointF(250, 250);
                    PointF p4 = new PointF(350, 100);
                    graphics.DrawBezier(bluePen, p1, p2, p3, p4);

                    // Render text over the curve
                    using (Brush textBrush = Brushes.Black)
                    using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        string text = "Bezier Demo";
                        PointF textLocation = new PointF(120, 80);
                        graphics.DrawString(text, font, textBrush, textLocation);
                    }
                }

                // Save the modified image as PNG
                bitmap.Save(resultPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {resultPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred while processing the image: {ex.Message}");
        }
    }
}
