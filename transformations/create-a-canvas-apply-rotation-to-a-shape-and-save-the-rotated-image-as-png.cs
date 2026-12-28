using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int canvasWidth = 200;
        const int canvasHeight = 200;
        const string outputFile = "rotated_shape.png";

        // Create a bitmap that will serve as the drawing canvas
        using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
        {
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white
                graphics.Clear(Color.White);

                // Move the origin to the center of the canvas so rotation occurs around the center
                graphics.TranslateTransform(canvasWidth / 2f, canvasHeight / 2f);
                // Apply a 45‑degree rotation
                graphics.RotateTransform(45f);
                // Move the origin back to the top‑left corner
                graphics.TranslateTransform(-canvasWidth / 2f, -canvasHeight / 2f);

                // Define a square shape
                int shapeSize = 100;
                int shapeX = (canvasWidth - shapeSize) / 2;
                int shapeY = (canvasHeight - shapeSize) / 2;

                // Fill the square with a solid red brush
                using (var fillBrush = new SolidBrush(Color.Red))
                {
                    graphics.FillRectangle(fillBrush, shapeX, shapeY, shapeSize, shapeSize);
                }

                // Draw a black border around the square
                using (var borderPen = new Pen(Color.Black, 2))
                {
                    graphics.DrawRectangle(borderPen, shapeX, shapeY, shapeSize, shapeSize);
                }
            }

            // Save the resulting image as PNG
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        // Verify that the file was created successfully
        if (System.IO.File.Exists(outputFile))
        {
            var info = new System.IO.FileInfo(outputFile);
            Console.WriteLine($"Image saved successfully: {outputFile} ({info.Length} bytes)");
        }
        else
        {
            Console.Error.WriteLine($"Failed to save the image to {outputFile}");
        }
    }
}
