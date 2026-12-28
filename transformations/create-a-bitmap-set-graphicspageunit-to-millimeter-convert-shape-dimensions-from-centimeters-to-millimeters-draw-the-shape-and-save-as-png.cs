using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define shape dimensions in centimeters
        const float rectWidthCm = 5f;   // 5 cm
        const float rectHeightCm = 3f;  // 3 cm
        const float rectPosXCm = 1f;    // 1 cm from left
        const float rectPosYCm = 1f;    // 1 cm from top

        // Convert centimeters to millimeters (1 cm = 10 mm)
        const float cmToMm = 10f;
        float rectWidthMm = rectWidthCm * cmToMm;
        float rectHeightMm = rectHeightCm * cmToMm;
        float rectPosXmm = rectPosXCm * cmToMm;
        float rectPosYmm = rectPosYCm * cmToMm;

        // Desired canvas size in millimeters
        const float canvasWidthMm = 100f;   // 100 mm (10 cm)
        const float canvasHeightMm = 100f;  // 100 mm (10 cm)

        // Choose a DPI for the bitmap (dots per inch)
        const float dpi = 300f; // high resolution

        // Helper to convert millimeters to pixels
        static int MmToPixels(float mm, float dpiValue) => (int)Math.Round(mm * dpiValue / 25.4f);

        int bitmapWidthPx = MmToPixels(canvasWidthMm, dpi);
        int bitmapHeightPx = MmToPixels(canvasHeightMm, dpi);

        // Prepare output path
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        try
        {
            // Create bitmap with the calculated pixel dimensions
            using (var bitmap = new Bitmap(bitmapWidthPx, bitmapHeightPx, PixelFormat.Format32bppArgb))
            {
                // Set the resolution so that the DPI we used is stored in the file
                bitmap.SetResolution(dpi, dpi);

                // Obtain a Graphics object to draw on the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Use millimeter as the unit for all drawing operations
                    graphics.PageUnit = GraphicsUnit.Millimeter;

                    // Optional: improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Create a pen for the rectangle border
                    using (var pen = new Pen(Color.Blue, 0.5f)) // 0.5 mm thickness
                    {
                        // Draw rectangle using millimeter coordinates
                        graphics.DrawRectangle(pen, rectPosXmm, rectPosYmm, rectWidthMm, rectHeightMm);
                    }

                    // Fill the rectangle with a semi‑transparent brush
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.LightCoral)))
                    {
                        graphics.FillRectangle(brush, rectPosXmm, rectPosYmm, rectWidthMm, rectHeightMm);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
                Console.WriteLine($"File size: {new FileInfo(outputPath).Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
