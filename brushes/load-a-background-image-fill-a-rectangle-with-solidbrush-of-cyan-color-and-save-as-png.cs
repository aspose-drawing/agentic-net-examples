using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Relative file names (no absolute paths)
        const string backgroundFile = "background.png";
        const string resultFile = "result.png";

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple background image locally
            // -------------------------------------------------
            const int bgWidth = 200;
            const int bgHeight = 200;

            using (var backgroundBitmap = new Bitmap(bgWidth, bgHeight))
            {
                // Fill the whole bitmap with a light gray color
                using (var g = Graphics.FromImage(backgroundBitmap))
                {
                    g.Clear(Color.LightGray);
                }

                // Save the background image as PNG
                backgroundBitmap.Save(backgroundFile, ImageFormat.Png);
            }

            // -------------------------------------------------
            // Step 2: Load the background image
            // -------------------------------------------------
            if (!File.Exists(backgroundFile))
                throw new FileNotFoundException($"Background file '{backgroundFile}' was not created.");

            using (var image = Image.FromFile(backgroundFile))
            {
                // -------------------------------------------------
                // Step 3: Fill a rectangle with a cyan SolidBrush
                // -------------------------------------------------
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define the rectangle area to fill
                    var rect = new Rectangle(50, 50, 100, 100);

                    // Create a cyan brush
                    using (var cyanBrush = new SolidBrush(Color.Cyan))
                    {
                        graphics.FillRectangle(cyanBrush, rect);
                    }
                }

                // -------------------------------------------------
                // Step 4: Save the modified image as PNG
                // -------------------------------------------------
                image.Save(resultFile, ImageFormat.Png);
            }

            Console.WriteLine($"Successfully created '{resultFile}'.");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
