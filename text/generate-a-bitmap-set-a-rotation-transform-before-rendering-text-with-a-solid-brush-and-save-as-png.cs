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
        try
        {
            const int width = 400;
            const int height = 200;
            const string outputFile = "rotated_text.png";

            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Set up rotation transform around the center of the image
                    float angleDegrees = -45f;
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(angleDegrees);
                    graphics.TranslateTransform(-width / 2f, -height / 2f);

                    // Prepare font and brush
                    using (var font = new Font("Arial", 48f, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        // Draw the text after the rotation has been applied
                        graphics.DrawString("Rotated Text", font, brush, new PointF(10f, 70f));
                    }

                    // Optional: reset transform if further drawing is needed
                    graphics.ResetTransform();
                }

                // Save the bitmap as PNG
                using (var fileStream = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                {
                    bitmap.Save(fileStream, ImageFormat.Png);
                }

                Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
