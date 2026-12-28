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
        const string outputFile = "crescent.png";

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Define the large and small ellipses that form the crescent
                    var bigEllipse = new GraphicsPath();
                    bigEllipse.AddEllipse(50, 50, 300, 300);

                    var smallEllipse = new GraphicsPath();
                    smallEllipse.AddEllipse(150, 50, 300, 300);

                    // Create a region representing the crescent (big minus small)
                    using (var crescentRegion = new Region(bigEllipse))
                    {
                        crescentRegion.Exclude(new Region(smallEllipse));

                        // Create a horizontal linear gradient brush for the crescent
                        using (var gradientBrush = new LinearGradientBrush(
                                   new RectangleF(50, 50, 300, 300),
                                   Color.Gold,
                                   Color.OrangeRed,
                                   LinearGradientMode.Horizontal))
                        {
                            // Fill the crescent shape
                            graphics.FillRegion(gradientBrush, crescentRegion);
                        }
                    }

                    // Optionally draw the outlines of the two circles for reference
                    using (var outlinePen = new Pen(Color.Gray, 1))
                    {
                        graphics.DrawEllipse(outlinePen, 50, 50, 300, 300);
                        graphics.DrawEllipse(outlinePen, 150, 50, 300, 300);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Crescent image saved successfully to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred while creating the crescent image: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
