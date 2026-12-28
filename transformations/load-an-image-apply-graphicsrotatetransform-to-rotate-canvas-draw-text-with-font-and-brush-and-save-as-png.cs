using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const string originalPath = "sample.bmp";
        const string outputPath = "rotated_with_text.png";

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple source image programmatically
            // -------------------------------------------------
            CreateSampleImage(originalPath);

            // -------------------------------------------------
            // Step 2: Load the image, rotate canvas, draw text, save as PNG
            // -------------------------------------------------
            using (Image sourceImage = Image.FromFile(originalPath))
            {
                // Ensure we are working with a Bitmap for pixel operations
                using (Bitmap srcBitmap = new Bitmap(sourceImage))
                {
                    // Create a destination bitmap with the same dimensions
                    using (Bitmap destBitmap = new Bitmap(srcBitmap.Width, srcBitmap.Height, PixelFormat.Format32bppArgb))
                    {
                        // Set resolution to match source (optional but keeps quality)
                        destBitmap.SetResolution(srcBitmap.HorizontalResolution, srcBitmap.VerticalResolution);

                        using (Graphics graphics = Graphics.FromImage(destBitmap))
                        {
                            // High‑quality rendering settings
                            graphics.SmoothingMode = SmoothingMode.AntiAlias;
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                            // Move origin to center, rotate, then move back
                            float cx = srcBitmap.Width / 2f;
                            float cy = srcBitmap.Height / 2f;
                            graphics.TranslateTransform(cx, cy);
                            graphics.RotateTransform(45f); // rotate 45 degrees
                            graphics.TranslateTransform(-cx, -cy);

                            // Draw the original image onto the transformed canvas
                            graphics.DrawImage(srcBitmap, 0, 0, srcBitmap.Width, srcBitmap.Height);

                            // -------------------------------------------------
                            // Step 3: Draw overlay text
                            // -------------------------------------------------
                            using (Font font = new Font("Arial", 20, FontStyle.Bold, GraphicsUnit.Point))
                            using (Brush textBrush = new SolidBrush(Color.Yellow))
                            {
                                // Position the text near the top‑left corner
                                PointF textLocation = new PointF(10f, 10f);
                                graphics.DrawString("Rotated", font, textBrush, textLocation);
                            }
                        }

                        // Save the result as PNG
                        destBitmap.Save(outputPath, ImageFormat.Png);
                    }
                }
            }

            Console.WriteLine($"Image processing completed successfully.");
            Console.WriteLine($"Source image:  {originalPath}");
            Console.WriteLine($"Output image:  {outputPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow; report the error with details
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex.GetType().FullName + ": " + ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Generates a simple bitmap with a colored background and a red ellipse.
    /// The file is saved to the specified path.
    /// </summary>
    private static void CreateSampleImage(string path)
    {
        const int width = 200;
        const int height = 200;

        using (Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb))
        {
            bmp.SetResolution(96f, 96f); // standard screen DPI

            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Fill background
                g.Clear(Color.DarkSlateBlue);

                // Draw a red ellipse in the center
                using (Brush ellipseBrush = new SolidBrush(Color.Red))
                {
                    Rectangle ellipseRect = new Rectangle(30, 30, width - 60, height - 60);
                    g.FillEllipse(ellipseBrush, ellipseRect);
                }
            }

            // Save as BMP (any format works for the subsequent load)
            bmp.Save(path, ImageFormat.Bmp);
        }
    }
}
