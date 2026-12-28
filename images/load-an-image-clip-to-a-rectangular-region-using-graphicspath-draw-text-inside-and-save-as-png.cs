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
        // Define relative file names
        const string sourceFile = "source.png";
        const string outputFile = "clipped.png";

        try
        {
            // -------------------------------------------------
            // 1. Create a sample source image programmatically
            // -------------------------------------------------
            CreateSampleSourceImage(sourceFile);

            // -------------------------------------------------
            // 2. Load the source image
            // -------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(sourceFile))
            {
                // -------------------------------------------------
                // 3. Prepare destination bitmap (same size as source)
                // -------------------------------------------------
                using (Bitmap destBitmap = new Bitmap(sourceBitmap.Width, sourceBitmap.Height))
                {
                    using (Graphics graphics = Graphics.FromImage(destBitmap))
                    {
                        // Optional: clear background (transparent)
                        graphics.Clear(Color.Transparent);

                        // -------------------------------------------------
                        // 4. Define clipping rectangle via GraphicsPath
                        // -------------------------------------------------
                        Rectangle clipRect = new Rectangle(50, 50, 100, 100);
                        using (GraphicsPath clipPath = new GraphicsPath())
                        {
                            clipPath.AddRectangle(clipRect);
                            graphics.SetClip(clipPath);
                        }

                        // -------------------------------------------------
                        // 5. Draw the source image – only the clipped area will appear
                        // -------------------------------------------------
                        graphics.DrawImage(sourceBitmap, Point.Empty);

                        // -------------------------------------------------
                        // 6. Draw text inside the clipped region
                        // -------------------------------------------------
                        using (Font font = new Font("Arial", 16, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (SolidBrush textBrush = new SolidBrush(Color.Red))
                        {
                            StringFormat format = new StringFormat
                            {
                                Alignment = StringAlignment.Center,
                                LineAlignment = StringAlignment.Center
                            };
                            graphics.DrawString("Hello", font, textBrush, clipRect, format);
                        }

                        // -------------------------------------------------
                        // 7. Save the result as PNG
                        // -------------------------------------------------
                        destBitmap.Save(outputFile, ImageFormat.Png);
                    }
                }
            }

            Console.WriteLine($"Clipped image saved successfully to '{Path.GetFullPath(outputFile)}'.");
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report and rethrow
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }

    private static void CreateSampleSourceImage(string filePath)
    {
        // Create a simple bitmap with a colored background and a circle
        using (Bitmap bmp = new Bitmap(200, 200))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Fill background
                g.Clear(Color.LightBlue);

                // Draw a dark blue ellipse
                using (Pen pen = new Pen(Color.DarkBlue, 3))
                {
                    g.DrawEllipse(pen, 20, 20, 160, 160);
                }
            }

            // Save as PNG using the Aspose.Drawing ImageFormat
            bmp.Save(filePath, ImageFormat.Png);
        }
    }
}
