using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace FastMjpegViewer
{
    public class CameraStreamer
    {
        private readonly Image _imageControl;

        public CameraStreamer(Image imageControl)
        {
            _imageControl = imageControl;
        }

        public async Task StartStreamingAsync()
        {
            var psi = new ProcessStartInfo
            {
                FileName = "libcamera-vid",
                Arguments = "--width 640 --height 480 -t 0 --nopreview -o - --codec mjpeg",
                //Arguments = "--width 1296 --height 972 -t 0 -o - --codec mjpeg",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var process = new Process { StartInfo = psi };
            process.Start();

            var stream = process.StandardOutput.BaseStream;

            await Task.Run(async () =>
            {
                var parser = new FastMjpegParser(stream);

                foreach (var frameBytes in parser.ReadFrames())
                {
                    using var ms = new MemoryStream(frameBytes);
                    var bitmap = new Bitmap(ms);

                    Dispatcher.UIThread.Post(() =>
                    {
                        _imageControl.Source = bitmap;
                    });
                    await Task.Delay(10);
                }
            });
        }
    }
}