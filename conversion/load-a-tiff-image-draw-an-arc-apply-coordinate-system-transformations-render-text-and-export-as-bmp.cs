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
            // Working directory for all generated files
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string tiffPath = Path.Combine(baseDir, "sample.tif");
            string bmpPath = Path.Combine(baseDir, "result.bmp");

            // 1️⃣ Create a sample TIFF image that we will later load
            CreateSampleTiff(tiffPath);

            // 2️⃣ Load the TIFF image
            using (Bitmap bitmap = (Bitmap)Image.FromFile(tiffPath))
            {
                // 3️⃣ Obtain a Graphics object for drawing
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // 4️⃣ Draw an arc
                    using (Pen arcPen = new Pen(Color.Red, 3))
                    {
                        // Arc will be drawn inside a rectangle that leaves a 10‑pixel margin
                        Rectangle arcRect = new Rectangle(10, 10, bitmap.Width - 20, bitmap.Height - 20);
                        // Start at 45°, sweep 270°
                        g.DrawArc(arcPen, arcRect, 45, 270);
                    }

                    // 5️⃣ Apply coordinate‑system transformations
                    // Move origin to the centre, rotate 30°, then scale to 80%
                    g.TranslateTransform(bitmap.Width / 2f, bitmap.Height / 2f);
                    g.RotateTransform(30);
                    g.ScaleTransform(0.8f, 0.8f);

                    // Draw a rectangle after the transform to visualise it
                    using (Pen rectPen = new Pen(Color.Blue, 2))
                    {
                        // Rectangle centred at the transformed origin
                        RectangleF rect = new RectangleF(-50, -30, 100, 60);
                        g.DrawRectangle(rectPen, rect.X, rect.Y, rect.Width, rect.Height);
                    }

                    // Reset transformations before drawing text
                    g.ResetTransform();

                    // 6️⃣ Render text
                    using (Font font = new Font("Arial", 24, FontStyle.Bold))
                    using (SolidBrush textBrush = new SolidBrush(Color.Green))
                    {
                        string text = "Aspose.Drawing Demo";
                        SizeF textSize = g.MeasureString(text, font);
                        PointF textPos = new PointF(
                            (bitmap.Width - textSize.Width) / 2,
                            (bitmap.Height - textSize.Height) / 2);
                        g.DrawString(text, font, textBrush, textPos);
                    }
                }

                // 7️⃣ Save the modified image as BMP
                bitmap.Save(bmpPath, ImageFormat.Bmp);
                Console.WriteLine($"BMP image successfully saved to: {bmpPath}");
            }
        }
        catch (Exception ex)
        {
            // Report error and exit with a non‑zero code
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }

    // Helper: creates a simple 200×200 TIFF image with a light‑gray background and a blue ellipse
    static void CreateSampleTiff(string path)
    {
        using (Bitmap bmp = new Bitmap(200, 200))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);

                using (Pen pen = new Pen(Color.DarkBlue, 2))
                using (SolidBrush brush = new SolidBrush(Color.LightBlue))
                {
                    Rectangle ellipseRect = new Rectangle(20, 20, 160, 160);
                    g.FillEllipse(brush, ellipseRect);
                    g.DrawEllipse(pen, ellipseRect);
                }
            }

            bmp.Save(path, ImageFormat.Tiff);
        }
    }
}
