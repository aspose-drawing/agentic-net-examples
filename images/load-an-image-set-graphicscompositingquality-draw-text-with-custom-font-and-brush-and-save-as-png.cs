using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory (relative to the current working directory)
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap that we will later load.
            // -----------------------------------------------------------------
            string sourcePath = Path.Combine(outputDir, "source.bmp");
            using (Bitmap sourceBitmap = new Bitmap(300, 150))
            {
                // Fill background
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightGray);
                    // Draw a simple shape so the image is not empty
                    using (Pen pen = new Pen(Color.DarkGray, 2))
                    {
                        g.DrawRectangle(pen, 10, 10, 280, 130);
                    }
                }

                // Save the bitmap in BMP format (any format works for the demo)
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the image, adjust compositing quality, draw text, and save as PNG.
            // -----------------------------------------------------------------
            string resultPath = Path.Combine(outputDir, "result.png");
            using (Image image = Image.FromFile(sourcePath))
            {
                // Obtain a Graphics object for drawing onto the image
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    // Set high-quality compositing for better rendering of overlapped content
                    graphics.CompositingQuality = CompositingQuality.HighQuality;

                    // Define a custom font (Arial, 24pt, bold)
                    using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        // Define a solid brush with a distinct color
                        using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 30, 144, 255))) // DodgerBlue
                        {
                            // Draw the text onto the image
                            string text = "Aspose.Drawing Demo";
                            // Measure the text to center it
                            SizeF textSize = graphics.MeasureString(text, font);
                            float x = (image.Width - textSize.Width) / 2;
                            float y = (image.Height - textSize.Height) / 2;

                            graphics.DrawString(text, font, brush, new PointF(x, y));
                        }
                    }
                }

                // Save the modified image as PNG
                image.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine("Image processing completed successfully.");
            Console.WriteLine($"Source image:  {sourcePath}");
            Console.WriteLine($"Result image: {resultPath}");
        }
        catch (Exception ex)
        {
            // Report the error and exit with a non‑zero code.
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
