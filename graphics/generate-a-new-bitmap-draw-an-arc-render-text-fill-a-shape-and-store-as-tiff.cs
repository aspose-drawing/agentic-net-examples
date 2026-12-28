using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputPath = "output.tiff";

        // Create a new bitmap canvas
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white
                graphics.Clear(Color.White);

                // Draw a blue arc (half ellipse)
                var arcRect = new RectangleF(50, 50, 300, 200);
                graphics.DrawArc(Pens.Blue, arcRect, 0f, 180f);

                // Fill an ellipse with blue brush
                graphics.FillEllipse(Brushes.Blue, 100, 100, 200, 100);

                // Render text using a blue brush and a bold Arial font
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                {
                    graphics.DrawString("Aspose.Drawing Demo", font, Brushes.Blue, new PointF(60, 220));
                }
            }

            // Save the bitmap as a TIFF file
            bitmap.Save(outputPath, ImageFormat.Tiff);
        }

        // Verify that the TIFF file was created and can be loaded
        using (var loadedImage = (Bitmap)Image.FromFile(outputPath))
        {
            Console.WriteLine($"TIFF saved successfully: {loadedImage.Width}x{loadedImage.Height} pixels, PixelFormat={loadedImage.PixelFormat}");
        }
    }
}
