using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

class Program
{
    static void Main()
    {
        // Define file names relative to the current directory
        string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.jpg");
        string resultPath = Path.Combine(Environment.CurrentDirectory, "clipped.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a sample source image (200x200) with some content.
            // ------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.LightBlue);

                    // Draw a filled rectangle
                    using (Brush rectBrush = new SolidBrush(Color.Orange))
                    {
                        g.FillRectangle(rectBrush, 20, 20, 160, 120);
                    }

                    // Draw some text
                    using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (Brush textBrush = new SolidBrush(Color.DarkBlue))
                    {
                        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        g.DrawString("Demo", font, textBrush, new PointF(40, 80));
                    }
                }

                // Save the source image (JPEG is fine for the demo)
                sourceBitmap.Save(sourcePath, ImageFormat.Jpeg);
                Console.WriteLine($"Source image created at: {sourcePath}");
            }

            // ------------------------------------------------------------
            // 2. Load the source image.
            // ------------------------------------------------------------
            using (Image sourceImage = Image.FromFile(sourcePath))
            {
                // Create a new bitmap for the result with the same size
                using (Bitmap resultBitmap = new Bitmap(sourceImage.Width, sourceImage.Height))
                {
                    using (Graphics graphics = Graphics.FromImage(resultBitmap))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        graphics.Clear(Color.Transparent);

                        // ------------------------------------------------------------
                        // 3. Define an elliptical clipping region.
                        // ------------------------------------------------------------
                        using (GraphicsPath ellipsePath = new GraphicsPath())
                        {
                            // The ellipse will be inset by 10 pixels from each edge
                            Rectangle ellipseRect = new Rectangle(10, 10,
                                sourceImage.Width - 20, sourceImage.Height - 20);
                            ellipsePath.AddEllipse(ellipseRect);

                            // Apply the clipping region
                            graphics.SetClip(ellipsePath, CombineMode.Replace);

                            // ------------------------------------------------------------
                            // 4. Draw the source image – only the ellipse area will be rendered.
                            // ------------------------------------------------------------
                            graphics.DrawImage(sourceImage, 0, 0, sourceImage.Width, sourceImage.Height);

                            // ------------------------------------------------------------
                            // 5. Reset clipping (optional, not required before drawing the border)
                            // ------------------------------------------------------------
                            graphics.ResetClip();

                            // ------------------------------------------------------------
                            // 6. Draw the ellipse border.
                            // ------------------------------------------------------------
                            using (Pen borderPen = new Pen(Color.Red, 5))
                            {
                                // Ensure the border follows the same ellipse
                                graphics.DrawPath(borderPen, ellipsePath);
                            }
                        }
                    }

                    // ------------------------------------------------------------
                    // 7. Save the result as PNG.
                    // ------------------------------------------------------------
                    resultBitmap.Save(resultPath, ImageFormat.Png);
                    Console.WriteLine($"Clipped image saved at: {resultPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any error – do not swallow exceptions.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
