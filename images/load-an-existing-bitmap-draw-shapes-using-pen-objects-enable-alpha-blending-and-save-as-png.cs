using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Create a working folder in the user's temporary directory
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workFolder);

        // Paths for the source and result images (relative to the working folder)
        string sourcePath = Path.Combine(workFolder, "source.png");
        string resultPath = Path.Combine(workFolder, "result.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap (200x200, white background)
            // -----------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                }

                // Save the source bitmap so we can load it later (simulates an existing file)
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
                Console.WriteLine($"Source image created at: {sourcePath}");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the existing bitmap
            // -----------------------------------------------------------------
            using (Bitmap bitmap = new Bitmap(sourcePath))
            {
                // -----------------------------------------------------------------
                // Step 3: Prepare the graphics object with alpha blending enabled
                // -----------------------------------------------------------------
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Enable high‑quality rendering and alpha blending (SourceOver is the default,
                    // but we set it explicitly for clarity)
                    graphics.CompositingMode = CompositingMode.SourceOver;
                    graphics.CompositingQuality = CompositingQuality.HighQuality;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

                    // -----------------------------------------------------------------
                    // Step 4: Create semi‑transparent pens
                    // -----------------------------------------------------------------
                    using (Pen redPen = new Pen(Color.FromArgb(128, 255, 0, 0), 5))   // 50 % transparent red
                    using (Pen greenPen = new Pen(Color.FromArgb(180, 0, 255, 0), 3)) // 70 % transparent green
                    using (Pen bluePen = new Pen(Color.FromArgb(200, 0, 0, 255), 2))  // 78 % transparent blue
                    {
                        // Draw a rectangle
                        graphics.DrawRectangle(redPen, 20, 20, 160, 160);

                        // Draw an ellipse inside the rectangle
                        graphics.DrawEllipse(greenPen, 40, 40, 120, 120);

                        // Draw a diagonal line
                        graphics.DrawLine(bluePen, 20, 180, 180, 20);
                    }
                }

                // -----------------------------------------------------------------
                // Step 5: Save the modified bitmap as PNG
                // -----------------------------------------------------------------
                bitmap.Save(resultPath, ImageFormat.Png);
                Console.WriteLine($"Result image saved at: {resultPath}");
            }

            // Simple verification that the file exists and has non‑zero size
            FileInfo resultInfo = new FileInfo(resultPath);
            if (resultInfo.Exists && resultInfo.Length > 0)
            {
                Console.WriteLine("Image processing completed successfully.");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the result image.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
