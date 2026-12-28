using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        // Define file names in the current directory (no absolute paths)
        string jpegPath = Path.Combine(Environment.CurrentDirectory, "sample_input.jpg");
        string gifPath = Path.Combine(Environment.CurrentDirectory, "output_result.gif");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a sample JPEG image programmatically
            // ------------------------------------------------------------
            const int width = 400;
            const int height = 300;

            using (var bmp = new Bitmap(width, height))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    // Fill background
                    g.Clear(Color.LightGray);

                    // Draw a simple ellipse
                    using (var ellipsePen = new Pen(Color.DarkBlue, 3))
                    {
                        g.DrawEllipse(ellipsePen, 50, 50, 300, 200);
                    }

                    // Add some placeholder text
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var brush = new SolidBrush(Color.DarkRed))
                    {
                        g.DrawString("Sample JPEG", font, brush, new PointF(80, 120));
                    }
                }

                // Save as JPEG
                bmp.Save(jpegPath, ImageFormat.Jpeg);
            }

            // ------------------------------------------------------------
            // Step 2: Load the JPEG image, apply transformations, render text
            // ------------------------------------------------------------
            using (Image loadedImage = Image.FromFile(jpegPath))
            {
                // Create a new bitmap to hold the final result (same size as source)
                using (var resultBmp = new Bitmap(loadedImage.Width, loadedImage.Height))
                {
                    using (Graphics graphics = Graphics.FromImage(resultBmp))
                    {
                        // High quality rendering options
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                        // Draw the original JPEG onto the result bitmap
                        graphics.DrawImage(loadedImage, 0, 0, loadedImage.Width, loadedImage.Height);

                        // --------------------------------------------------------
                        // Apply coordinate transformations
                        // --------------------------------------------------------
                        graphics.TranslateTransform(loadedImage.Width / 2f, loadedImage.Height / 2f);
                        graphics.RotateTransform(30f);
                        graphics.ScaleTransform(0.8f, 0.8f);
                        graphics.TranslateTransform(-loadedImage.Width / 2f, -loadedImage.Height / 2f);

                        // --------------------------------------------------------
                        // Render text with a custom font
                        // --------------------------------------------------------
                        using (var fontFamily = new FontFamily("Times New Roman"))
                        using (var font = new Font(fontFamily, 36, FontStyle.Italic, GraphicsUnit.Pixel))
                        using (var textBrush = new SolidBrush(Color.FromArgb(200, Color.Yellow)))
                        {
                            string text = "Transformed Text";
                            // Measure text size to center it
                            SizeF textSize = graphics.MeasureString(text, font);
                            float textX = (loadedImage.Width - textSize.Width) / 2f;
                            float textY = (loadedImage.Height - textSize.Height) / 2f;

                            graphics.DrawString(text, font, textBrush, new PointF(textX, textY));
                        }

                        // Reset transformations (optional, not needed before saving)
                        graphics.ResetTransform();
                    }

                    // --------------------------------------------------------
                    // Step 3: Save the result as GIF
                    // --------------------------------------------------------
                    resultBmp.Save(gifPath, ImageFormat.Gif);
                }
            }

            Console.WriteLine("Processing completed successfully.");
            Console.WriteLine($"Input JPEG: {jpegPath}");
            Console.WriteLine($"Output GIF: {gifPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred during processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
