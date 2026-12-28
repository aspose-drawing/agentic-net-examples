using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Prepare a temporary working folder
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workFolder);

        // Paths for the intermediate and final images
        string sourcePath = Path.Combine(workFolder, "source.bmp");
        string resultPath = Path.Combine(workFolder, "rotated_filled_text.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple source bitmap (200x100) with a red ellipse
            // ------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(200, 100))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightGray);
                    using (Pen redPen = new Pen(Color.Red, 3))
                    {
                        g.DrawEllipse(redPen, 20, 20, 160, 60);
                    }
                }

                // Save the source bitmap locally (BMP format)
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // ------------------------------------------------------------
            // 2. Load the bitmap we just created
            // ------------------------------------------------------------
            using (Image loadedImage = Image.FromFile(sourcePath))
            {
                // The output image will have swapped dimensions because of 90° rotation
                int outWidth = loadedImage.Height;
                int outHeight = loadedImage.Width;

                using (Bitmap outputBitmap = new Bitmap(outWidth, outHeight))
                {
                    using (Graphics graphics = Graphics.FromImage(outputBitmap))
                    {
                        // High quality settings (optional but nice)
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                        // ------------------------------------------------------------
                        // 3. Rotate the coordinate system 90 degrees clockwise
                        // ------------------------------------------------------------
                        // Move origin to the centre of the output bitmap
                        graphics.TranslateTransform(outWidth / 2f, outHeight / 2f);
                        // Rotate 90 degrees
                        graphics.RotateTransform(90);
                        // Move origin back so that the original image draws correctly
                        graphics.TranslateTransform(-loadedImage.Width / 2f, -loadedImage.Height / 2f);

                        // Draw the original image onto the rotated canvas
                        graphics.DrawImage(loadedImage, 0, 0, loadedImage.Width, loadedImage.Height);

                        // ------------------------------------------------------------
                        // 4. Fill a rectangle with a blue brush (demonstrates Brushes.Blue)
                        // ------------------------------------------------------------
                        Rectangle fillRect = new Rectangle(10, 10, 80, 40);
                        using (Brush blueBrush = Brushes.Blue)
                        {
                            graphics.FillRectangle(blueBrush, fillRect);
                        }

                        // ------------------------------------------------------------
                        // 5. Render some text (demonstrates TextRenderingHint)
                        // ------------------------------------------------------------
                        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                        using (Font font = new Font("Arial", 12, FontStyle.Bold, GraphicsUnit.Point))
                        using (Brush textBrush = Brushes.Black)
                        {
                            string text = "Hello Aspose";
                            PointF textLocation = new PointF(15, 55);
                            graphics.DrawString(text, font, textBrush, textLocation);
                        }
                    }

                    // ------------------------------------------------------------
                    // 6. Save the final image as PNG (using ImageFormat.Png)
                    // ------------------------------------------------------------
                    outputBitmap.Save(resultPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Processing completed successfully.");
            Console.WriteLine($"Source bitmap: {sourcePath}");
            Console.WriteLine($"Result bitmap: {resultPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report it clearly
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Optional cleanup: keep the files for inspection, or delete them if desired
            // File.Delete(sourcePath);
            // File.Delete(resultPath);
        }
    }
}
