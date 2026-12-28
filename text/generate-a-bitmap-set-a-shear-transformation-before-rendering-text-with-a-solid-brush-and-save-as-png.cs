using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sheared_text.png");

        try
        {
            // Create bitmap and obtain graphics context
            using (var bitmap = new Bitmap(400, 200))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background
                graphics.Clear(Color.White);

                // Apply horizontal shear
                using (var shearMatrix = new Matrix())
                {
                    shearMatrix.Shear(0.5f, 0f);
                    graphics.MultiplyTransform(shearMatrix);
                }

                // Draw sheared text
                using (var font = new Font("Arial", 36, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(255, 30, 144, 255))) // DodgerBlue
                {
                    graphics.DrawString("Sheared Text", font, brush, new PointF(20f, 80f));
                }

                // Save as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
