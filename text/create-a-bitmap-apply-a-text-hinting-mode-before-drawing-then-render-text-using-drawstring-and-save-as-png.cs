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
        try
        {
            // Define output file name (relative to the current directory)
            string outputFile = Path.Combine(Environment.CurrentDirectory, "text_hinting_example.png");

            // Create a bitmap with a solid background
            using (Bitmap bitmap = new Bitmap(400, 200))
            {
                // Fill the bitmap with a light gray background
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // Clear the canvas
                    g.Clear(Color.LightGray);

                    // Apply a text rendering hint before drawing any text
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Prepare font and brush
                    using (Font font = new Font(FontFamily.GenericSansSerif, 36, FontStyle.Bold))
                    using (SolidBrush brush = new SolidBrush(Color.DarkBlue))
                    {
                        // Draw the text at a specific location
                        string text = "Aspose.Drawing Text Hinting";
                        PointF location = new PointF(10, 70);
                        g.DrawString(text, font, brush, location);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to: {outputFile}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
