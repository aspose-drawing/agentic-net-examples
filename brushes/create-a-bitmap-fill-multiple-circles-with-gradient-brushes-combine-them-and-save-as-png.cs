using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "circles.png");

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White); // background

                    // First circle – red to yellow gradient
                    var rect1 = new Rectangle(50, 50, 150, 150);
                    using (var brush1 = new LinearGradientBrush(
                        rect1,
                        Color.Red,
                        Color.Yellow,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        graphics.FillEllipse(brush1, rect1);
                    }

                    // Second circle – blue to cyan gradient
                    var rect2 = new Rectangle(200, 50, 150, 150);
                    using (var brush2 = new LinearGradientBrush(
                        rect2,
                        Color.Blue,
                        Color.Cyan,
                        LinearGradientMode.BackwardDiagonal))
                    {
                        graphics.FillEllipse(brush2, rect2);
                    }

                    // Third circle – green to lime gradient, overlapping the others
                    var rect3 = new Rectangle(125, 150, 150, 150);
                    using (var brush3 = new LinearGradientBrush(
                        rect3,
                        Color.Green,
                        Color.Lime,
                        LinearGradientMode.Vertical))
                    {
                        graphics.FillEllipse(brush3, rect3);
                    }
                }

                // Save the composed image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
