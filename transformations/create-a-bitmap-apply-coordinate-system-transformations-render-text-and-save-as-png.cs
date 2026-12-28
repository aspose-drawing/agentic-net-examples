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
        // Define file names relative to the current directory
        string sourceImagePath = Path.Combine(Directory.GetCurrentDirectory(), "source.png");
        string outputImagePath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a small source bitmap (100x100) with a simple gradient
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(100, 100))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill with a linear gradient from blue to light blue
                    var rect = new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height);
                    using (var brush = new LinearGradientBrush(
                        rect,
                        Color.LightBlue,
                        Color.Blue,
                        LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(brush, rect);
                    }
                }

                // Save the source bitmap so we can load it later (demonstrates loading)
                sourceBitmap.Save(sourceImagePath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // 2. Load the source bitmap we just created
            // ------------------------------------------------------------
            using (var loadedSource = new Bitmap(sourceImagePath))
            {
                // ------------------------------------------------------------
                // 3. Create the main bitmap where we will draw transformed content
                // ------------------------------------------------------------
                using (var canvas = new Bitmap(400, 200))
                {
                    using (var graphics = Graphics.FromImage(canvas))
                    {
                        // Clear background to white
                        graphics.Clear(Color.White);

                        // --------------------------------------------------------
                        // 4. Apply coordinate system transformations
                        // --------------------------------------------------------
                        // Move origin to the center of the canvas
                        graphics.TranslateTransform(canvas.Width / 2f, canvas.Height / 2f);
                        // Rotate 45 degrees
                        graphics.RotateTransform(45f);
                        // Scale by 1.5 on both axes
                        graphics.ScaleTransform(1.5f, 1.5f);

                        // --------------------------------------------------------
                        // 5. Draw the loaded source image using the transformed coordinates
                        // --------------------------------------------------------
                        // Since the origin is now at the center, draw the image centered
                        var destRect = new RectangleF(
                            -loadedSource.Width / 2f,
                            -loadedSource.Height / 2f,
                            loadedSource.Width,
                            loadedSource.Height);
                        graphics.DrawImage(loadedSource, destRect);

                        // --------------------------------------------------------
                        // 6. Reset transformation for text rendering (optional)
                        // --------------------------------------------------------
                        graphics.ResetTransform();

                        // --------------------------------------------------------
                        // 7. Render text onto the canvas
                        // --------------------------------------------------------
                        string text = "Hello, Aspose!";
                        using (var font = new Font("Arial", 24, FontStyle.Bold))
                        using (var textBrush = new SolidBrush(Color.DarkRed))
                        {
                            // Measure text to center it
                            var textSize = graphics.MeasureString(text, font);
                            var textPosition = new PointF(
                                (canvas.Width - textSize.Width) / 2f,
                                (canvas.Height - textSize.Height) / 2f);
                            graphics.DrawString(text, font, textBrush, textPosition);
                        }
                    }

                    // ------------------------------------------------------------
                    // 8. Save the final image as PNG
                    // ------------------------------------------------------------
                    canvas.Save(outputImagePath, ImageFormat.Png);
                }
            }

            // ------------------------------------------------------------
            // 9. Verify that the output file exists and report its size
            // ------------------------------------------------------------
            if (File.Exists(outputImagePath))
            {
                var fileInfo = new FileInfo(outputImagePath);
                Console.WriteLine($"Image successfully created: {outputImagePath}");
                Console.WriteLine($"File size: {fileInfo.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Clean up the temporary source image file (optional)
            if (File.Exists(sourceImagePath))
            {
                try { File.Delete(sourceImagePath); } catch { /* ignore cleanup errors */ }
            }
        }
    }
}
