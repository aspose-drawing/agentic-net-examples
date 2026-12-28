using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "rotated_triangle.png");

        try
        {
            // Create a blank bitmap
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // Improve rendering quality
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    // Rotate around the centre of the image
                    g.TranslateTransform(width / 2f, height / 2f);
                    g.RotateTransform(45f);
                    g.TranslateTransform(-width / 2f, -height / 2f);

                    // Define a triangle positioned near the centre
                    PointF[] trianglePoints = new PointF[]
                    {
                        new PointF(width * 0.5f, height * 0.2f), // top vertex
                        new PointF(width * 0.2f, height * 0.8f), // bottom‑left
                        new PointF(width * 0.8f, height * 0.8f)  // bottom‑right
                    };

                    // Fill the triangle with a solid blue brush
                    using (SolidBrush brush = new SolidBrush(Color.Blue))
                    {
                        g.FillPolygon(brush, trianglePoints);
                    }

                    // Draw the triangle outline with a blue pen
                    using (Pen pen = new Pen(Color.Blue, 2))
                    {
                        g.DrawPolygon(pen, trianglePoints);
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputFile) && new FileInfo(outputFile).Length > 0)
            {
                Console.WriteLine($"Image successfully saved to: {outputFile}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
