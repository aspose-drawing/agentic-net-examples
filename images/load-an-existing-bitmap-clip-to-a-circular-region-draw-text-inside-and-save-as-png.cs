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
            // Determine a working directory (current executable folder)
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string inputPath = Path.Combine(baseDir, "sample_input.bmp");
            string outputPath = Path.Combine(baseDir, "circular_text.png");

            // Create a sample bitmap to work with (if it does not already exist)
            CreateSampleBitmap(inputPath, 300, 300);

            // Load the existing bitmap
            using (Bitmap source = new Bitmap(inputPath))
            {
                // Create a destination bitmap with the same dimensions and a 32‑bpp ARGB pixel format
                using (Bitmap result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppPArgb))
                {
                    using (Graphics graphics = Graphics.FromImage(result))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;

                        // Define a circular clipping region
                        using (GraphicsPath circlePath = new GraphicsPath())
                        {
                            circlePath.AddEllipse(0, 0, source.Width, source.Height);
                            graphics.SetClip(circlePath);

                            // Draw the source image – only the circular area will be rendered because of the clip
                            graphics.DrawImage(source, 0, 0, source.Width, source.Height);
                        }

                        // Prepare text drawing parameters
                        string text = "Hello";
                        using (Font font = new Font("Arial", 48, FontStyle.Bold, GraphicsUnit.Point))
                        using (Brush textBrush = new SolidBrush(Color.White))
                        using (StringFormat format = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        })
                        {
                            RectangleF bounds = new RectangleF(0, 0, source.Width, source.Height);
                            graphics.DrawString(text, font, textBrush, bounds, format);
                        }
                    }

                    // Save the result as PNG
                    result.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Successfully created circular clipped image with text: {outputPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    // Helper method to generate a simple gradient bitmap for demonstration purposes
    private static void CreateSampleBitmap(string path, int width, int height)
    {
        using (Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppPArgb))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Point(0, 0),
                    new Point(width, height),
                    Color.CornflowerBlue,
                    Color.MediumSeaGreen))
                {
                    g.FillRectangle(brush, 0, 0, width, height);
                }
            }

            // Save as BMP (any format works for later loading)
            bmp.Save(path, ImageFormat.Bmp);
        }
    }
}
