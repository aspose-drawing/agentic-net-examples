using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main(string[] args)
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "ComplexRegion.png");

        try
        {
            // 1. Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(200, 200))
            {
                // 2. Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background
                    graphics.Clear(Color.White);

                    // 3. Build a complex region:
                    //    - Start with a large rectangle
                    //    - Exclude an ellipse (hole)
                    //    - Intersect with a smaller rectangle to trim it
                    using (Region complexRegion = new Region())
                    {
                        // Union with a base rectangle
                        complexRegion.Union(new RectangleF(20, 20, 160, 120));

                        // Exclude an ellipse to create a hole
                        using (GraphicsPath ellipsePath = new GraphicsPath())
                        {
                            ellipsePath.AddEllipse(new RectangleF(60, 40, 80, 80));
                            complexRegion.Exclude(ellipsePath);
                        }

                        // Intersect with another rectangle to cut the shape
                        complexRegion.Intersect(new RectangleF(50, 50, 100, 100));

                        // 4. Fill the complex region with a hatch brush
                        using (Brush hatchBrush = new HatchBrush(
                            HatchStyle.DiagonalCross,
                            Color.DarkBlue,
                            Color.LightCyan))
                        {
                            graphics.FillRegion(hatchBrush, complexRegion);
                        }

                        // 5. Demonstrate clipping:
                        //    - Set the same region as the clipping area
                        //    - Draw a semi‑transparent red ellipse that would normally overflow
                        graphics.SetClip(complexRegion, CombineMode.Replace);
                        using (Brush redBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                        {
                            graphics.FillEllipse(redBrush, new RectangleF(0, 0, 200, 200));
                        }

                        // Reset clipping to default (optional)
                        graphics.ResetClip();
                    }
                }

                // 6. Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Report any error without swallowing it
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
