using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define file paths in a safe temporary directory
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workDir);

        string jpegPath = Path.Combine(workDir, "sample_input.jpg");
        string pngPath  = Path.Combine(workDir, "sample_output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple JPEG image to act as the input file
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with a light colour
                    g.Clear(Color.LightBlue);
                }

                // Save as JPEG
                sourceBitmap.Save(jpegPath, ImageFormat.Jpeg);
                Console.WriteLine($"Created sample JPEG at: {jpegPath}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the JPEG, draw a line, and save as PNG
            // ------------------------------------------------------------
            using (Image loadedImage = Image.FromFile(jpegPath))
            {
                // Ensure we have a writable bitmap (Image.FromFile may return a non‑bitmap)
                using (var bitmap = new Bitmap(loadedImage))
                {
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        // Create a red pen with a thickness of 5 pixels
                        using (Pen redPen = new Pen(Color.Red, 5))
                        {
                            // Draw a diagonal line from top‑left to bottom‑right
                            graphics.DrawLine(redPen, 10, 10, bitmap.Width - 10, bitmap.Height - 10);
                        }
                    }

                    // Save the edited bitmap as PNG
                    bitmap.Save(pngPath, ImageFormat.Png);
                    Console.WriteLine($"Edited image saved as PNG at: {pngPath}");
                }
            }

            // ------------------------------------------------------------
            // Step 3: Verify the output file exists and report its size
            // ------------------------------------------------------------
            if (File.Exists(pngPath))
            {
                long fileSize = new FileInfo(pngPath).Length;
                Console.WriteLine($"PNG file verified. Size: {fileSize} bytes.");
            }
            else
            {
                Console.Error.WriteLine("Error: PNG file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Optional cleanup – comment out if you want to inspect the files
            // try { if (File.Exists(jpegPath)) File.Delete(jpegPath); } catch { }
            // try { if (File.Exists(pngPath))  File.Delete(pngPath);  } catch { }
        }
    }
}
