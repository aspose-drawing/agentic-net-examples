using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sheared_rectangle.png");

        try
        {
            // Create a bitmap to draw on (200x200 pixels, 32‑bit ARGB)
            using (Bitmap bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define a rectangle that will be sheared
                    Rectangle rect = new Rectangle(50, 60, 100, 80);

                    // Create and apply a shear matrix (horizontal shear of 0.5)
                    using (Matrix shearMatrix = new Matrix())
                    {
                        shearMatrix.Shear(0.5f, 0f);
                        graphics.Transform = shearMatrix;
                    }

                    // Draw the sheared rectangle with a thick blue pen
                    using (Pen pen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawRectangle(pen, rect);
                    }

                    // Reset any transformation (optional before saving)
                    graphics.ResetTransform();
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Sheared rectangle image saved successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the sheared rectangle image:");
            Console.Error.WriteLine(ex);
        }
    }
}
