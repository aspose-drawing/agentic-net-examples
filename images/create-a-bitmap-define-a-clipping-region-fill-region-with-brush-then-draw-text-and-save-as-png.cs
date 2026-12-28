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
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "clipped_text.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(400, 200))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

                    // Fill the whole canvas with a white background
                    graphics.Clear(Color.White);

                    // Define a rectangular clipping region
                    var clipRect = new Rectangle(50, 50, 300, 100);
                    using (var clipRegion = new Region(clipRect))
                    {
                        // Apply the clipping region
                        graphics.SetClip(clipRegion, CombineMode.Replace);

                        // Fill the clipped area with a light‑blue brush
                        using (var fillBrush = new SolidBrush(Color.LightBlue))
                        {
                            graphics.FillRectangle(fillBrush, 0, 0, bitmap.Width, bitmap.Height);
                        }

                        // Draw some text inside the clipped region
                        using (var textBrush = new SolidBrush(Color.DarkBlue))
                        using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                        {
                            string text = "Hello Aspose.Drawing!";
                            // Measure the text to centre it within the clipping rectangle
                            SizeF textSize = graphics.MeasureString(text, font);
                            float textX = clipRect.X + (clipRect.Width - textSize.Width) / 2f;
                            float textY = clipRect.Y + (clipRect.Height - textSize.Height) / 2f;

                            graphics.DrawString(text, font, textBrush, new PointF(textX, textY));
                        }

                        // Optional: draw the outline of the clipping rectangle for visual reference
                        using (var pen = new Pen(Color.Red, 2))
                        {
                            graphics.DrawRectangle(pen, clipRect);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputFile) && new FileInfo(outputFile).Length > 0)
            {
                Console.WriteLine($"Image successfully saved to: {outputFile}");
                return 0;
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image file.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
