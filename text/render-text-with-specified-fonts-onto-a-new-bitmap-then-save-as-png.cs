using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputFile = "output.png";

        try
        {
            // Create a new bitmap that will hold the rendered text
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Fill background
                    using (var backgroundBrush = new SolidBrush(Color.LightSteelBlue))
                    {
                        graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                    }

                    // Define the text to draw
                    const string text = "Hello, Aspose.Drawing!";
                    // Create a font (ensure the family exists on the system)
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Measure the text to center it
                        var textSize = graphics.MeasureString(text, font);
                        var textX = (width - textSize.Width) / 2;
                        var textY = (height - textSize.Height) / 2;

                        // Draw the text
                        using (var textBrush = new SolidBrush(Color.DarkSlateGray))
                        {
                            graphics.DrawString(text, font, textBrush, textX, textY);
                        }
                    }
                }

                // Save the bitmap as PNG using the Aspose.Drawing ImageFormat
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (System.IO.File.Exists(outputFile))
            {
                var fileInfo = new System.IO.FileInfo(outputFile);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputFile}' ({fileInfo.Length} bytes).");
                    return 0; // success
                }
                else
                {
                    Console.Error.WriteLine($"Error: The file '{outputFile}' was created but is empty.");
                    return 1;
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: The file '{outputFile}' was not created.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"Exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
