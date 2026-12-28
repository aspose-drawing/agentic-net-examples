using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int width = 640;
        const int height = 360;
        const string outputFile = "lightblue.png";

        try
        {
            // Create a bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Define a light‑blue solid brush
                    using (var brush = new SolidBrush(Color.LightBlue))
                    {
                        // Fill the entire canvas
                        graphics.FillRectangle(brush, 0, 0, width, height);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputFile))
            {
                var fileInfo = new FileInfo(outputFile);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully created: {outputFile} ({fileInfo.Length} bytes)");
                }
                else
                {
                    Console.Error.WriteLine($"Error: File '{outputFile}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: File '{outputFile}' was not created.");
            }
        }
        catch (Exception ex)
        {
            // Let the exception surface with a clear message
            Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
