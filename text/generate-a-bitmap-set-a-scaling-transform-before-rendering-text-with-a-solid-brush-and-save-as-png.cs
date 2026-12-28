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
        const int height = 200;
        const float scaleX = 1.5f;
        const float scaleY = 1.5f;
        const string text = "Scaled Text";
        const string outputPath = "scaled_text.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear the background to white.
                    graphics.Clear(Color.White);

                    // Apply a scaling transform before drawing.
                    graphics.ScaleTransform(scaleX, scaleY);

                    // Create a solid brush for the text.
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        // Choose a font. If the requested font is unavailable, Aspose.Drawing falls back to a default.
                        using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                        {
                            // Draw the string. The scaling transform will affect the size and position.
                            graphics.DrawString(
                                text,
                                font,
                                brush,
                                new PointF(10, 50) // Position before scaling; will be scaled by the transform.
                            );
                        }
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
