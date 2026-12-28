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
        // Prepare a temporary folder for the demo files
        string demoFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(demoFolder);

        string sourcePath = Path.Combine(demoFolder, "source.png");
        string mirroredPath = Path.Combine(demoFolder, "mirrored.png");

        const int width = 200;
        const int height = 150;

        // -----------------------------------------------------------------
        // 1. Create a simple source PNG image programmatically
        // -----------------------------------------------------------------
        try
        {
            using (var sourceBmp = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(sourceBmp))
            {
                // Background
                g.Clear(Color.LightBlue);

                // Draw a filled ellipse
                using (var brush = new SolidBrush(Color.DarkOrange))
                {
                    g.FillEllipse(brush, 20, 20, 160, 110);
                }

                // Draw some text
                using (var font = new Font("Arial", 16, FontStyle.Bold, GraphicsUnit.Point))
                {
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    g.DrawString("Original", font, Brushes.Black, new PointF(40, 60));
                }

                // Save as PNG
                sourceBmp.Save(sourcePath, ImageFormat.Png);
                Console.WriteLine($"Source image created at: {sourcePath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error creating source image: {ex}");
            return;
        }

        // -----------------------------------------------------------------
        // 2. Load the source image, apply vertical flip via transform, and save
        // -----------------------------------------------------------------
        try
        {
            using (Image srcImg = Image.FromFile(sourcePath))
            using (var destBmp = new Bitmap(srcImg.Width, srcImg.Height, PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(destBmp))
            {
                // Optional: clear destination background
                g.Clear(Color.Transparent);

                // Build a transformation matrix:
                //   1) Translate the origin to the bottom of the image (0, height)
                //   2) Scale Y by -1 to flip vertically
                var transform = new Matrix();
                transform.Translate(0, srcImg.Height);
                transform.Scale(1, -1);
                g.Transform = transform;

                // Draw the source image; the transform makes it appear mirrored vertically
                g.DrawImage(srcImg, 0, 0, srcImg.Width, srcImg.Height);

                // Save the result
                destBmp.Save(mirroredPath, ImageFormat.Png);
                Console.WriteLine($"Mirrored image saved at: {mirroredPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing images: {ex}");
            return;
        }

        // -----------------------------------------------------------------
        // 3. Verify that the output file exists
        // -----------------------------------------------------------------
        if (File.Exists(mirroredPath))
        {
            Console.WriteLine("Operation completed successfully.");
        }
        else
        {
            Console.Error.WriteLine("Mirrored image was not created.");
        }
    }
}
