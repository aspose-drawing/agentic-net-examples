using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Define image dimensions
            const int width = 640;
            const int height = 360;

            // Create a bitmap and draw on it
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var brush = new SolidBrush(Color.LightCoral))
            {
                // Fill the entire canvas with LightCoral
                graphics.FillRectangle(brush, 0, 0, width, height);

                // Determine output path
                string outputFileName = "lightcoral.png";
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");

                // Verify that the file exists and is non‑empty
                if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
                {
                    Console.WriteLine("Verification passed: file exists and contains data.");
                }
                else
                {
                    Console.Error.WriteLine("Verification failed: file missing or empty.");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
        }
    }
}
