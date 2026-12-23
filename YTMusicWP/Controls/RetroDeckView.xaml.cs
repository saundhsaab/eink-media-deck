using System;
using Windows.Graphics.Display;
using Windows.Phone.Devices.Power;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Media;

namespace YTMusicWP.Controls
{
    public sealed partial class RetroDeckView : UserControl
    {
        private readonly DispatcherTimer _statusTimer;
        private bool _isLandscape = false;
        private bool _isUpdatingUi = false;

        private const string PauseIconData = "M14,19H18V5H14M6,19H10V5H6V19Z";
        private const string PlayIconData = "M8,5.14V19.14L19,12.14L8,5.14Z";

        public event EventHandler PlayPauseRequested;
        public event EventHandler NextRequested;
        public event EventHandler PrevRequested;
        public event EventHandler ShuffleRequested;
        public event EventHandler RepeatRequested;
        public event EventHandler<double> SeekRequested;
        public event EventHandler<double> VolumeRequested;
        public event EventHandler QueueTabRequested;
        public event EventHandler LikedTabRequested;
        public event EventHandler DevicesTabRequested;
        public event EventHandler SettingsTabRequested;

        public RetroDeckView()
        {
            this.InitializeComponent();
            UpdateStatusBar();

            _statusTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
            _statusTimer.Tick += (s, e) => UpdateStatusBar();
            _statusTimer.Start();
        }

        private void UpdateStatusBar()
        {
            ClockText.Text = DateTime.Now.ToString("HH:mm");
            try
            {
                var battery = Battery.GetDefault();
                if (battery != null)
                {
                    BatteryText.Text = battery.RemainingChargePercent + "%";
                }
            }
            catch
            {
                BatteryText.Text = "--%";
            }
        }

        public void SetMode(bool landscape)
        {
            _isLandscape = landscape;
            PortraitLayout.Visibility = landscape ? Visibility.Collapsed : Visibility.Visible;
            LandscapeLayout.Visibility = landscape ? Visibility.Visible : Visibility.Collapsed;

            DisplayInformation.AutoRotationPreferences = landscape
                ? DisplayOrientations.Landscape
                : DisplayOrientations.Portrait;
        }

        public void UpdateTrackInfo(string title, string artist, string album, ImageSource artwork)
        {
            PortraitTitle.Text = title ?? "";
            LandscapeTitle.Text = title ?? "";
            PortraitArtist.Text = artist ?? "";
            LandscapeArtist.Text = artist ?? "";
            PortraitAlbum.Text = album ?? "";
            LandscapeAlbum.Text = album ?? "";

            if (artwork != null)
            {
                PortraitArt.Source = artwork;
                LandscapeArt.Source = artwork;
            }
        }

        public void UpdateProgress(double percent, string elapsed, string duration)
        {
            _isUpdatingUi = true;
            PortraitSeekSlider.Value = percent;
            LandscapeSeekSlider.Value = percent;
            PortraitElapsed.Text = elapsed ?? "0:00";
            LandscapeElapsed.Text = elapsed ?? "0:00";
            PortraitDuration.Text = duration ?? "0:00";
            LandscapeDuration.Text = duration ?? "0:00";
            _isUpdatingUi = false;
        }

        public void UpdatePlayState(bool isPlaying)
        {
            var geo = (Geometry)Windows.UI.Xaml.Markup.XamlBindingHelper.ConvertValue(
                typeof(Geometry), isPlaying ? PauseIconData : PlayIconData);
            PortraitPlayIcon.Data = geo;
            LandscapePlayIcon.Data = geo;
        }

        private void RotateBtn_Click(object sender, RoutedEventArgs e)
        {
            SetMode(!_isLandscape);
        }

        private void SeekSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            if (_isUpdatingUi) return;
            if (SeekRequested != null) SeekRequested(this, e.NewValue);
        }

        private void VolumeSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            if (_isUpdatingUi) return;
            if (VolumeRequested != null) VolumeRequested(this, e.NewValue);
        }

        private void PlayPauseBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PlayPauseRequested != null) PlayPauseRequested(this, EventArgs.Empty);
        }

        private void NextBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NextRequested != null) NextRequested(this, EventArgs.Empty);
        }

        private void PrevBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PrevRequested != null) PrevRequested(this, EventArgs.Empty);
        }

        private void ShuffleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ShuffleRequested != null) ShuffleRequested(this, EventArgs.Empty);
        }

        private void RepeatBtn_Click(object sender, RoutedEventArgs e)
        {
            if (RepeatRequested != null) RepeatRequested(this, EventArgs.Empty);
        }

        private void QueueTab_Click(object sender, RoutedEventArgs e)
        {
            if (QueueTabRequested != null) QueueTabRequested(this, EventArgs.Empty);
        }

        private void LikedTab_Click(object sender, RoutedEventArgs e)
        {
            if (LikedTabRequested != null) LikedTabRequested(this, EventArgs.Empty);
        }

        private void DevicesTab_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesTabRequested != null) DevicesTabRequested(this, EventArgs.Empty);
        }

        private void SettingsTab_Click(object sender, RoutedEventArgs e)
        {
            if (SettingsTabRequested != null) SettingsTabRequested(this, EventArgs.Empty);
        }
    }
}
