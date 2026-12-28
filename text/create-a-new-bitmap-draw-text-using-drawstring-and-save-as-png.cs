using System;
using System.IO;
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
        const string outputFileName = "output.png";

        try
        {
            // Ensure any existing file is removed to avoid false positives.
            if (File.Exists(outputFileName))
                File.Delete(outputFileName);

            // Create a new bitmap with a white background.
            using (var bitmap = new Bitmap(width, height))
            {
                // Draw onto the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Define the font and brush.
                    using (var font = new Font("Arial", 24, FontStyle.Regular, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        // Draw the string at a specific location.
                        graphics.DrawString(
                            "Hello, Aspose.Drawing!",
                            font,
                            brush,
                            new PointF(10f, 70f));
                    }

                    // Save the bitmap as PNG.
                    bitmap.Save(outputFileName, ImageFormat.Png);
                }
            }

            // Verify that the file was created and has content.
            if (!File.Exists(outputFileName))
                throw new FileNotFoundException("The output file was not created.", outputFileName);

            var fileInfo = new FileInfo(outputFileName);
            if (fileInfo.Length == 0)
                throw new InvalidDataException("The output file is empty.");

            Console.WriteLine($"Image successfully saved to '{Path.GetFullPath(outputFileName)}' ({fileInfo.Length} bytes).");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
