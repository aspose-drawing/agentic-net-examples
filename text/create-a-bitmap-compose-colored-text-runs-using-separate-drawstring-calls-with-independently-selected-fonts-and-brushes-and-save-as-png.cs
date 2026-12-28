using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

class Program
{
    static void Main()
    {
        // Define the output file name in the current working directory.
        string outputFile = Path.Combine(Environment.CurrentDirectory, "colored_text.png");

        // Ensure any previous file is removed to avoid confusion.
        if (File.Exists(outputFile))
        {
            File.Delete(outputFile);
        }

        // Create a bitmap that will hold the composed image.
        // Width: 400px, Height: 200px – sufficient for the sample text.
        using (Bitmap bitmap = new Bitmap(400, 200))
        {
            // Obtain a Graphics object for drawing.
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve text rendering quality.
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Fill the background with a light gray color.
                using (SolidBrush backgroundBrush = new SolidBrush(Color.LightGray))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, bitmap.Width, bitmap.Height);
                }

                // Define three different fonts.
                using (Font font1 = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (Font font2 = new Font("Times New Roman", 20, FontStyle.Italic, GraphicsUnit.Point))
                using (Font font3 = new Font("Courier New", 22, FontStyle.Regular, GraphicsUnit.Point))
                // Define three brushes with distinct colors.
                using (SolidBrush brushRed = new SolidBrush(Color.Red))
                using (SolidBrush brushGreen = new SolidBrush(Color.Green))
                using (SolidBrush brushBlue = new SolidBrush(Color.Blue))
                {
                    // Draw each text run at a different location.
                    graphics.DrawString("Hello", font1, brushRed, new PointF(10, 10));
                    graphics.DrawString("World", font2, brushGreen, new PointF(10, 60));
                    graphics.DrawString("Aspose", font3, brushBlue, new PointF(10, 110));
                }

                // Save the composed bitmap as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
            }
        }

        // Verify that the file was created and report its dimensions.
        try
        {
            using (Bitmap result = new Bitmap(outputFile))
            {
                Console.WriteLine($"Image saved successfully: {outputFile}");
                Console.WriteLine($"Dimensions: {result.Width}x{result.Height} pixels");
            }
        }
        catch (Exception ex)
        {
            // Propagate any error while loading the saved image.
            Console.Error.WriteLine($"Failed to verify the saved image: {ex.Message}");
            throw;
        }
    }
}
