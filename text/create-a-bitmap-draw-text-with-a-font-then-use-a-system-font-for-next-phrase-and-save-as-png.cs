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
        // Define output file path (relative to the current working directory)
        string outputFile = Path.Combine(Environment.CurrentDirectory, "sample_text.png");

        // Ensure any previous file is removed to avoid confusion
        if (File.Exists(outputFile))
        {
            try
            {
                File.Delete(outputFile);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to delete existing file '{outputFile}': {ex.Message}");
                return;
            }
        }

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(400, 200, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality text rendering
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Clear background
                    graphics.Clear(Color.White);

                    // First phrase using a custom font (Arial)
                    using (var font1 = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush1 = new SolidBrush(Color.DarkBlue))
                    {
                        string text1 = "Hello, Aspose.Drawing!";
                        graphics.DrawString(text1, font1, brush1, new PointF(10, 30));
                    }

                    // Second phrase using a different system font (Times New Roman)
                    using (var font2 = new Font("Times New Roman", 20, FontStyle.Italic, GraphicsUnit.Point))
                    using (var brush2 = new SolidBrush(Color.DarkRed))
                    {
                        string text2 = "System font example.";
                        graphics.DrawString(text2, font2, brush2, new PointF(10, 80));
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            // Verify that the file was created and has content
            if (File.Exists(outputFile) && new FileInfo(outputFile).Length > 0)
            {
                Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            }
            else
            {
                Console.Error.WriteLine("Image file was not created or is empty.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
        }
    }
}
