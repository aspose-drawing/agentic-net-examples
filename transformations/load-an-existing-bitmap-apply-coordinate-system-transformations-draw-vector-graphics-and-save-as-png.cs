using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        try
        {
            // Prepare output directory (relative to the executable location)
            string outputDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output");
            Directory.CreateDirectory(outputDir);

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap (BMP) that we will later load
            // -----------------------------------------------------------------
            string sourcePath = Path.Combine(outputDir, "source.bmp");
            const int srcWidth = 300;
            const int srcHeight = 200;

            using (var sourceBitmap = new Bitmap(srcWidth, srcHeight))
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background
                g.Clear(Color.LightGray);

                // Draw a red ellipse in the center
                using (var redBrush = new SolidBrush(Color.Red))
                {
                    int ellipseWidth = 180;
                    int ellipseHeight = 120;
                    int ellipseX = (srcWidth - ellipseWidth) / 2;
                    int ellipseY = (srcHeight - ellipseHeight) / 2;
                    g.FillEllipse(redBrush, ellipseX, ellipseY, ellipseWidth, ellipseHeight);
                }

                // Save as BMP (using Aspose.Drawing's ImageFormat)
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
                Console.WriteLine($"Source bitmap created at: {sourcePath}");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap, apply transformations, draw vector graphics
            // -----------------------------------------------------------------
            string resultPath = Path.Combine(outputDir, "result.png");

            // Load the bitmap (cast to Bitmap for further manipulation)
            using (var loadedBitmap = (Bitmap)Image.FromFile(sourcePath))
            using (var graphics = Graphics.FromImage(loadedBitmap))
            {
                // High quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // -------------------------------------------------------------
                // Apply coordinate system transformations
                // -------------------------------------------------------------
                // Move origin to the center of the image
                graphics.TranslateTransform(loadedBitmap.Width / 2f, loadedBitmap.Height / 2f);
                // Rotate 30 degrees clockwise
                graphics.RotateTransform(30f);
                // Scale down to 80%
                graphics.ScaleTransform(0.8f, 0.8f);
                // After transformations, draw shapes relative to the new origin

                // -------------------------------------------------------------
                // Draw vector graphics
                // -------------------------------------------------------------
                // Blue rectangle (centered)
                using (var bluePen = new Pen(Color.Blue, 3))
                {
                    int rectSize = 100;
                    graphics.DrawRectangle(bluePen, -rectSize / 2, -rectSize / 2, rectSize, rectSize);
                }

                // Green filled ellipse (offset)
                using (var greenBrush = new SolidBrush(Color.FromArgb(128, Color.Green)))
                {
                    int ellipseW = 120;
                    int ellipseH = 80;
                    graphics.FillEllipse(greenBrush, -ellipseW / 2 + 30, -ellipseH / 2 - 20, ellipseW, ellipseH);
                }

                // Diagonal magenta line
                using (var magentaPen = new Pen(Color.Magenta, 2))
                {
                    graphics.DrawLine(magentaPen, -150, -100, 150, 100);
                }

                // Text with a gradient brush
                using (var path = new GraphicsPath())
                using (var gradientBrush = new LinearGradientBrush(
                    new Rectangle(-150, -30, 300, 60),
                    Color.Orange,
                    Color.Purple,
                    LinearGradientMode.Horizontal))
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                {
                    string text = "Aspose.Drawing";
                    // Add text to path for better transformation handling
                    path.AddString(
                        text,
                        font.FontFamily,
                        (int)font.Style,
                        graphics.DpiY * font.Size / 72f,
                        new PointF(-150, -30),
                        StringFormat.GenericDefault);

                    graphics.FillPath(gradientBrush, path);
                }

                // Reset transformations to default before saving (optional)
                graphics.ResetTransform();

                // Save the modified image as PNG
                loadedBitmap.Save(resultPath, ImageFormat.Png);
                Console.WriteLine($"Result image saved at: {resultPath}");
            }

            Console.WriteLine("Processing completed successfully.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.ToString());
            return 1;
        }
    }
}
