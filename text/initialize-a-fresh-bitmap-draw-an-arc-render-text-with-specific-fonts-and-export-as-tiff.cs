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
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "arc_text_output.tiff");

        try
        {
            // Create a fresh bitmap with a known pixel format
            using (var bitmap = new Bitmap(400, 300, PixelFormat.Format24bppRgb))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    graphics.Clear(Color.White);

                    // ---- Draw an arc -------------------------------------------------
                    // Define the bounding rectangle for the ellipse that the arc belongs to
                    var arcRect = new RectangleF(50, 50, 300, 200);
                    // Create a blue pen with a moderate thickness
                    using (var arcPen = new Pen(Color.Blue, 3))
                    {
                        // Draw a half‑ellipse (180 degrees) starting at 0 degrees
                        graphics.DrawArc(arcPen, arcRect, 0, 180);
                    }

                    // ---- Render text -------------------------------------------------
                    // Choose a font that is commonly available; fallback to a generic family if needed
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Solid brush for the text color
                        using (var textBrush = new SolidBrush(Color.DarkRed))
                        {
                            string text = "Sample Text";
                            // Position the text near the bottom of the arc
                            var textLocation = new PointF(60, 180);
                            graphics.DrawString(text, font, textBrush, textLocation);
                        }
                    }
                }

                // Save the bitmap as a TIFF file using the ImageFormat.Tiff property
                bitmap.Save(outputPath, ImageFormat.Tiff);
            }

            // Verify that the file was created successfully
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the TIFF file – file does not exist after saving.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions; report them clearly
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.GetType().FullName + ": " + ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
