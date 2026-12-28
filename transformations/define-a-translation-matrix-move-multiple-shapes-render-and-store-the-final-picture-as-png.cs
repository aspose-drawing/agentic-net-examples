using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "translated_shapes.png");

        try
        {
            // 1. Create a source bitmap that will be used as an input image.
            using (Bitmap sourceBitmap = new Bitmap(80, 80))
            {
                using (Graphics srcGraphics = Graphics.FromImage(sourceBitmap))
                {
                    srcGraphics.Clear(Color.White);
                    using (SolidBrush redBrush = new SolidBrush(Color.Red))
                    {
                        srcGraphics.FillEllipse(redBrush, 0, 0, 80, 80);
                    }
                }

                // 2. Create the destination canvas where everything will be drawn.
                using (Bitmap canvas = new Bitmap(400, 300))
                {
                    using (Graphics g = Graphics.FromImage(canvas))
                    {
                        // Fill background
                        g.Clear(Color.LightGray);

                        // 3. Draw shapes without any transformation (baseline).
                        using (Pen blackPen = new Pen(Color.Black, 2))
                        using (SolidBrush blueBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                        {
                            // Rectangle
                            g.DrawRectangle(blackPen, 20, 20, 100, 60);
                            g.FillRectangle(blueBrush, 20, 20, 100, 60);

                            // Ellipse
                            g.DrawEllipse(blackPen, 150, 20, 80, 80);
                            g.FillEllipse(blueBrush, 150, 20, 80, 80);
                        }

                        // 4. Define a translation matrix and apply it to the graphics object.
                        using (Matrix translation = new Matrix())
                        {
                            translation.Translate(120f, 100f); // move 120px right, 100px down
                            g.MultiplyTransform(translation, MatrixOrder.Append);
                        }

                        // 5. Draw the same shapes again – they will appear translated.
                        using (Pen greenPen = new Pen(Color.Green, 2))
                        using (SolidBrush orangeBrush = new SolidBrush(Color.FromArgb(128, Color.Orange)))
                        {
                            // Rectangle (translated)
                            g.DrawRectangle(greenPen, 20, 20, 100, 60);
                            g.FillRectangle(orangeBrush, 20, 20, 100, 60);

                            // Ellipse (translated)
                            g.DrawEllipse(greenPen, 150, 20, 80, 80);
                            g.FillEllipse(orangeBrush, 150, 20, 80, 80);
                        }

                        // 6. Draw the source bitmap onto the canvas using the same transformed graphics context.
                        g.DrawImage(sourceBitmap, new Rectangle(250, 150, sourceBitmap.Width, sourceBitmap.Height));
                    }

                    // 7. Save the final image as PNG.
                    canvas.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors clearly.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            throw;
        }
    }
}
