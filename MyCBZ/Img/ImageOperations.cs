using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Win_CBZ.Models;
using System.Runtime.Versioning;

namespace Win_CBZ.Img
{
    [SupportedOSPlatform("windows")]
    internal class ImageOperations
    {

        public static void ConvertImage(Stream source, Stream outputStream, PageImageFormat targetFormat)
        {
            Image sourceImage = ImageCodec.LoadImage(source);

            ImageCodec.SaveImage(sourceImage, outputStream, targetFormat.Format);
            sourceImage.Dispose();
        }

        /// <summary>
        /// Resize the image to the specified width and height.
        /// Using PageImageFormat to define the target width and height.
        /// </summary>
        /// <param name="source">The inout stream of the image to resize.</param>
        /// <param name="OutputStream">The output stream to save the resized image to.</param>
        /// <param name="interpolation">The interpolation mode to use.</param>
        /// <param name="width">The width to resize to.</param>
        /// <param name="height">The height to resize to.</param>
        /// <returns>The resized image.</returns>
        public static void ResizeImage(ref Stream source, ref Stream OutputStream, PageImageFormat targetFormat, InterpolationMode interpolation)
        {
            Image sourceImage = ImageCodec.LoadImage(source);
            var destRect = new Rectangle(0, 0, targetFormat.W, targetFormat.H);
            var destImage = new Bitmap(targetFormat.W, targetFormat.H);

            destImage.SetResolution(sourceImage.HorizontalResolution, sourceImage.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = interpolation;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(sourceImage, destRect, 0, 0, sourceImage.Width, sourceImage.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            ImageCodec.SaveImage(destImage, OutputStream, targetFormat.Format);
            destImage.Dispose();

            sourceImage.Dispose();
        }

        /// <summary>
        /// Resize the image to the specified width and height.
        /// </summary>
        /// <param name="image">The image to resize.</param>
        /// <param name="bounds">The width and height to resize to.</param>
        /// <param name="backgroundColor">The background color to use for transparent areas</param>
        /// <param name="interpolation">The interpolation mode to apply</param>
        /// <returns>void</returns>
        public static void ResizeImage(ref Image source, Size bounds, Color backgroundColor, InterpolationMode interpolation, CompositingMode compositingMode = CompositingMode.SourceCopy)
        {
            
            var destRect = new Rectangle(0, 0, bounds.Width, bounds.Height);
            var destImage = new Bitmap(bounds.Width, bounds.Height);

            destImage.SetResolution(source.HorizontalResolution, source.VerticalResolution);
            //destImage.MakeTransparent(backgroundColor);
            
            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.Clear(backgroundColor);
                graphics.CompositingMode = compositingMode;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = interpolation;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                
                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.FillRectangle(new SolidBrush(backgroundColor), new Rectangle(0, 0, bounds.Width, bounds.Height));
                    graphics.DrawImage(source, destRect, 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            source = Image.FromHbitmap(destImage.GetHbitmap());

            destImage.Dispose();
        }

        /// <summary>
        /// Resize the image to the specified width and height.
        /// </summary>
        /// <param name="image">The image to resize.</param>
        /// <param name="width">The width to resize to.</param>
        /// <param name="height">The height to resize to.</param>
        /// <returns>The resized image.</returns>
        public static void RotateImage(ref Stream source, ref Stream OutputStream, PageImageFormat targetFormat, int rotation)
        {
            Image sourceImage = ImageCodec.LoadImage(source);

            if (rotation == 90)
            {
                sourceImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
            }
            else if (rotation == 180)
            {
                sourceImage.RotateFlip(RotateFlipType.Rotate180FlipNone);
            }
            else if (rotation == 270)
            {
                sourceImage.RotateFlip(RotateFlipType.Rotate270FlipNone);
            }
            else if (rotation == 360)
            {
                
            }

            ImageCodec.SaveImage(sourceImage, OutputStream, targetFormat.Format);
            sourceImage.Dispose();
        }

        public static void CutImage(ref Stream source, ref Stream OutputStream, PageImageFormat targetFormat, InterpolationMode interpolation)
        {
            var destRect = new Rectangle(0, 0, targetFormat.W, targetFormat.H);
            var destImage = new Bitmap(targetFormat.W, targetFormat.H);
            Image sourceImage = ImageCodec.LoadImage(source);

            destImage.SetResolution(sourceImage.HorizontalResolution, sourceImage.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = interpolation;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(sourceImage, destRect, targetFormat.X, targetFormat.Y, targetFormat.W, targetFormat.H, GraphicsUnit.Pixel, wrapMode);
                }
            }

            ImageCodec.SaveImage(destImage, OutputStream, targetFormat.Format);
            destImage.Dispose();

            sourceImage.Dispose();
        }

        public static int DetectSplitAtColor(ref Stream source, PageImageFormat imageInfo, Color splitColor, int tolerance, int minMatchPercentage)
        {
            int gap = imageInfo.W * 2 / 100; // 5% of the image width

            int startX = imageInfo.W / 2 - gap; // Adjust the range as needed
            int endX = imageInfo.W / 2 + gap; // Adjust the range as needed

            if (startX < 0) startX = 0;
            if (endX > imageInfo.W) endX = imageInfo.W;

            Dictionary<int, int> colorMatchCounts = new Dictionary<int, int>();

            using MemoryStream workingCopy = new MemoryStream();
            source.CopyTo(workingCopy);

            using Image sourceImage = ImageCodec.LoadImage(workingCopy);

            int splitAt = -1;
            for (int x = startX; x < endX; x++)
            {
                for (int y = 0; y < sourceImage.Height; y++)
                {
                    Color pixelColor = ((Bitmap)sourceImage).GetPixel(x, y);
                    if (IsColorMatch(pixelColor, splitColor, tolerance))
                    {
                        if (!colorMatchCounts.ContainsKey(x))
                        {
                            colorMatchCounts[x] = 0;
                        }
                        colorMatchCounts[x]++;
                    }
                }
            }

            int maxCounts = 0;

            Dictionary<int, int> preFiltered = colorMatchCounts.Where(x => x.Value >= sourceImage.Height * minMatchPercentage / 100).ToDictionary<int, int>();

            int matchStartKey = 0;
            int matchEndKey = 0;
            foreach (var kvp in preFiltered)
            {
                if (maxCounts < kvp.Value)
                {
                    splitAt = kvp.Key;
                    maxCounts = kvp.Value;
                    matchStartKey = kvp.Key;
                }

                if (maxCounts > kvp.Value && maxCounts > 0)
                {
                    matchEndKey = kvp.Key;
                }
            }

            if (matchStartKey > 0 && matchEndKey > matchStartKey)
            {
                splitAt = ((matchEndKey - matchStartKey) / 2) + matchStartKey;
            }

            return splitAt;
        }

        private static bool IsColorMatch(Color color1, Color color2, int tolerance)
        {
            return Math.Abs(color1.R - color2.R) <= tolerance &&
                   Math.Abs(color1.G - color2.G) <= tolerance &&
                   Math.Abs(color1.B - color2.B) <= tolerance;
        }

    }
}
