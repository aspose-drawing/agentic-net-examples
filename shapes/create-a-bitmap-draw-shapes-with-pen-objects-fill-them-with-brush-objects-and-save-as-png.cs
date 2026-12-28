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
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");

        // Remove any existing file to avoid false positives
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        // Create a bitmap, draw shapes, fill them, and save as PNG
        using (Bitmap bitmap = new Bitmap(400, 300))
        {
            // Set the resolution (optional)
            bitmap.SetResolution(96f, 96f);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear background with white color
                graphics.Clear(Color.White);

                // Draw a blue rectangle border
                using (Pen bluePen = new Pen(Color.Blue, 3))
                {
                    graphics.DrawRectangle(bluePen, new Rectangle(50, 50, 300, 200));
                }

                // Fill an ellipse inside the rectangle with a semi‑transparent red brush
                using (SolidBrush redBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                {
                    graphics.FillEllipse(redBrush, new Rectangle(100, 80, 200, 140));
                }

                // Draw a green diagonal line across the rectangle
                using (Pen greenPen = new Pen(Color.Green, 2))
                {
                    graphics.DrawLine(greenPen, 50, 50, 350, 250);
                }

                // Draw some text using a solid black brush
                using (SolidBrush blackBrush = new SolidBrush(Color.Black))
                using (Font font = new Font("Arial", 16, FontStyle.Bold))
                {
                    graphics.DrawString("Aspose.Drawing Demo", font, blackBrush, new PointF(80, 260));
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created and has content
        if (!File.Exists(outputPath))
        {
            throw new InvalidOperationException($"Failed to create the output file at '{outputPath}'.");
        }

        FileInfo info = new FileInfo(outputPath);
        if (info.Length == 0)
        {
            throw new InvalidOperationException($"The output file '{outputPath}' is empty.");
        }

        Console.WriteLine($"Image successfully created: {outputPath} ({info.Length} bytes)");
    }
}
