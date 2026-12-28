using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output folder and ensure it exists
        string outputFolder = Path.Combine(Environment.CurrentDirectory, "output");
        Directory.CreateDirectory(outputFolder);

        // Bitmap size
        const int width = 400;
        const int height = 300;

        // Create a new bitmap with 32‑bpp ARGB pixel format
        using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
        {
            // Obtain a Graphics object for drawing
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                // Optional: clear background
                g.Clear(Color.White);

                // ----- Coordinate system transformations -----
                // Move origin to the centre of the bitmap
                g.TranslateTransform(width / 2f, height / 2f);
                // Rotate 45 degrees around the new origin
                g.RotateTransform(45f);
                // Scale X by 1.5, Y by 1 (non‑uniform scaling)
                g.ScaleTransform(1.5f, 1f);

                // ----- Shape filling with brushes -----
                // Define a rectangle centred at the origin
                RectangleF rect = new RectangleF(-100f, -50f, 200f, 100f);

                // Linear gradient brush from blue (left/top) to red (right/bottom)
                using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                    rect,
                    Color.Blue,
                    Color.Red,
                    LinearGradientMode.ForwardDiagonal))
                {
                    // Fill the rectangle with the gradient
                    g.FillRectangle(gradientBrush, rect);
                }

                // Draw an ellipse over the rectangle using a semi‑transparent solid brush
                using (SolidBrush ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.Green)))
                {
                    g.FillEllipse(ellipseBrush, rect);
                }

                // Optional: draw a border around the rectangle
                using (Pen borderPen = new Pen(Color.Black, 2f))
                {
                    g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);
                }
            }

            // Save the resulting image as GIF
            string gifPath = Path.Combine(outputFolder, "transformed_shape.gif");
            bitmap.Save(gifPath, ImageFormat.Gif);
            Console.WriteLine($"Image saved to: {gifPath}");

            // Verify the saved image by loading it back and reporting its size
            using (Image savedImage = Image.FromFile(gifPath))
            {
                Console.WriteLine($"Saved image dimensions: {savedImage.Width}x{savedImage.Height}");
                Console.WriteLine($"Saved image pixel format: {savedImage.PixelFormat}");
            }
        }
    }
}
