using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputFile = "ellipse.png";

        try
        {
            // Create a blank bitmap.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white.
                    graphics.Clear(Color.White);

                    // Create a green pen.
                    using (var pen = new Pen(Color.Green, 3))
                    {
                        // Draw an ellipse that touches the edges of the canvas.
                        graphics.DrawEllipse(pen, 0, 0, width - 1, height - 1);
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and has the expected dimensions.
            if (!File.Exists(outputFile))
                throw new FileNotFoundException("The output file was not created.", outputFile);

            using (var loaded = Image.FromFile(outputFile))
            {
                if (loaded.Width != width || loaded.Height != height)
                    throw new InvalidOperationException("The saved image dimensions are incorrect.");
            }

            Console.WriteLine($"Ellipse image successfully saved to '{outputFile}'.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.GetType().Name} - {ex.Message}");
            return 1;
        }
    }
}
