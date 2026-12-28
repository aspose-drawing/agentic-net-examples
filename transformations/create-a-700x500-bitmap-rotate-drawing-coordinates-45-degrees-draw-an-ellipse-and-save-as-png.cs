using System;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 700;
        const int height = 500;
        const string outputFile = "rotated_ellipse.png";

        try
        {
            // Create a bitmap with the desired size and a white background
            using (var bitmap = new Bitmap(width, height))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Move origin to the center of the image
                    graphics.TranslateTransform(width / 2f, height / 2f);

                    // Rotate coordinate system 45 degrees clockwise
                    graphics.RotateTransform(45f);

                    // Define ellipse bounds centered at the origin
                    // Width and height are half of the image dimensions for a clear view
                    float ellipseWidth = width * 0.6f;
                    float ellipseHeight = height * 0.6f;
                    var ellipseRect = new RectangleF(
                        -ellipseWidth / 2f,
                        -ellipseHeight / 2f,
                        ellipseWidth,
                        ellipseHeight);

                    // Draw the ellipse using a blue pen
                    graphics.DrawEllipse(Pens.Blue, ellipseRect);
                }

                // Save the bitmap as PNG using Aspose.Drawing's ImageFormat
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
