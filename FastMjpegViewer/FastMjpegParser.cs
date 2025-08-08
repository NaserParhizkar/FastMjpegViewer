using Avalonia.Media.Imaging;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastMjpegViewer
{
    public class FastMjpegParser
    {
        private readonly Stream _stream;
        private readonly byte[] _buffer = new byte[1024 * 1024]; // 1MB buffer

        public FastMjpegParser(Stream stream)
        {
            _stream = stream;
        }

        public IEnumerable<byte[]> ReadFrames()
        {
            int bytesRead = 0;
            int frameStart = -1;

            while (true)
            {
                int read = _stream.Read(_buffer, bytesRead, _buffer.Length - bytesRead);
                if (read <= 0) yield break;

                bytesRead += read;

                for (int i = 0; i < bytesRead - 1; i++)
                {
                    if (_buffer[i] == 0xFF && _buffer[i + 1] == 0xD8) // JPEG start
                    {
                        frameStart = i;
                    }
                    else if (_buffer[i] == 0xFF && _buffer[i + 1] == 0xD9 && frameStart != -1) // JPEG end
                    {
                        int frameEnd = i + 2;
                        int frameLength = frameEnd - frameStart;

                        var frame = new byte[frameLength];
                        System.Buffer.BlockCopy(_buffer, frameStart, frame, 0, frameLength);

                        // Shift remaining bytes to start
                        int remaining = bytesRead - frameEnd;
                        System.Buffer.BlockCopy(_buffer, frameEnd, _buffer, 0, remaining);
                        bytesRead = remaining;
                        frameStart = -1;

                        yield return frame;
                        break;
                    }
                }
            }
        }
    }
}