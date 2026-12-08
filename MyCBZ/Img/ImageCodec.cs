using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.Versioning;
using SkiaSharp;
using Win_CBZ.Models;
using DrawingImage = System.Drawing.Image;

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

            if (!IsWebP(stream))
            {
                return DrawingImage.FromStream(stream, useEmbeddedColorManagement, validateImageData);
            }

            using var readStream = new MemoryStream();
            stream.CopyTo(readStream);
            readStream.Position = 0;

            using SKBitmap webpBitmap = SKBitmap.Decode(readStream)
                ?? throw new InvalidDataException("Unable to decode WebP image.");
            using SKImage webpImage = SKImage.FromBitmap(webpBitmap);
            using SKData pngData = webpImage.Encode(SKEncodedImageFormat.Png, 100)
                ?? throw new InvalidDataException("Unable to convert WebP image to PNG.");
            using var pngStream = new MemoryStream(pngData.ToArray());
           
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

            using SKBitmap bitmap = SKBitmap.Decode(pngStream)
                ?? throw new InvalidDataException("Unable to convert image to WebP.");
            using SKImage skiaImage = SKImage.FromBitmap(bitmap);
            using SKData webpData = skiaImage.Encode(SKEncodedImageFormat.Webp, 90)
                ?? throw new InvalidDataException("Unable to encode WebP image.");
            byte[] encodedBytes = webpData.ToArray();
            outputStream.Position = 0;
            outputStream.SetLength(0);
            outputStream.Write(encodedBytes, 0, encodedBytes.Length);
        }

        private static bool IsWebP(Stream stream)
        {
            long originalPosition = stream.Position;
            try
            {
                Span<byte> header = stackalloc byte[12];
                int bytesRead = 0;
                while (bytesRead < header.Length)
                {
                    int currentRead = stream.Read(header[bytesRead..]);
                    if (currentRead == 0)
                    {
                        return false;
                    }

                    bytesRead += currentRead;
                }

                return header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' &&
                    header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P';
            }
            finally
            {
                stream.Position = originalPosition;
            }
        }
    }
}
