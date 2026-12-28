using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare temporary folder and file paths
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(tempDir);
        string sourcePath = Path.Combine(tempDir, "source.png");
        string outputPath = Path.Combine(tempDir, "scaled_path.png");

        try
        {
            // 1. Create a simple source PNG bitmap (200x200, light gray background)
            using (Bitmap src = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(src))
                {
                    g.Clear(Color.LightGray);
                }
                src.Save(sourcePath, ImageFormat.Png);
            }

            // 2. Load the bitmap we just created
            using (Bitmap bitmap = new Bitmap(sourcePath))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    // 3. Define a rectangle path (50,50)-(150,150)
                    using (GraphicsPath rectPath = new GraphicsPath())
                    {
                        rectPath.AddRectangle(new Rectangle(50, 50, 100, 100));

                        // 4. Apply a local scaling matrix to the path only
                        using (Matrix scale = new Matrix())
                        {
                            // Scale width by 1.5 and height by 0.5, origin stays at (0,0)
                            scale.Scale(1.5f, 0.5f);
                            rectPath.Transform(scale);
                        }

                        // 5. Draw the transformed path onto the bitmap
                        using (Pen pen = new Pen(Color.Red, 3))
                        {
                            g.DrawPath(pen, rectPath);
                        }
                    }
                }

                // 6. Save the modified bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Processing completed. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
