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
        // Define file names in the current directory (relative paths)
        string gifPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.gif");
        string bmpPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_converted.bmp");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple GIF image programmatically.
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(300, 150, PixelFormat.Format32bppArgb))
            {
                // Fill background
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.DarkSlateBlue);

                    // Draw a simple shape to make the GIF non‑empty
                    using (var pen = new Pen(Color.Gold, 4))
                    {
                        g.DrawEllipse(pen, 20, 20, 260, 110);
                    }

                    // Optional: add a small text to the GIF itself
                    using (var font = new Font("Arial", 12, FontStyle.Italic))
                    using (var brush = new SolidBrush(Color.White))
                    {
                        g.DrawString("Original GIF", font, brush, new PointF(80, 60));
                    }
                }

                // Save as GIF
                bitmap.Save(gifPath, ImageFormat.Gif);
                Console.WriteLine($"Created sample GIF at: {gifPath}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the GIF, render additional text, and save as BMP.
            // ------------------------------------------------------------
            using (var image = Image.FromFile(gifPath))
            using (var graphics = Graphics.FromImage(image))
            {
                // High quality rendering settings (optional)
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Define the text to draw
                const string overlayText = "Hello Aspose!";
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (var brush = new SolidBrush(Color.Yellow))
                {
                    // Measure text to center it
                    SizeF textSize = graphics.MeasureString(overlayText, font);
                    float x = (image.Width - textSize.Width) / 2;
                    float y = (image.Height - textSize.Height) / 2;

                    graphics.DrawString(overlayText, font, brush, new PointF(x, y));
                }

                // Save the modified image as BMP
                image.Save(bmpPath, ImageFormat.Bmp);
                Console.WriteLine($"Converted image saved as BMP at: {bmpPath}");
            }

            // ------------------------------------------------------------
            // Step 3: Verify the BMP file exists.
            // ------------------------------------------------------------
            if (File.Exists(bmpPath))
            {
                Console.WriteLine("BMP file successfully created and verified.");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the BMP file.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors clearly.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.GetType().FullName);
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
