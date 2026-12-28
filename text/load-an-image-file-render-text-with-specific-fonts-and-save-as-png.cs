using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define file paths (relative to the current directory)
        string baseImagePath = Path.Combine(Directory.GetCurrentDirectory(), "baseImage.bmp");
        string outputImagePath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple base image programmatically.
            // ------------------------------------------------------------
            using (var baseBitmap = new Bitmap(400, 200))
            {
                using (var g = Graphics.FromImage(baseBitmap))
                {
                    // Fill background with a light color
                    g.Clear(Color.LightGray);

                    // Draw a simple rectangle as a visual cue
                    using (var pen = new Pen(Color.DarkGray, 2))
                    {
                        g.DrawRectangle(pen, 10, 10, 380, 180);
                    }
                }

                // Save the base bitmap as BMP (any format works for the next step)
                baseBitmap.Save(baseImagePath, ImageFormat.Bmp);
            }

            // Verify that the base image was created
            if (!File.Exists(baseImagePath))
                throw new FileNotFoundException("Failed to create the base image.", baseImagePath);

            // ------------------------------------------------------------
            // Step 2: Load the created image, render text onto it, and save as PNG.
            // ------------------------------------------------------------
            using (var image = Image.FromFile(baseImagePath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define the font (ensure the font family exists on the system)
                    using (var font = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Define a solid brush for the text color
                        using (var brush = new SolidBrush(Color.FromArgb(255, 0, 120, 215))) // a blue shade
                        {
                            // Position where the text will be drawn
                            var textPosition = new PointF(20, 70);

                            // Draw the string onto the image
                            graphics.DrawString("Hello Aspose.Drawing!", font, brush, textPosition);
                        }
                    }

                    // Optional: improve text rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                }

                // Save the modified image as PNG
                image.Save(outputImagePath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 3: Verify the output file.
            // ------------------------------------------------------------
            if (File.Exists(outputImagePath))
            {
                var fileInfo = new FileInfo(outputImagePath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Success! PNG image saved to: {outputImagePath}");
                    Console.WriteLine($"File size: {fileInfo.Length} bytes");
                }
                else
                {
                    Console.Error.WriteLine("Error: The output PNG file was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine("Error: The output PNG file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine("An error occurred during processing:");
            Console.Error.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Clean up the temporary base image file if it exists.
            try
            {
                if (File.Exists(baseImagePath))
                    File.Delete(baseImagePath);
            }
            catch
            {
                // Ignored – not critical for the demo.
            }
        }
    }
}
