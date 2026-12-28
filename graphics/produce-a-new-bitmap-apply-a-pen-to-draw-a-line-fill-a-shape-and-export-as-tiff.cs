using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace AsposeDrawingTiffExample
{
    class Program
    {
        static void Main(string[] args)
        {
            const int width = 400;
            const int height = 300;
            string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.tiff");

            try
            {
                // Create a new bitmap with a 24‑bit RGB pixel format.
                using (var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb))
                {
                    // Obtain a Graphics object for drawing.
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        // Optional: clear background to white.
                        graphics.Clear(Color.White);

                        // Create a blue pen with a thickness of 3 pixels.
                        using (var pen = new Pen(Color.Blue, 3))
                        {
                            // Draw a diagonal line across the bitmap.
                            graphics.DrawLine(pen, 10, 10, width - 10, height - 10);
                        }

                        // Create a semi‑transparent red brush.
                        using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                        {
                            // Define a rectangle that leaves a margin around the edges.
                            var rect = new Rectangle(50, 50, width - 100, height - 100);
                            // Fill the rectangle.
                            graphics.FillRectangle(brush, rect);
                        }

                        // Optionally, draw the rectangle border with a different pen.
                        using (var borderPen = new Pen(Color.DarkRed, 2))
                        {
                            var rect = new Rectangle(50, 50, width - 100, height - 100);
                            graphics.DrawRectangle(borderPen, rect);
                        }
                    }

                    // Save the bitmap as a TIFF file using the built‑in ImageFormat.
                    bitmap.Save(outputFile, ImageFormat.Tiff);
                }

                // Verify that the file was created.
                if (File.Exists(outputFile))
                {
                    Console.WriteLine($"TIFF image successfully saved to: {outputFile}");
                }
                else
                {
                    Console.Error.WriteLine("Failed to create the TIFF file – file does not exist after saving.");
                }
            }
            catch (Exception ex)
            {
                // Do not swallow the exception; report it clearly.
                Console.Error.WriteLine("An error occurred while creating or saving the TIFF image:");
                Console.Error.WriteLine(ex.GetType().FullName + ": " + ex.Message);
                Console.Error.WriteLine(ex.StackTrace);
                // Optionally set a non‑zero exit code.
                Environment.ExitCode = 1;
            }
        }
    }
}
