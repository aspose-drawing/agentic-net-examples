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
        // Define file names relative to the current directory
        string pngPath = Path.Combine(Environment.CurrentDirectory, "sample.png");
        string jpegPath = Path.Combine(Environment.CurrentDirectory, "result.jpg");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple PNG image that will be used as input
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                    // Draw a light gray border so we can see the canvas
                    using (var borderPen = new Pen(Color.LightGray, 1))
                    {
                        g.DrawRectangle(borderPen, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
                    }
                }

                // Save the PNG image
                bitmap.Save(pngPath, ImageFormat.Png);
                Console.WriteLine($"Created source PNG: {pngPath}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the PNG, draw an arc, fill a shape, render text
            // ------------------------------------------------------------
            using (var image = Image.FromFile(pngPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // High‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // 2a) Draw an arc with a blue pen
                    using (var arcPen = new Pen(Color.Blue, 3))
                    {
                        RectangleF arcRect = new RectangleF(20, 20, 160, 160);
                        float startAngle = 45f;
                        float sweepAngle = 270f;
                        graphics.DrawArc(arcPen, arcRect, startAngle, sweepAngle);
                    }

                    // 2b) Fill an ellipse (part of the same area) with a semi‑transparent brush
                    using (var fillBrush = new SolidBrush(Color.FromArgb(80, Color.Red)))
                    {
                        RectangleF ellipseRect = new RectangleF(50, 50, 100, 100);
                        graphics.FillEllipse(fillBrush, ellipseRect);
                    }

                    // 2c) Render some text
                    using (var textBrush = new SolidBrush(Color.Black))
                    using (var font = new Font("Arial", 14, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        string text = "Aspose.Drawing Demo";
                        PointF textLocation = new PointF(20, 170);
                        graphics.DrawString(text, font, textBrush, textLocation);
                    }
                }

                // ------------------------------------------------------------
                // Step 3: Save the modified image as JPEG
                // ------------------------------------------------------------
                image.Save(jpegPath, ImageFormat.Jpeg);
                Console.WriteLine($"Saved JPEG output: {jpegPath}");
            }

            // ------------------------------------------------------------
            // Step 4: Verify that the JPEG file was created successfully
            // ------------------------------------------------------------
            if (File.Exists(jpegPath))
            {
                FileInfo info = new FileInfo(jpegPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Verification succeeded – JPEG size: {info.Length} bytes.");
                    return 0; // success
                }
                else
                {
                    Console.Error.WriteLine("Verification failed – JPEG file is empty.");
                    return 1;
                }
            }
            else
            {
                Console.Error.WriteLine("Verification failed – JPEG file was not created.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions; report them clearly
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} – {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
