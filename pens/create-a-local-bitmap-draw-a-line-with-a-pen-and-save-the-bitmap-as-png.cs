using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 150;
        string fileName = "line.png";
        string filePath = Path.Combine(Environment.CurrentDirectory, fileName);

        try
        {
            // Create a bitmap with the desired dimensions
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Create a pen (red, 3 pixels wide)
                    using (Pen pen = new Pen(Color.Red, 3))
                    {
                        // Draw a diagonal line from top‑left to bottom‑right
                        graphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(filePath, ImageFormat.Png);
                }
            }

            // Verify that the file was created
            if (File.Exists(filePath))
            {
                Console.WriteLine($"Image successfully saved to \"{filePath}\".");
                return 0;
            }
            else
            {
                Console.Error.WriteLine("Failed to create the PNG file.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
