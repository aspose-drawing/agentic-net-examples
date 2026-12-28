using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names relative to the current directory
        string inputPath = Path.Combine(Environment.CurrentDirectory, "sample_input.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it locally.
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill the background with a light gray color.
                    g.Clear(Color.LightGray);
                }

                // Save the bitmap as BMP (any format works for the load step).
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // ------------------------------------------------------------
            // Step 2: Load the bitmap we just created.
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // --------------------------------------------------------
                    // Polygon 1: A filled triangle with a solid blue outline.
                    // --------------------------------------------------------
                    Point[] triangle = new Point[]
                    {
                        new Point(50, 150),
                        new Point(150, 150),
                        new Point(100, 50)
                    };

                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawPolygon(pen, triangle);
                    }

                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Yellow))) // semi‑transparent yellow
                    {
                        graphics.FillPolygon(brush, triangle);
                    }

                    // --------------------------------------------------------
                    // Polygon 2: A filled quadrilateral with a dashed red outline.
                    // --------------------------------------------------------
                    Point[] quad = new Point[]
                    {
                        new Point(20, 20),
                        new Point(180, 20),
                        new Point(180, 180),
                        new Point(20, 180)
                    };

                    using (var pen = new Pen(Color.Red, 2))
                    {
                        pen.DashStyle = DashStyle.Dash;
                        graphics.DrawPolygon(pen, quad);
                    }

                    using (var brush = new SolidBrush(Color.FromArgb(64, Color.Green))) // very transparent green
                    {
                        graphics.FillPolygon(brush, quad);
                    }
                }

                // ------------------------------------------------------------
                // Step 3: Save the modified image as PNG.
                // ------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 4: Verify that the output file was created successfully.
            // ------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                Console.WriteLine($"Output PNG created successfully: {outputPath}");
                Console.WriteLine($"File size: {info.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any errors and exit with a non‑zero code.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
        finally
        {
            // Clean up the temporary input file (optional).
            try
            {
                if (File.Exists(inputPath))
                {
                    File.Delete(inputPath);
                }
            }
            catch
            {
                // Ignored – not critical for the demo.
            }
        }
    }
}
