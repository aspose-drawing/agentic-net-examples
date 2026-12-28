using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputPath = "output.png";

        try
        {
            // Create a blank bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Create a GraphicsPath and add three line segments (a triangle)
                    using (var path = new GraphicsPath())
                    {
                        // Define points of the triangle
                        var p1 = new Point(20, 20);
                        var p2 = new Point(180, 20);
                        var p3 = new Point(100, 150);

                        // Add lines: p1->p2, p2->p3, p3->p1
                        path.AddLine(p1, p2);
                        path.AddLine(p2, p3);
                        path.AddLine(p3, p1);

                        // Use a blue pen with a thickness of 2
                        using (var pen = new Pen(Color.Blue, 2))
                        {
                            // Draw the path onto the graphics surface
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (System.IO.File.Exists(outputPath))
            {
                var fileInfo = new System.IO.FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}'. Size: {fileInfo.Length} bytes.");
                }
                else
                {
                    Console.Error.WriteLine($"Error: File '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: File '{outputPath}' was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
