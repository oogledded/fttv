using System.ComponentModel;
using System.Windows;

namespace FortuneTvPlayer;

public partial class MainWindow : Window
{
    private const string StreamUrl = "http://103.215.194.93:8282/hls/fortunetv/live/vmix_480.m3u8";

    private nint _mpv;
    private bool _isPaused;
    private bool _isMuted;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        InitializeMpv();
        StartPlayback();
    }

    private void InitializeMpv()
    {
        _mpv = LibMpv.mpv_create();
        if (_mpv == nint.Zero)
        {
            throw new InvalidOperationException("Unable to create mpv context.");
        }

        LibMpv.SetOptionString(_mpv, "wid", VideoPanel.Handle.ToInt64().ToString());

        // Live/HLS low-latency + reconnect tuning.
        LibMpv.SetOptionString(_mpv, "profile", "low-latency");
        LibMpv.SetOptionString(_mpv, "cache", "yes");
        LibMpv.SetOptionString(_mpv, "demuxer-readahead-secs", "1");
        LibMpv.SetOptionString(_mpv, "demuxer-max-bytes", "8388608");
        LibMpv.SetOptionString(_mpv, "stream-lavf-o", "reconnect=1:reconnect_streamed=1:reconnect_delay_max=2");
        LibMpv.SetOptionString(_mpv, "hls-bitrate", "max");
        LibMpv.SetOptionString(_mpv, "audio-buffer", "0.1");
        LibMpv.SetOptionString(_mpv, "osc", "no");
        LibMpv.SetOptionString(_mpv, "input-default-bindings", "no");

        var result = LibMpv.mpv_initialize(_mpv);
        if (result < 0)
        {
            throw new InvalidOperationException($"mpv_initialize failed with code {result}.");
        }
    }

    private void StartPlayback()
    {
        LibMpv.Command(_mpv, "loadfile", StreamUrl, "replace");
        LibMpv.Command(_mpv, "set", "pause", "no");
        LibMpv.Command(_mpv, "set", "fullscreen", "yes");
        LibMpv.Command(_mpv, "set", "volume", ((int)VolumeSlider.Value).ToString());
    }

    private void PlayPauseButton_Click(object sender, RoutedEventArgs e)
    {
        _isPaused = !_isPaused;
        LibMpv.Command(_mpv, "set", "pause", _isPaused ? "yes" : "no");
        PlayPauseButton.Content = _isPaused ? "Play" : "Pause";
    }

    private void MuteButton_Click(object sender, RoutedEventArgs e)
    {
        _isMuted = !_isMuted;
        LibMpv.Command(_mpv, "set", "mute", _isMuted ? "yes" : "no");
        MuteButton.Content = _isMuted ? "Unmute" : "Mute";
    }

    private void ReconnectButton_Click(object sender, RoutedEventArgs e)
    {
        LibMpv.Command(_mpv, "stop");
        LibMpv.Command(_mpv, "loadfile", StreamUrl, "replace");
        LibMpv.Command(_mpv, "set", "pause", _isPaused ? "yes" : "no");
    }

    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_mpv == nint.Zero)
        {
            return;
        }

        LibMpv.Command(_mpv, "set", "volume", ((int)e.NewValue).ToString());
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (_mpv != nint.Zero)
        {
            LibMpv.mpv_terminate_destroy(_mpv);
            _mpv = nint.Zero;
        }
    }
}
