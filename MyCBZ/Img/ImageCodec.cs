using System;
using System.Collections.Generic;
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

        public const string WebP_MIME_TYPE = "image/webp";

        private static Dictionary<string, ImageFormatHeader> GetHeaders()
        {
            return new Dictionary<string, ImageFormatHeader>()
            {
              { WebP_MIME_TYPE, new ImageFormatHeader(12, new Dictionary<int, byte> { 
                  {0, (byte)'R' },
                  {1, (byte)'I' },
                  {2, (byte)'F' },
                  {3, (byte)'F' },
                  {8, (byte)'W' },
                  {9, (byte)'E' },
                  {10, (byte)'B' },
                  {11, (byte)'P' } 
              }) }
            };
        }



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

            // Handle new Image formats (like WebP) that are not natively supported by System.Drawing.Image

            if (IsImageType(stream, WebP_MIME_TYPE))
            {
                // SkiaSharp closes and frees the stream after decoding, so we need to copy it to a new MemoryStream first.
                using var readStream = new MemoryStream();
                stream.CopyTo(readStream);
                readStream.Position = 0;

                using SKBitmap webpBitmap = SKBitmap.Decode(readStream)
                    ?? throw new InvalidDataException(Properties.Lang.Strings.ErrorWebpDecode);
                using SKImage webpImage = SKImage.FromBitmap(webpBitmap);
                using SKData pngData = webpImage.Encode(SKEncodedImageFormat.Png, 100)
                    ?? throw new InvalidDataException(Properties.Lang.Strings.ErrorWebpToPng);
                using var pngStream = new MemoryStream(pngData.ToArray());

                using DrawingImage decodedImage = DrawingImage.FromStream(pngStream, useEmbeddedColorManagement, validateImageData);
                
                return new Bitmap(decodedImage);
            }

            return DrawingImage.FromStream(stream, useEmbeddedColorManagement, validateImageData);         
        }

        public static void SaveImage(DrawingImage image, Stream outputStream, ImageFormat format)
        {
            if (PageImageFormat.IsWebP(format))
            {
                using var pngStream = new MemoryStream();
                image.Save(pngStream, ImageFormat.Png);
                pngStream.Position = 0;

                using SKBitmap bitmap = SKBitmap.Decode(pngStream)
                    ?? throw new InvalidDataException(Properties.Lang.Strings.ErrorImageToWebp);
                using SKImage skiaImage = SKImage.FromBitmap(bitmap);
                using SKData webpData = skiaImage.Encode(SKEncodedImageFormat.Webp, 90)
                    ?? throw new InvalidDataException(Properties.Lang.Strings.ErrorWebpEncode);
                byte[] encodedBytes = webpData.ToArray();
                outputStream.Position = 0;
                outputStream.SetLength(0);
                outputStream.Write(encodedBytes, 0, encodedBytes.Length);            
                
            } else
            {
                image.Save(outputStream, format);
            }           
        }

        private static bool IsImageType(Stream stream, string format)
        {
            long originalPosition = stream.Position;
            Dictionary<string, ImageFormatHeader> headers = GetHeaders();

            try
            {
                ImageFormatHeader headerFormat = headers[format];

                if (headerFormat == null)
                {
                    throw new ArgumentException(string.Format(Properties.Lang.Strings.ErrorImageFormatNotSupported, format));
                }

                if (headerFormat.HeaderSize > stream.Length)
                {
                    return false;
                }

                if (stream.Length < headerFormat.HeaderSize)
                {
                    return false;
                }

                if (stream.Length - stream.Position < headerFormat.HeaderSize)
                {
                    return false;
                }

                Span<byte> header = stackalloc byte[headerFormat.HeaderSize];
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

                for (int i = 0; i < headerFormat.HeaderBytes.Count; i++)
                {
                    if (header[headerFormat.HeaderBytes[i].Item1] != headerFormat.HeaderBytes[i].Item2)
                    {
                        return false;
                    }
                }

                return bytesRead == headerFormat.HeaderSize;
            }
            catch (KeyNotFoundException)
            {
                throw new ArgumentException(string.Format(Properties.Lang.Strings.ErrorFormatNotSupported, format));
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                stream.Position = originalPosition;
            }
        }
    }
}
