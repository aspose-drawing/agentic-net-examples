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
        const int width = 400;
        const int height = 200;
        const string outputFileName = "output.png";

        try
        {
            // Determine full output path
            string outputPath = Path.Combine(Environment.CurrentDirectory, outputFileName);

            // Create bitmap and draw on it
            using (Bitmap bitmap = new Bitmap(width, height))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.LightYellow);

                // Draw text with custom font and brush
                using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (SolidBrush brush = new SolidBrush(Color.DarkBlue))
                {
                    string text = "Hello Aspose!";
                    graphics.DrawString(text, font, brush, new PointF(20, 70));
                }

                // Save as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            throw;
        }
    }
}
