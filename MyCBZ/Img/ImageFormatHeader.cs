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

        public List<Tuple<int, byte>> HeaderBytes { get; set; }

        public ImageFormatHeader(int headerSize, Dictionary<int, byte> headerBytes)
        {
            HeaderSize = headerSize;
            HeaderBytes = headerBytes.Select(kvp => Tuple.Create(kvp.Key, kvp.Value)).ToList();
            
        }
    }
}
