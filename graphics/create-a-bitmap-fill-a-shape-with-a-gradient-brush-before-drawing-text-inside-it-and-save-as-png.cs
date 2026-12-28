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
        string outputFile = Path.Combine(Environment.CurrentDirectory, "gradient_text.png");

        try
        {
            // Create a bitmap of desired size
            using (Bitmap bitmap = new Bitmap(400, 200))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Define the rectangle that will hold the gradient fill and the text
                    RectangleF rect = new RectangleF(0, 0, bitmap.Width, bitmap.Height);

                    // Create a horizontal linear gradient brush and fill the rectangle
                    using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                        rect,
                        Color.LightBlue,
                        Color.SlateBlue,
                        LinearGradientMode.Horizontal))
                    {
                        graphics.FillRectangle(gradientBrush, rect);
                    }

                    // Prepare text drawing resources
                    string text = "Hello Aspose.Drawing!";
                    using (Font font = new Font("Arial", 24, FontStyle.Bold))
                    using (SolidBrush textBrush = new SolidBrush(Color.White))
                    using (StringFormat format = new StringFormat())
                    {
                        format.Alignment = StringAlignment.Center;      // Horizontal centering
                        format.LineAlignment = StringAlignment.Center; // Vertical centering

                        // Draw the text inside the same rectangle
                        graphics.DrawString(text, font, textBrush, rect, format);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
        }
    }
}
