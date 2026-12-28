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
        const string outputFileName = "sample_output.tiff";

        try
        {
            // Create a new bitmap with a white background
            using (var bitmap = new Bitmap(400, 200))
            {
                // Ensure the bitmap has a known pixel format
                bitmap.SetResolution(96, 96);

                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Fill background
                    using (var backgroundBrush = new SolidBrush(Color.White))
                    {
                        graphics.FillRectangle(backgroundBrush, 0, 0, bitmap.Width, bitmap.Height);
                    }

                    // Draw a blue line across the bitmap
                    using (var pen = Pens.Blue) // Pens.Blue returns a shared Pen; no need to dispose
                    {
                        graphics.DrawLine(pen, 20, 20, bitmap.Width - 20, bitmap.Height - 20);
                    }

                    // Render some text
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var textBrush = Brushes.Blue) // Brushes.Blue returns a shared Brush; no need to dispose
                    {
                        string text = "Hello Aspose.Drawing!";
                        // Measure the text to center it
                        SizeF textSize = graphics.MeasureString(text, font);
                        PointF textLocation = new PointF(
                            (bitmap.Width - textSize.Width) / 2,
                            (bitmap.Height - textSize.Height) / 2);

                        graphics.DrawString(text, font, textBrush, textLocation);
                    }
                }

                // Save the bitmap as a TIFF file
                bitmap.Save(outputFileName, ImageFormat.Tiff);
            }

            // Verify that the file was created
            if (File.Exists(outputFileName))
            {
                FileInfo info = new FileInfo(outputFileName);
                Console.WriteLine($"TIFF image successfully saved to '{outputFileName}'.");
                Console.WriteLine($"File size: {info.Length} bytes.");
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the TIFF file '{outputFileName}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine("An error occurred while creating the TIFF image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
