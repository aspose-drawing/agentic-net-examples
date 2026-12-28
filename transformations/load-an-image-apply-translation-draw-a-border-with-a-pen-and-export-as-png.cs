using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define file names relative to the current directory
        string baseDir = Directory.GetCurrentDirectory();
        string tempDir = Path.Combine(baseDir, "temp");
        string outputDir = Path.Combine(baseDir, "output");
        Directory.CreateDirectory(tempDir);
        Directory.CreateDirectory(outputDir);

        string sourcePath = Path.Combine(tempDir, "source.bmp");
        string resultPath = Path.Combine(outputDir, "translated_with_border.png");

        try
        {
            // -----------------------------------------------------------------
            // 1. Create a simple source image (a blue rectangle on a white canvas)
            // -----------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(200, 150))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    using (SolidBrush whiteBrush = new SolidBrush(Color.White))
                    {
                        g.FillRectangle(whiteBrush, new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height));
                    }

                    // Draw a blue rectangle
                    using (SolidBrush blueBrush = new SolidBrush(Color.Blue))
                    {
                        g.FillRectangle(blueBrush, new Rectangle(30, 30, 140, 90));
                    }
                }

                // Save the source bitmap to disk (BMP format is simple and supported)
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // 2. Load the image we just created
            // -----------------------------------------------------------------
            using (Image image = Image.FromFile(sourcePath))
            {
                // -----------------------------------------------------------------
                // 3. Apply a translation transform (move the drawing 20px right, 15px down)
                // -----------------------------------------------------------------
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    // Apply translation to the graphics object
                    graphics.TranslateTransform(20f, 15f);

                    // -----------------------------------------------------------------
                    // 4. Draw a red border around the translated image area
                    // -----------------------------------------------------------------
                    // The border should encompass the original image dimensions,
                    // but because of the translation the visual border will appear offset.
                    using (Pen redPen = new Pen(Color.Red, 4))
                    {
                        Rectangle borderRect = new Rectangle(0, 0, image.Width, image.Height);
                        graphics.DrawRectangle(redPen, borderRect);
                    }
                }

                // -----------------------------------------------------------------
                // 5. Export the modified image as PNG
                // -----------------------------------------------------------------
                image.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine("Image processing completed successfully.");
            Console.WriteLine($"Source image: {sourcePath}");
            Console.WriteLine($"Result image: {resultPath}");
        }
        catch (Exception ex)
        {
            // Report the error and rethrow
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
        finally
        {
            // Optional cleanup of the temporary source file
            try
            {
                if (File.Exists(sourcePath))
                {
                    File.Delete(sourcePath);
                }
            }
            catch
            {
                // Ignored – not critical for the demo
            }
        }
    }
}
