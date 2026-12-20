namespace ZStop
{
    public partial class MainPage : ContentPage
    {
        private const string PlayImage = "zstopplay.svg";
        private const string StopImage = "zstopstop.svg";

        private const string RunningKey = "timer_running";
        private const string StartTicksKey = "timer_start_ticks";
        private const string ElapsedTicksKey = "timer_elapsed_ticks";

        private readonly IDispatcherTimer _uiTimer;
        private bool _isRunning;
        private DateTime _startUtc;   // Wall-clock start, so elapsed time survives the app being killed
        private TimeSpan _elapsed;    // Frozen elapsed time while stopped

        public MainPage()
        {
            InitializeComponent();

            _uiTimer = Dispatcher.CreateTimer();
            _uiTimer.Interval = TimeSpan.FromMilliseconds(500);
            _uiTimer.Tick += OnTimerTick;

            RestoreState();
        }

        private void OnStartStopClicked(object sender, EventArgs e)
        {
            if (!_isRunning)
            {
                _startUtc = DateTime.UtcNow - _elapsed;
                _isRunning = true;
                _uiTimer.Start();
                StartStopButton.Source = StopImage;
            }
            else
            {
                _elapsed = DateTime.UtcNow - _startUtc;
                _isRunning = false;
                _uiTimer.Stop();
                StartStopButton.Source = PlayImage;
                UpdateDisplay();
            }

            SaveState();
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            // Stop and reset elapsed time back to 00:00:00
            _elapsed = TimeSpan.Zero;
            _isRunning = false;
            _uiTimer.Stop();
            StartStopButton.Source = PlayImage;
            TimerLabel.Text = "00:00:00";

            SaveState();
        }

        private void SaveState()
        {
            Preferences.Default.Set(RunningKey, _isRunning);
            Preferences.Default.Set(StartTicksKey, _startUtc.Ticks);
            Preferences.Default.Set(ElapsedTicksKey, _elapsed.Ticks);
        }

        private void RestoreState()
        {
            _isRunning = Preferences.Default.Get(RunningKey, false);
            _startUtc = new DateTime(Preferences.Default.Get(StartTicksKey, 0L), DateTimeKind.Utc);
            _elapsed = TimeSpan.FromTicks(Preferences.Default.Get(ElapsedTicksKey, 0L));

            if (_isRunning)
            {
                _uiTimer.Start();
                StartStopButton.Source = StopImage;
            }

            UpdateDisplay();
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            TimeSpan elapsed = _isRunning ? DateTime.UtcNow - _startUtc : _elapsed;
            TimerLabel.Text = $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
        }
    }
}
