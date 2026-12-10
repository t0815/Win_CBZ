using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Win_CBZ.Img
{
    public class ImageFormatHeader
    {
        public int HeaderSize { get; set; }

        public byte[] HeaderBytes { get; set; }

        public ImageFormatHeader(int headerSize, byte[] headerBytes)
        {
            HeaderSize = headerSize;
            HeaderBytes = headerBytes;
        }
    }
}
