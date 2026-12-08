using SharpCompress.Compressors.Xz;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Win_CBZ.Img
{
    internal class Webp
    {
        public void Encode(Stream source, ref Stream destination, int w, int h)
        {
            int stride = w;

            byte[] pixels = new byte[w * h];

            for (int x = 1; x < w + 1; x++)
            {
                for (int y = 1; y < h + 1; y++)
                {
                    pixels[x * h + y] = (byte)source.ReadByte();
                }
            }

            // Define the image palette
            BitmapPalette myPalette = BitmapPalettes.WebPalette;


            BitmapSource image = BitmapSource.Create(
                w,
                h,
                96,
                96,
                PixelFormats.Bgr24,
                myPalette,
                pixels,
                stride);

           

        }


        public void Decode(Stream source, ref Stream destination)
        {
            
            if (!IsWebP(source, false))
            {
                throw new InvalidDataException("The provided stream is not a valid WebP image.");
            }


        }

        public static bool IsWebP(Stream stream, bool resetPosition)
        {
            if (!stream.CanSeek)
            {
                return false;
            }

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
                if (resetPosition)
                {
                    stream.Position = originalPosition;
                }
            }
        }
    }
}
