using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image dimensions
        const int width = 300;
        const int height = 600;

        // Output file path (relative to the current working directory)
        string outputFile = Path.Combine(Environment.CurrentDirectory, "vertical_lines.png");

        try
        {
            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Build a path consisting of several vertical lines
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        // Define spacing and line count
                        int lineCount = 5;
                        int spacing = width / (lineCount + 1);

                        for (int i = 1; i <= lineCount; i++)
                        {
                            int x = i * spacing;
                            // Each line goes from top (0) to bottom (height)
                            path.StartFigure();
                            path.AddLine(x, 0, x, height);
                        }

                        // Use a blue pen
                        using (Pen pen = new Pen(Color.Blue))
                        {
                            // Draw the constructed path onto the bitmap
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully created and saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
