using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rotated_rectangle.png");

        try
        {
            // Create a bitmap and draw on it
            using (Bitmap bitmap = new Bitmap(width, height))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear background
                graphics.Clear(Color.White);

                // Apply global rotation around the image center
                graphics.TranslateTransform(width / 2f, height / 2f);
                graphics.RotateTransform(45f);
                graphics.TranslateTransform(-width / 2f, -height / 2f);

                // Define rectangle and draw it
                Rectangle rect = new Rectangle(50, 50, 100, 100);
                using (Pen pen = new Pen(Color.Blue, 3))
                {
                    graphics.DrawRectangle(pen, rect);
                }

                // Save as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
