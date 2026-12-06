using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using Kesitci.App.ViewModels;
using Kesitci.Core;
using Kesitci.Core.Text;

namespace Kesitci.App.Views;

/// <summary>Adım 1. Önizleme oynatıcısı (MediaElement) burada yönetilir; kaynak ve −/+ mantığı view model'de.</summary>
public partial class ClipStepView : UserControl
{
    private readonly DispatcherTimer _tick = new() { Interval = TimeSpan.FromMilliseconds(100) };

    /// <summary>MediaOpened bazı dosyalarda (ör. yalnızca ses) hiç gelmiyor; açıldığı süresinin belli olmasından anlaşılır.</summary>
    private readonly DispatcherTimer _openWatch = new() { Interval = TimeSpan.FromMilliseconds(200) };
    private MainViewModel? _vm;
    private bool _isOpen;
    private bool _isPlaying;
    private bool _dragging;
    private TimeSpan? _stopAt;
    private PreviewBoundary? _pendingBoundary;

    public ClipStepView()
    {
        InitializeComponent();
        _tick.Tick += (_, _) => OnTick();
        _openWatch.Tick += (_, _) => { if (Player.NaturalDuration.HasTimeSpan) OnOpened(); };
        Timeline.AddHandler(PreviewMouseLeftButtonUpEvent, new MouseButtonEventHandler(Timeline_MouseUp), handledEventsToo: true);
        DataContextChanged += (_, _) => Attach(DataContext as MainViewModel);
        Loaded += (_, _) => Attach(DataContext as MainViewModel);
        IsVisibleChanged += (_, _) => { if (!IsVisible) Pause(); };
    }

