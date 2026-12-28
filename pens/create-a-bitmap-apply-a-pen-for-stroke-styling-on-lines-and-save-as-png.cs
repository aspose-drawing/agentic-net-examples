using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "styled_lines.png");

        // Ensure any previous file is removed to avoid false positives
        if (File.Exists(outputPath))
        {
            try
            {
                File.Delete(outputPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to delete existing file '{outputPath}': {ex.Message}");
                return;
            }
        }

        try
        {
            // Create a bitmap with a white background
            using (var bitmap = new Bitmap(400, 300))
            {
                // Fill the bitmap with white so the lines are visible
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);

                    // Create a blue pen with a thickness of 4 pixels
                    using (var pen = new Pen(Color.Blue, 4))
                    {
                        // Optional: set line join style for nicer corners
                        pen.LineJoin = LineJoin.Round;

                        // Draw several lines to demonstrate stroke styling
                        g.DrawLine(pen, 50, 50, 350, 50);   // top horizontal
                        g.DrawLine(pen, 350, 50, 350, 250); // right vertical
                        g.DrawLine(pen, 350, 250, 50, 250); // bottom horizontal
                        g.DrawLine(pen, 50, 250, 50, 50);   // left vertical
                        g.DrawLine(pen, 50, 50, 350, 250);  // diagonal
                    }

                    // Save the bitmap as PNG using the Aspose.Drawing-provided ImageFormat
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}' ({fileInfo.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"File '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the output file '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors; do not swallow them
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
        }
    }
}
