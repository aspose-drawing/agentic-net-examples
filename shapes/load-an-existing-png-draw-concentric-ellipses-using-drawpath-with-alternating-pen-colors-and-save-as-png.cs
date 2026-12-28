using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in a safe temporary folder
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workFolder);

        string inputPath = Path.Combine(workFolder, "input.png");
        string outputPath = Path.Combine(workFolder, "output.png");

        const int width = 800;
        const int height = 600;

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source PNG (white background)
            // -----------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(width, height))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                }

                sourceBitmap.Save(inputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the PNG we just created
            // -----------------------------------------------------------------
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    int ellipseCount = 10;
                    int maxInset = Math.Min(width, height) / 2;
                    int step = maxInset / ellipseCount;

                    for (int i = 0; i < ellipseCount; i++)
                    {
                        int inset = i * step;
                        Rectangle rect = new Rectangle(
                            inset,
                            inset,
                            width - 2 * inset,
                            height - 2 * inset);

                        // Create a path containing a single ellipse
                        using (GraphicsPath path = new GraphicsPath())
                        {
                            path.AddEllipse(rect);

                            // Alternate between blue and red pens
                            Color penColor = (i % 2 == 0) ? Color.Blue : Color.Red;
                            using (Pen pen = new Pen(penColor, 3))
                            {
                                graphics.DrawPath(pen, path);
                            }
                        }
                    }
                }

                // -----------------------------------------------------------------
                // Step 3: Save the modified image
                // -----------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine("Concentric ellipses drawn successfully.");
            Console.WriteLine($"Input image : {inputPath}");
            Console.WriteLine($"Output image: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors clearly
            Console.Error.WriteLine("An error occurred while processing the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
