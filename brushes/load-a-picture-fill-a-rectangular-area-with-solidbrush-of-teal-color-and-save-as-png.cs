using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare folders
        string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        string outputFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output");
        Directory.CreateDirectory(dataFolder);
        Directory.CreateDirectory(outputFolder);

        // Create a simple source image (200x200 white background) and save it locally
        string sourcePath = Path.Combine(dataFolder, "source.bmp");
        CreateSampleSourceImage(sourcePath, 200, 200);

        // Load the picture, fill a rectangle with teal color, and save as PNG
        string resultPath = Path.Combine(outputFolder, "filled.png");
        try
        {
            using (Bitmap bitmap = new Bitmap(sourcePath))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Define the rectangle area to fill
                Rectangle rect = new Rectangle(50, 50, 100, 100);

                // Create a teal solid brush and fill the rectangle
                using (SolidBrush tealBrush = new SolidBrush(Color.Teal))
                {
                    graphics.FillRectangle(tealBrush, rect);
                }

                // Save the modified image as PNG
                bitmap.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image processed successfully. Output saved to: {resultPath}");
        }
        catch (Exception ex)
        {
            // Report the error and exit with a non‑zero code
            Console.Error.WriteLine($"Error processing image: {ex.Message}");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Creates a plain white bitmap and saves it to the specified path.
    /// </summary>
    private static void CreateSampleSourceImage(string path, int width, int height)
    {
        using (Bitmap bmp = new Bitmap(width, height))
        using (Graphics g = Graphics.FromImage(bmp))
        using (SolidBrush whiteBrush = new SolidBrush(Color.White))
        {
            // Fill the whole bitmap with white
            g.FillRectangle(whiteBrush, new Rectangle(0, 0, width, height));

            // Save as BMP (any format works for the subsequent load)
            bmp.Save(path, ImageFormat.Bmp);
        }
    }
}
