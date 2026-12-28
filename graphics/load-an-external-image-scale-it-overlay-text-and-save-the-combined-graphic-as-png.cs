using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace AsposeDrawingSample
{
    class Program
    {
        static int Main()
        {
            // Define relative file names in the current working directory.
            string inputFile = Path.Combine(Environment.CurrentDirectory, "input.png");
            string outputFile = Path.Combine(Environment.CurrentDirectory, "output.png");

            try
            {
                // -----------------------------------------------------------------
                // Step 1: Create a simple source image programmatically.
                // -----------------------------------------------------------------
                CreateSampleSourceImage(inputFile);

                // -----------------------------------------------------------------
                // Step 2: Load the external image, scale it, overlay text, and save.
                // -----------------------------------------------------------------
                ProcessImage(inputFile, outputFile);

                // Verify that the output file was created successfully.
                if (File.Exists(outputFile) && new FileInfo(outputFile).Length > 0)
                {
                    Console.WriteLine($"Success: Output image saved to \"{outputFile}\"");
                    return 0;
                }
                else
                {
                    Console.Error.WriteLine("Error: Output file was not created or is empty.");
                    return 1;
                }
            }
            catch (Exception ex)
            {
                // Do not swallow exceptions – report them and exit with error.
                Console.Error.WriteLine($"Unhandled exception: {ex.GetType().Name} - {ex.Message}");
                Console.Error.WriteLine(ex.StackTrace);
                return 1;
            }
        }

        /// <summary>
        /// Creates a simple 200x200 PNG image with a light‑blue background
        /// and a dark‑blue ellipse. The image is saved to <paramref name="path"/>.
        /// </summary>
        private static void CreateSampleSourceImage(string path)
        {
            const int width = 200;
            const int height = 200;

            using (var bitmap = new Bitmap(width, height))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background.
                    graphics.Clear(Color.LightBlue);

                    // Draw a centered ellipse.
                    using (var pen = new Pen(Color.DarkBlue, 5))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.DrawEllipse(pen, 10, 10, width - 20, height - 20);
                    }
                }

                // Save as PNG using the standard ImageFormat.
                bitmap.Save(path, ImageFormat.Png);
            }

            Console.WriteLine($"Sample source image created at \"{path}\"");
        }

        /// <summary>
        /// Loads an image from <paramref name="inputPath"/>, scales it to 400x400,
        /// draws semi‑transparent text in the centre, and saves the result as PNG
        /// to <paramref name="outputPath"/>.
        /// </summary>
        private static void ProcessImage(string inputPath, string outputPath)
        {
            // Load the external image.
            using (var original = new Bitmap(inputPath))
            {
                // Define the target size.
                var targetSize = new Size(400, 400);

                // Scale the original image.
                using (var scaled = new Bitmap(original, targetSize))
                {
                    using (var graphics = Graphics.FromImage(scaled))
                    {
                        // High‑quality rendering settings.
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                        // Text to overlay.
                        const string overlayText = "Sample Text";

                        // Choose a font. If the requested family is unavailable, the system will substitute.
                        using (var font = new Font("Arial", 32, FontStyle.Bold, GraphicsUnit.Point))
                        {
                            // Semi‑transparent yellow brush.
                            using (var brush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                            {
                                // Measure the text to centre it.
                                SizeF textSize = graphics.MeasureString(overlayText, font);
                                PointF position = new PointF(
                                    (scaled.Width - textSize.Width) / 2,
                                    (scaled.Height - textSize.Height) / 2);

                                // Draw the text.
                                graphics.DrawString(overlayText, font, brush, position);
                            }
                        }
                    }

                    // Save the combined image as PNG.
                    scaled.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Processed image saved at \"{outputPath}\"");
        }
    }
}
