using Avalonia.Controls;

namespace FastMjpegViewer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var streamer = new CameraStreamer(CameraImage);
            streamer.StartStreamingAsync();
        }
    }
}