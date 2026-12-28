using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define relative file names for the sample input and output images.
        const string inputFileName = "sample_input.bmp";
        const string outputFileName = "sample_output.png";

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple input image programmatically.
            // -----------------------------------------------------------------
            const int width = 300;
            const int height = 300;

            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white.
                    graphics.Clear(Color.White);

                    // Optionally draw a small red square to prove the image was created.
                    using (var brush = new SolidBrush(Color.Red))
                    {
                        graphics.FillRectangle(brush, width / 4, height / 4, width / 2, height / 2);
                    }
                }

                // Save the bitmap as a BMP file (any format works for the load step).
                bitmap.Save(inputFileName, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the existing image, draw concentric circles, and save as PNG.
            // -----------------------------------------------------------------
            using (var image = Image.FromFile(inputFileName))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Create a GraphicsPath that will hold all circles.
                    using (var path = new GraphicsPath())
                    {
                        // Determine the centre of the image.
                        int centerX = image.Width / 2;
                        int centerY = image.Height / 2;

                        // Maximum radius so circles stay inside the image.
                        int maxRadius = Math.Min(centerX, centerY) - 10;

                        // Add circles with decreasing radius (step = 20 pixels).
                        for (int radius = maxRadius; radius > 0; radius -= 20)
                        {
                            var rect = new Rectangle(
                                centerX - radius,
                                centerY - radius,
                                radius * 2,
                                radius * 2);

                            path.AddEllipse(rect);
                        }

                        // Draw the path using a blue pen.
                        graphics.DrawPath(Pens.Blue, path);
                    }
                }

                // Save the modified image as PNG.
                image.Save(outputFileName, ImageFormat.Png);
            }

            Console.WriteLine($"Concentric circles drawn successfully. Output saved to '{outputFileName}'.");
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report and rethrow.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
        finally
        {
            // Clean up the temporary input file if it exists.
            try
            {
                if (File.Exists(inputFileName))
                {
                    File.Delete(inputFileName);
                }
            }
            catch
            {
                // If cleanup fails, we intentionally ignore it – it does not affect the main task.
            }
        }
    }
}
