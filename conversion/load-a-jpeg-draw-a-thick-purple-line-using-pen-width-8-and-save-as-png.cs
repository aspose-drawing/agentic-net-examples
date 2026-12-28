using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define file names in the current directory
        string jpegPath = Path.Combine(Environment.CurrentDirectory, "sample.jpg");
        string pngPath = Path.Combine(Environment.CurrentDirectory, "sample_with_line.png");

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple JPEG image to work with
            // -------------------------------------------------
            using (var bitmap = new Bitmap(200, 200))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with a light colour
                    graphics.Clear(Color.LightGray);

                    // Optionally draw something else – a small ellipse
                    using (var brush = new SolidBrush(Color.FromArgb(180, Color.CornflowerBlue)))
                    {
                        graphics.FillEllipse(brush, 50, 50, 100, 100);
                    }
                }

                // Save as JPEG
                bitmap.Save(jpegPath, ImageFormat.Jpeg);
                Console.WriteLine($"Created sample JPEG at: {jpegPath}");
            }

            // -------------------------------------------------
            // Step 2: Load the JPEG, draw a thick purple line, and save as PNG
            // -------------------------------------------------
            using (var image = Image.FromFile(jpegPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Create a purple pen with width 8
                    using (var pen = new Pen(Color.Purple, 8f))
                    {
                        // Draw a diagonal line across the image
                        graphics.DrawLine(pen, 10, 10, image.Width - 10, image.Height - 10);
                    }
                }

                // Save the modified image as PNG
                image.Save(pngPath, ImageFormat.Png);
                Console.WriteLine($"Saved PNG with line at: {pngPath}");
            }

            // -------------------------------------------------
            // Step 3: Verify the PNG was created successfully
            // -------------------------------------------------
            if (File.Exists(pngPath))
            {
                var fileInfo = new FileInfo(pngPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Verification succeeded – PNG file size: {fileInfo.Length} bytes.");
                }
                else
                {
                    Console.Error.WriteLine("Verification failed – PNG file is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine("Verification failed – PNG file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions; report them clearly
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} – {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
