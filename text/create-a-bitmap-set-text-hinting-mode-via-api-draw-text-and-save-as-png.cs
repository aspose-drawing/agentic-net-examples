using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputFile = "output.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white.
                    graphics.Clear(Color.White);

                    // Set the text rendering hint (hinting mode).
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Prepare font and brush.
                    using (var font = new Font(FontFamily.GenericSansSerif, 36, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        string text = "Aspose.Drawing Text";
                        // Measure the text to center it.
                        var textSize = graphics.MeasureString(text, font);
                        float x = (width - textSize.Width) / 2f;
                        float y = (height - textSize.Height) / 2f;

                        // Draw the string.
                        graphics.DrawString(text, font, brush, x, y);
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created.
            if (System.IO.File.Exists(outputFile))
            {
                var fileInfo = new System.IO.FileInfo(outputFile);
                Console.WriteLine($"Image successfully saved to '{outputFile}'. Size: {fileInfo.Length} bytes.");
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the output file '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
