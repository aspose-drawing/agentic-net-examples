using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "lightgray.png");

        try
        {
            // Create a new bitmap with the required dimensions
            using (Bitmap bitmap = new Bitmap(640, 480))
            {
                // Obtain a Graphics object for drawing on the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Define a light gray color (RGB 211,211,211)
                    Color lightGray = Color.FromArgb(211, 211, 211);

                    // Create a solid brush with the light gray color
                    using (SolidBrush brush = new SolidBrush(lightGray))
                    {
                        // Fill the entire canvas
                        graphics.FillRectangle(brush, 0, 0, bitmap.Width, bitmap.Height);
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");

            // Simple verification that the file exists and is not empty
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine("Verification passed: file exists and contains data.");
            }
            else
            {
                Console.Error.WriteLine("Verification failed: file is missing or empty.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
