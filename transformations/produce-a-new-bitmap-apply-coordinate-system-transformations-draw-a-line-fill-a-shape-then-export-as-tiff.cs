using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current working directory)
        string outputPath = "transformed_output.tiff";

        try
        {
            // Create a new bitmap (400x400) with a white background
            using (Bitmap bitmap = new Bitmap(400, 400))
            {
                // Fill the bitmap with a solid white color
                using (Graphics initGraphics = Graphics.FromImage(bitmap))
                {
                    initGraphics.Clear(Color.White);
                }

                // Obtain a Graphics object for drawing
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // -------------------------------------------------
                    // 1. Apply coordinate system transformations
                    // -------------------------------------------------
                    // Move origin to the centre of the bitmap
                    g.TranslateTransform(bitmap.Width / 2f, bitmap.Height / 2f);
                    // Rotate 45 degrees clockwise
                    g.RotateTransform(45f);
                    // Scale X by 1.5 and Y by 0.75
                    g.ScaleTransform(1.5f, 0.75f);

                    // -------------------------------------------------
                    // 2. Draw a diagonal line using a thick red pen
                    // -------------------------------------------------
                    using (Pen redPen = new Pen(Color.Red, 5))
                    {
                        // The line goes from (-100,-100) to (100,100) in the transformed space
                        g.DrawLine(redPen, -100, -100, 100, 100);
                    }

                    // -------------------------------------------------
                    // 3. Fill a triangle shape with a semi‑transparent blue brush
                    // -------------------------------------------------
                    // Define triangle vertices around the origin
                    PointF[] trianglePoints = new PointF[]
                    {
                        new PointF(-80, -40),
                        new PointF(80, -40),
                        new PointF(0, 80)
                    };

                    using (GraphicsPath trianglePath = new GraphicsPath())
                    {
                        trianglePath.AddPolygon(trianglePoints);

                        using (SolidBrush blueBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 255)))
                        {
                            g.FillPath(blueBrush, trianglePath);
                        }
                    }

                    // -------------------------------------------------
                    // 4. Reset transformation to default (optional, for further drawing)
                    // -------------------------------------------------
                    g.ResetTransform();

                    // -------------------------------------------------
                    // 5. Draw a border around the bitmap to visualize the canvas
                    // -------------------------------------------------
                    using (Pen blackPen = new Pen(Color.Black, 2))
                    {
                        g.DrawRectangle(blackPen, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
                    }
                }

                // -------------------------------------------------
                // 6. Save the bitmap as a TIFF file
                // -------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Tiff);
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
