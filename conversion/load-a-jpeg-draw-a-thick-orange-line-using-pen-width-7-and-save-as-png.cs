using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define paths for the temporary files
        string baseDir = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        string jpegPath = Path.Combine(baseDir, "sample.jpg");
        string pngPath = Path.Combine(baseDir, "result.png");

        try
        {
            // Ensure the working directory exists
            Directory.CreateDirectory(baseDir);

            // -----------------------------------------------------------------
            // Step 1: Create a sample JPEG image programmatically
            // -----------------------------------------------------------------
            using (Bitmap bitmap = new Bitmap(200, 200))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with a light color
                    graphics.Clear(Color.LightGray);

                    // Draw a simple rectangle so the JPEG is not empty
                    using (Pen thinPen = new Pen(Color.DarkGray, 1))
                    {
                        graphics.DrawRectangle(thinPen, 20, 20, 160, 160);
                    }
                }

                // Save as JPEG
                bitmap.Save(jpegPath, ImageFormat.Jpeg);
                Console.WriteLine($"Created sample JPEG at: {jpegPath}");
            }

            // Verify the JPEG was created
            if (!File.Exists(jpegPath))
                throw new FileNotFoundException("Failed to create the sample JPEG file.", jpegPath);

            // -----------------------------------------------------------------
            // Step 2: Load the JPEG, draw a thick orange line, and save as PNG
            // -----------------------------------------------------------------
            using (Image image = Image.FromFile(jpegPath))
            {
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    // Create a thick orange pen (width = 7)
                    using (Pen orangePen = new Pen(Color.Orange, 7))
                    {
                        // Draw a diagonal line across the image
                        graphics.DrawLine(orangePen, 10, 10, image.Width - 10, image.Height - 10);
                    }
                }

                // Save the modified image as PNG
                image.Save(pngPath, ImageFormat.Png);
                Console.WriteLine($"Saved PNG with orange line at: {pngPath}");
            }

            // Verify the PNG was saved correctly
            if (!File.Exists(pngPath))
                throw new FileNotFoundException("Failed to save the PNG file.", pngPath);

            FileInfo pngInfo = new FileInfo(pngPath);
            if (pngInfo.Length == 0)
                throw new InvalidDataException("The resulting PNG file is empty.");

            Console.WriteLine("Operation completed successfully.");
        }
        catch (Exception ex)
        {
            // Report any errors clearly
            Console.Error.WriteLine($"Error: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
