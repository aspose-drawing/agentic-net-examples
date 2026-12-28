using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current working directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source PNG image (white background)
            // -----------------------------------------------------------------
            const int width = 400;
            const int height = 400;

            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                }

                // Save the source image
                bitmap.Save(inputPath, ImageFormat.Png);
                Console.WriteLine($"Created source image: {inputPath}");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the image, draw concentric circles with DrawPath,
            //         and save the result.
            // -----------------------------------------------------------------
            using (var sourceImage = (Bitmap)Image.FromFile(inputPath))
            {
                using (var graphics = Graphics.FromImage(sourceImage))
                {
                    // Enable high‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    int centerX = sourceImage.Width / 2;
                    int centerY = sourceImage.Height / 2;
                    int maxRadius = Math.Min(centerX, centerY) - 10; // leave a margin

                    // Define a set of colors to cycle through
                    Color[] colors = new Color[]
                    {
                        Color.Red,
                        Color.Green,
                        Color.Blue,
                        Color.Orange,
                        Color.Purple
                    };

                    // Draw circles decreasing radius by 30 pixels each step
                    for (int radius = maxRadius, i = 0; radius > 0; radius -= 30, i++)
                    {
                        // Build a path that contains a single ellipse (circle)
                        using (var circlePath = new GraphicsPath())
                        {
                            Rectangle rect = new Rectangle(
                                centerX - radius,
                                centerY - radius,
                                radius * 2,
                                radius * 2);

                            circlePath.AddEllipse(rect);

                            // Create a pen with the current color
                            using (var pen = new Pen(colors[i % colors.Length], 3))
                            {
                                // Draw the path onto the image
                                graphics.DrawPath(pen, circlePath);
                            }
                        }
                    }
                }

                // Save the modified image
                sourceImage.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Concentric circles drawn and saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
