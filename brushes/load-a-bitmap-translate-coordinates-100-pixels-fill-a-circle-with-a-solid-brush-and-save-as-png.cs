using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define working folder and file names (relative to the temp directory)
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        string inputPath = Path.Combine(workFolder, "input.bmp");
        string outputPath = Path.Combine(workFolder, "output.png");

        try
        {
            // Ensure the working folder exists
            Directory.CreateDirectory(workFolder);

            // ------------------------------------------------------------
            // Step 1: Create a simple source bitmap (300x300, light gray)
            // ------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(300, 300, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    g.Clear(Color.LightGray);
                }

                // Save the source bitmap so we can demonstrate loading it later
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
                Console.WriteLine($"Created source bitmap at: {inputPath}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the bitmap, translate coordinates, draw a circle
            // ------------------------------------------------------------
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Translate the drawing origin by (100, 100) pixels
                    graphics.TranslateTransform(100f, 100f);

                    // Create a solid red brush
                    using (SolidBrush brush = new SolidBrush(Color.Red))
                    {
                        // Fill an ellipse (circle) with width=100, height=100.
                        // Because of the translation, the circle will appear at (100,100) in the original image.
                        graphics.FillEllipse(brush, 0f, 0f, 100f, 100f);
                    }
                }

                // Save the modified image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Modified image saved as PNG at: {outputPath}");
            }

            // ------------------------------------------------------------
            // Step 3: Verify the output file exists and has content
            // ------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                long length = new FileInfo(outputPath).Length;
                if (length > 0)
                {
                    Console.WriteLine($"Output verification succeeded – file size: {length} bytes.");
                }
                else
                {
                    Console.Error.WriteLine("Output verification failed – file is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine("Output verification failed – file does not exist.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} – {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
