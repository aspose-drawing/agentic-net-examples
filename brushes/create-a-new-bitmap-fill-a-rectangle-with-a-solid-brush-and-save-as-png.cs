using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 100;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "filled_rectangle.png");

        try
        {
            // Ensure the output directory exists
            string outputDir = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            // Create a bitmap with 32‑bit ARGB pixel format
            using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear the background (optional, makes transparent background white)
                    graphics.Clear(Color.White);

                    // Fill the entire bitmap with a solid brush
                    using (SolidBrush brush = new SolidBrush(Color.CornflowerBlue))
                    {
                        graphics.FillRectangle(brush, new Rectangle(0, 0, width, height));
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to \"{outputPath}\" ({info.Length} bytes).");
                    return 0;
                }
                Console.Error.WriteLine("The image file was created but is empty.");
                return 1;
            }

            Console.Error.WriteLine("Failed to create the image file.");
            return 1;
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