    private void Attach(MainViewModel? vm)
    {
        if (ReferenceEquals(vm, _vm)) return;
        if (_vm is not null)
        {
            _vm.PropertyChanged -= OnVmPropertyChanged;
            _vm.PreviewBoundaryRequested -= OnBoundaryRequested;
        }
        _vm = vm;
        if (vm is null) return;
        vm.PropertyChanged += OnVmPropertyChanged;
        vm.PreviewBoundaryRequested += OnBoundaryRequested;
        LoadMedia(vm.PreviewMediaUri);
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.PreviewMediaUri)) LoadMedia(_vm!.PreviewMediaUri);
        else if (e.PropertyName == nameof(MainViewModel.IsBusy) && _vm!.IsBusy) Pause();
    }

    private void LoadMedia(Uri? uri)
    {
        if (Player.Source == uri) return;
        Pause();
        _openWatch.Stop();
        _isOpen = false;
        Player.Close();
        // Kaydırırken kareyi göstermek video için güzel, ama yalnızca seste oynatıcıyı donduruyor.
        Player.ScrubbingEnabled = _vm is { PreviewIsAudioOnly: false };
        Player.Source = uri;
        UpdateTimeline(TimeSpan.Zero, TimeSpan.Zero);
        // Manual modda medya ancak Play çağrılınca açılır; hemen duraklatılır, ses çıkmaz.
        if (uri is null) return;
        Player.Play();
        Player.Pause();
        _openWatch.Start();
    }

    private void Player_MediaOpened(object sender, RoutedEventArgs e) => OnOpened();

    private void OnOpened()
    {
        _openWatch.Stop();
        if (_isOpen) return;
        _isOpen = true;
        UpdateTimeline(Player.Position, Duration);
        if (_pendingBoundary is { } boundary)
        {
            _pendingBoundary = null;
            OnBoundaryRequested(boundary);
        }
    }

    private void Player_MediaFailed(object? sender, ExceptionRoutedEventArgs e)
    {
        _openWatch.Stop();
        _isOpen = false;
        SetPlaying(false);
        _vm?.OnPreviewPlaybackFailed();
    }

    private void Player_MediaEnded(object sender, RoutedEventArgs e) => Pause();

    private TimeSpan Duration => Player.NaturalDuration.HasTimeSpan ? Player.NaturalDuration.TimeSpan : TimeSpan.Zero;

    // ---- Oynatma ----

    private void OnBoundaryRequested(PreviewBoundary boundary)
    {
        if (_vm is null) return;
        if (!_isOpen)
        {
            // Ses henüz iniyor: hazır olunca son istenen kısmı çal.
            _pendingBoundary = boundary;
            return;
        }

        var (from, to) = _vm.GetBoundaryRange(boundary);
        var duration = Duration;
        if (duration > TimeSpan.Zero && from >= duration) from = duration - TimeSpan.FromSeconds(3);
        if (from < TimeSpan.Zero) from = TimeSpan.Zero;
        Play(from, to);
    }

    private void Play(TimeSpan? from = null, TimeSpan? stopAt = null)
    {
        if (!_isOpen) return;
        if (from is { } position) Player.Position = position;
        _stopAt = stopAt;
        Player.Play();
        SetPlaying(true);
    }

    private void Pause()
    {
        _stopAt = null;
        _pendingBoundary = null;
        if (_isPlaying) Player.Pause();
        SetPlaying(false);
    }

    private void SetPlaying(bool playing)
    {
        _isPlaying = playing;
        PlayPauseButton.Content = playing ? Strings.PreviewPause : Strings.PreviewPlay;
        if (playing) _tick.Start();
        else
        {
            _tick.Stop();
            if (_isOpen) UpdateTimeline(Player.Position, Duration);
        }
    }

    private void OnTick()
    {
        var position = Player.Position;
        if (_stopAt is { } stop && position >= stop)
        {
            Pause();
            return;
        }
        UpdateTimeline(position, Duration);
    }

    private void UpdateTimeline(TimeSpan position, TimeSpan duration)
    {
        TimeLabel.Text = $"{TimeParser.Format(position)} / {TimeParser.Format(duration)}";
        if (_dragging) return;
        Timeline.Maximum = Math.Max(1, duration.TotalSeconds);
        Timeline.Value = position.TotalSeconds;
    }

    private void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (_isPlaying) Pause();
        else Play();
    }

    // ---- Zaman çubuğu ----

    private void Timeline_DragStarted(object sender, DragStartedEventArgs e) => _dragging = true;

    private void Timeline_DragCompleted(object sender, DragCompletedEventArgs e)
    {
        _dragging = false;
        Seek(Timeline.Value);
    }

    private void Timeline_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_dragging) TimeLabel.Text = $"{TimeParser.Format(TimeSpan.FromSeconds(e.NewValue))} / {TimeParser.Format(Duration)}";
    }

    /// <summary>
    /// Atlama yalnızca kullanıcının fare hareketiyle yapılır; Value değişikliği olayına güvenilmez
    /// (oynarken kendi güncellememiz de o olayı tetikleyip konumu geri sarabiliyor).
    /// </summary>
    private void Timeline_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_dragging) Seek(Timeline.Value);
    }

    private void Seek(double seconds)
    {
        if (!_isOpen) return;
        _stopAt = null;
        Player.Position = TimeSpan.FromSeconds(seconds);
        UpdateTimeline(Player.Position, Duration);
    }

    // ---- Buradan başla / burada bitir ----

    private void SetStart_Click(object sender, RoutedEventArgs e)
    {
        if (_isOpen) _vm?.SetStartFromPlayer(Player.Position);
    }

    private void SetEnd_Click(object sender, RoutedEventArgs e)
    {
        if (_isOpen) _vm?.SetEndFromPlayer(Player.Position);
    }

    /// <summary>Zaman kutusunda ↑/↓: 1 sn, Shift ile 5 sn.</summary>
    private void TimeBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_vm is null || e.Key is not (Key.Up or Key.Down)) return;
        var step = (Keyboard.Modifiers & ModifierKeys.Shift) != 0 ? 5 : 1;
        var delta = e.Key == Key.Up ? step : -step;
        if (sender == StartBox) _vm.AdjustStartBy(delta);
        else _vm.AdjustEndBy(delta);

        var box = (TextBox)sender;
        box.CaretIndex = box.Text.Length;
        e.Handled = true;
    }
}
