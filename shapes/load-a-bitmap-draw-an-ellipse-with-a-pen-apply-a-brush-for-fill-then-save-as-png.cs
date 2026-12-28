using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "ellipse.png");

        try
        {
            // Create a new bitmap (200x200) with 32‑bit ARGB pixel format
            using (Bitmap bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear the background to white
                graphics.Clear(Color.White);

                // Define a semi‑transparent red brush for filling the ellipse
                // Define a blue pen with a thickness of 3 pixels for the ellipse outline
                using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                using (Pen outlinePen = new Pen(Color.Blue, 3))
                {
                    // Define the bounding rectangle for the ellipse
                    float x = 20f;
                    float y = 20f;
                    float width = 160f;
                    float height = 160f;

                    // Fill the ellipse
                    graphics.FillEllipse(fillBrush, x, y, width, height);

                    // Draw the ellipse outline
                    graphics.DrawEllipse(outlinePen, x, y, width, height);
                }

                // Save the resulting image as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Ellipse image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the ellipse image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
