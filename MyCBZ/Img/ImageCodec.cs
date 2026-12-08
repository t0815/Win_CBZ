using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.Versioning;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using Win_CBZ.Models;
using DrawingImage = System.Drawing.Image;
using SharpImage = SixLabors.ImageSharp.Image;

namespace Win_CBZ.Img
{
    [SupportedOSPlatform("windows")]
    internal static class ImageCodec
    {
        public static DrawingImage LoadImage(Stream stream, bool useEmbeddedColorManagement = false, bool validateImageData = true)
        {
            if (!stream.CanSeek)
            {
                using var bufferedStream = new MemoryStream();
                stream.CopyTo(bufferedStream);
                bufferedStream.Position = 0;
                using DrawingImage bufferedImage = LoadImage(bufferedStream, useEmbeddedColorManagement, validateImageData);
                return new Bitmap(bufferedImage);
            } else
            {
                stream.Position = 0;
            }

            if (!Webp.IsWebP(stream, true))
            {
                return DrawingImage.FromStream(stream, useEmbeddedColorManagement, validateImageData);
            }

            using SharpImage webpImage = SharpImage.Load(stream);
            using var pngStream = new MemoryStream();
            webpImage.Save(pngStream, new PngEncoder());
            pngStream.Position = 0;

            using DrawingImage decodedImage = DrawingImage.FromStream(pngStream, useEmbeddedColorManagement, validateImageData);
            return new Bitmap(decodedImage);
        }

        public static void SaveImage(DrawingImage image, Stream outputStream, ImageFormat format)
        {
            if (!PageImageFormat.IsWebP(format))
            {
                image.Save(outputStream, format);
                return;
            }

            using var pngStream = new MemoryStream();
            image.Save(pngStream, ImageFormat.Png);
            pngStream.Position = 0;

            using SharpImage decodedImage = SharpImage.Load(pngStream);
            outputStream.Position = 0;
            outputStream.SetLength(0);
            decodedImage.Save(outputStream, new WebpEncoder());
        }
    }
}
