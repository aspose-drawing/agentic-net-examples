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
        // Define relative file names
        string bmpFileName = "sample.bmp";
        string gifFileName = "output.gif";

        // Resolve full paths (still relative to the current working directory)
        string bmpPath = Path.GetFullPath(bmpFileName);
        string gifPath = Path.GetFullPath(gifFileName);

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple BMP image that will serve as the input.
            // ------------------------------------------------------------
            using (var bmp = new Bitmap(300, 150))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    // Fill background with a light color
                    g.Clear(Color.LightYellow);
                }

                // Save the BMP image
                bmp.Save(bmpPath, ImageFormat.Bmp);
                Console.WriteLine($"Created BMP image at: {bmpPath}");
            }

            // ------------------------------------------------------------
            // 2. Load the BMP, draw text and a line, then export as GIF.
            // ------------------------------------------------------------
            using (var image = Image.FromFile(bmpPath))
            {
                // Ensure we have a bitmap we can draw onto
                using (var g = Graphics.FromImage(image))
                {
                    // High quality text rendering
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Draw some text
                    using (var textBrush = new SolidBrush(Color.DarkBlue))
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        string text = "Aspose.Drawing Demo";
                        // Measure text to center it
                        SizeF textSize = g.MeasureString(text, font);
                        PointF textPos = new PointF(
                            (image.Width - textSize.Width) / 2,
                            (image.Height - textSize.Height) / 3);
                        g.DrawString(text, font, textBrush, textPos);
                    }

                    // Draw a diagonal line across the image
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        pen.LineJoin = LineJoin.Round;
                        g.DrawLine(pen, new Point(10, 10), new Point(image.Width - 10, image.Height - 10));
                    }
                }

                // Save as GIF
                image.Save(gifPath, ImageFormat.Gif);
                Console.WriteLine($"Saved GIF image at: {gifPath}");
            }

            // ------------------------------------------------------------
            // 3. Verify the output GIF by loading it and reporting its size.
            // ------------------------------------------------------------
            using (var result = Image.FromFile(gifPath))
            {
                Console.WriteLine($"Verification: GIF dimensions = {result.Width}x{result.Height}");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine("An error occurred during processing:");
            Console.Error.WriteLine(ex);
            // Re‑throw to signal failure if desired (optional)
            // throw;
        }
        finally
        {
            // Optional cleanup of temporary files (comment out if you want to keep them)
            // if (File.Exists(bmpPath)) File.Delete(bmpPath);
        }
    }
}
