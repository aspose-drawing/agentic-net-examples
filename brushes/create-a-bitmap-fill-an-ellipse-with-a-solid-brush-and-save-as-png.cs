using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ellipse.png");

        try
        {
            // Create a bitmap, draw an ellipse, and save as PNG
            using (var bitmap = new Bitmap(200, 200))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var brush = new SolidBrush(Color.CornflowerBlue))
            {
                graphics.Clear(Color.White);                     // Fill background
                graphics.FillEllipse(brush, 20, 20, 160, 160);   // Draw ellipse
                bitmap.Save(outputPath, ImageFormat.Png);        // Save image
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
                Console.WriteLine($"Ellipse image saved successfully to: {outputPath}");
            else
                Console.Error.WriteLine("Failed to save the image file.");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
