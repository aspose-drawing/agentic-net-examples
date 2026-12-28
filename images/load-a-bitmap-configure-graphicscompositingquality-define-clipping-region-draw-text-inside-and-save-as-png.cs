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
            // Prepare working directories
            string workDir = Path.Combine(Directory.GetCurrentDirectory(), "work");
            Directory.CreateDirectory(workDir);

            // Paths for the source and result images (relative, no absolute paths)
            string sourcePath = Path.Combine(workDir, "source.bmp");
            string resultPath = Path.Combine(workDir, "result.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap (filled with LightGray)
            // -----------------------------------------------------------------
            const int srcWidth = 300;
            const int srcHeight = 150;

            using (var sourceBitmap = new Bitmap(srcWidth, srcHeight))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightGray);
                }

                // Save the source bitmap so we can demonstrate loading it later
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap from the file we just created
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(sourcePath))
            {
                // -----------------------------------------------------------------
                // Step 3: Obtain a Graphics object for drawing onto the bitmap
                // -----------------------------------------------------------------
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Set high-quality compositing
                    graphics.CompositingQuality = CompositingQuality.HighQuality;

                    // Define a clipping region (a rectangle in the centre of the image)
                    Rectangle clipRect = new Rectangle(50, 30, 200, 80);
                    using (Region clipRegion = new Region(clipRect))
                    {
                        graphics.SetClip(clipRegion, CombineMode.Replace);

                        // Prepare text drawing resources
                        string text = "Hello Aspose!";
                        using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (SolidBrush brush = new SolidBrush(Color.DarkBlue))
                        {
                            // Measure the text to center it within the clipping rectangle
                            SizeF textSize = graphics.MeasureString(text, font);
                            float textX = clipRect.X + (clipRect.Width - textSize.Width) / 2f;
                            float textY = clipRect.Y + (clipRect.Height - textSize.Height) / 2f;

                            // Draw the text
                            graphics.DrawString(text, font, brush, textX, textY, StringFormat.GenericDefault);
                        }
                    }

                    // Optional: draw the clipping rectangle border for visual reference
                    using (Pen borderPen = new Pen(Color.Red, 2))
                    {
                        graphics.DrawRectangle(borderPen, clipRect);
                    }
                }

                // -----------------------------------------------------------------
                // Step 4: Save the modified bitmap as PNG
                // -----------------------------------------------------------------
                bitmap.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image processing completed successfully.");
            Console.WriteLine($"Source bitmap: {sourcePath}");
            Console.WriteLine($"Result bitmap: {resultPath}");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them and exit with a non‑zero code
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            return 1; // failure
        }
    }
}
