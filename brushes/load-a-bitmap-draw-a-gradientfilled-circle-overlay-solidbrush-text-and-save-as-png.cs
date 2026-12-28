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
        const int height = 400;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gradient_circle.png");

        try
        {
            // Create a blank bitmap and obtain a graphics object for drawing
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Define the bounding rectangle for the circle
                var circleRect = new RectangleF(50, 50, 300, 300);

                // Fill the circle with a diagonal linear gradient
                using (var gradientBrush = new LinearGradientBrush(
                    circleRect,
                    Color.LightBlue,
                    Color.DarkBlue,
                    LinearGradientMode.ForwardDiagonal))
                {
                    graphics.FillEllipse(gradientBrush, circleRect);
                }

                // Draw a thin black outline around the circle
                using (var outlinePen = new Pen(Color.Black, 2))
                {
                    graphics.DrawEllipse(outlinePen, circleRect);
                }

                // Overlay text centered on the image
                const string overlayText = "Aspose.Drawing";
                using (var textBrush = new SolidBrush(Color.Black))
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                {
                    var format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    graphics.DrawString(
                        overlayText,
                        font,
                        textBrush,
                        new RectangleF(0, 0, width, height),
                        format);
                }

                // Save the resulting image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
