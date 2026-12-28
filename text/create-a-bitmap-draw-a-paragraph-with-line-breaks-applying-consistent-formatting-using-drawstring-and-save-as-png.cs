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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "paragraph.png");

        // Define bitmap size
        const int width = 800;
        const int height = 600;

        // Sample multi‑line text (using explicit line breaks)
        string paragraph = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.\n" +
                           "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.\n" +
                           "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.\n" +
                           "Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore.";

        // Create bitmap and draw the paragraph
        using (Font font = new Font("Arial", 20, FontStyle.Regular, GraphicsUnit.Point))
        using (SolidBrush textBrush = new SolidBrush(Color.Black))
        using (SolidBrush backgroundBrush = new SolidBrush(Color.White))
        using (Bitmap bitmap = new Bitmap(width, height))
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            // High‑quality text rendering
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            // Fill background
            graphics.FillRectangle(backgroundBrush, new RectangleF(0, 0, width, height));

            // Layout rectangle with padding
            const float padding = 40f;
            RectangleF layoutRect = new RectangleF(padding, padding, width - 2 * padding, height - 2 * padding);

            // Draw the paragraph with word wrapping and line breaks
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Near;
                format.LineAlignment = StringAlignment.Near;
                format.FormatFlags = StringFormatFlags.LineLimit; // Respect rectangle height
                format.Trimming = StringTrimming.Word;
                graphics.DrawString(paragraph, font, textBrush, layoutRect, format);
            }

            // Save as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created and has the expected dimensions
        try
        {
            using (Image resultImage = Image.FromFile(outputPath))
            {
                Console.WriteLine($"Image saved successfully to '{outputPath}'.");
                Console.WriteLine($"Dimensions: {resultImage.Width}x{resultImage.Height} pixels.");
                if (resultImage.Width != width || resultImage.Height != height)
                {
                    Console.WriteLine("Warning: Saved image dimensions differ from expected size.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to verify the saved image: {ex.Message}");
            throw;
        }
    }
}
