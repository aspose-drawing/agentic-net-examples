using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        const int width = 640;
        const int height = 360;
        const string fileName = "pale_yellow.png";

        try
        {
            // Create a bitmap with the desired dimensions
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Define a pale yellow color (light yellow)
                    Color paleYellow = Color.FromArgb(255, 255, 255, 200); // ARGB: fully opaque, R=255, G=255, B=200

                    // Create a solid brush with the pale yellow color
                    using (SolidBrush brush = new SolidBrush(paleYellow))
                    {
                        // Fill the entire canvas
                        graphics.FillRectangle(brush, 0, 0, width, height);
                    }
                }

                // Determine the full path for the output file (relative to the current directory)
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);

                // Verify that the file was created and has a non‑zero size
                FileInfo info = new FileInfo(outputPath);
                if (!info.Exists)
                {
                    Console.Error.WriteLine($"Failed to create the file: {outputPath}");
                    return 1;
                }
                if (info.Length == 0)
                {
                    Console.Error.WriteLine($"The created file is empty: {outputPath}");
                    return 1;
                }

                Console.WriteLine($"Image successfully created: {outputPath} ({info.Length} bytes)");
            }

            return 0; // Success
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
