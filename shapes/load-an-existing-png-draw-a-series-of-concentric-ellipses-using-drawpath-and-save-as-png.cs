using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputFile = "input.png";
        const string outputFile = "output.png";

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple source PNG image locally
            // -------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var sourceBitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    g.Clear(Color.LightGray);

                    // Draw a simple rectangle for visual reference
                    using (var rectPen = new Pen(Color.DarkGray, 2))
                    {
                        g.DrawRectangle(rectPen, 10, 10, width - 20, height - 20);
                    }
                }

                // Save the source image as PNG
                sourceBitmap.Save(inputFile, ImageFormat.Png);
                Console.WriteLine($"Created source image: {Path.GetFullPath(inputFile)}");
            }

            // -------------------------------------------------
            // Step 2: Load the PNG, draw concentric ellipses
            // -------------------------------------------------
            if (!File.Exists(inputFile))
                throw new FileNotFoundException("Input image was not created.", inputFile);

            using (var bitmap = (Bitmap)Image.FromFile(inputFile))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Build a path containing several concentric ellipses
                    using (var path = new GraphicsPath())
                    {
                        int ellipseCount = 5;
                        int insetStep = 10;

                        for (int i = 0; i < ellipseCount; i++)
                        {
                            int inset = i * insetStep;
                            var rect = new Rectangle(
                                inset,
                                inset,
                                bitmap.Width - 2 * inset,
                                bitmap.Height - 2 * inset);

                            // Ensure the rectangle is still valid
                            if (rect.Width > 0 && rect.Height > 0)
                            {
                                path.AddEllipse(rect);
                            }
                        }

                        // Draw the path using a blue pen
                        using (var pen = Pens.Blue)
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // -------------------------------------------------
                // Step 3: Save the modified image as PNG
                // -------------------------------------------------
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Saved output image with ellipses: {Path.GetFullPath(outputFile)}");
            }

            // -------------------------------------------------
            // Verification
            // -------------------------------------------------
            if (File.Exists(outputFile))
            {
                Console.WriteLine("Operation completed successfully. Output file is ready for use.");
            }
            else
            {
                Console.Error.WriteLine("Unexpected error: output file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
