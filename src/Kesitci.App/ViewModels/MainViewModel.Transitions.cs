using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.App.Services;
using Kesitci.Core;
using Kesitci.Core.Media;

namespace Kesitci.App.ViewModels;

/// <summary>Seçilebilir giriş/çıkış efekti ya da süre (seçili olan vurgulu).</summary>
public sealed partial class TransitionChoice(TransitionEffect id, string name, string description) : ObservableObject
{
    public TransitionEffect Id { get; } = id;
    public string Name { get; } = name;
    public string Description { get; } = description;
    [ObservableProperty] private bool _isSelected;
}

public sealed partial class DurationChoice(double seconds) : ObservableObject
{
    public double Seconds { get; } = seconds;
    public string Name { get; } = string.Format(Strings.TextSecondsFormat, seconds).Replace(",0 ", " ").Replace(".0 ", " ");
    [ObservableProperty] private bool _isSelected;
}

/// <summary>Görünüm adımının "Giriş/çıkış" sekmesi. Seçim kanal şablonu olarak ayarlarda saklanır.</summary>
public sealed partial class MainViewModel
{
    private bool _loadingTransitions;

    public IReadOnlyList<TransitionChoice> IntroChoices { get; } = Transitions.All.Select(t => new TransitionChoice(t.Id, t.Name, t.Description)).ToList();
    public IReadOnlyList<TransitionChoice> OutroChoices { get; } = Transitions.All.Select(t => new TransitionChoice(t.Id, t.Name, t.Description)).ToList();
    public IReadOnlyList<DurationChoice> IntroDurations { get; } = TransitionSettings.Durations.Select(d => new DurationChoice(d)).ToList();
    public IReadOnlyList<DurationChoice> OutroDurations { get; } = TransitionSettings.Durations.Select(d => new DurationChoice(d)).ToList();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IntroInfo))]
    private TransitionEffect _introEffect;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OutroInfo))]
    private TransitionEffect _outroEffect;

    [ObservableProperty] private double _introSeconds = 0.5;
    [ObservableProperty] private double _outroSeconds = 1;

    public string IntroInfo => Describe(IntroEffect);
    public string OutroInfo => Describe(OutroEffect);

    private static string Describe(TransitionEffect effect)
    {
        var info = Transitions.Get(effect);
        return info.Description + "\n" + Strings.TextTipPrefix + info.Tip;
    }

    private void LoadTransitions(TransitionSettings settings)
    {
        _loadingTransitions = true;
        IntroEffect = settings.In;
        OutroEffect = settings.Out;
        IntroSeconds = settings.InSeconds;
        OutroSeconds = settings.OutSeconds;
        _loadingTransitions = false;
        SyncTransitionChoices();
    }

    partial void OnIntroEffectChanged(TransitionEffect value) => OnTransitionsChanged();
    partial void OnOutroEffectChanged(TransitionEffect value) => OnTransitionsChanged();
    partial void OnIntroSecondsChanged(double value) => OnTransitionsChanged();
    partial void OnOutroSecondsChanged(double value) => OnTransitionsChanged();

    private void OnTransitionsChanged()
    {
        if (_loadingTransitions) return;
        SyncTransitionChoices();
        var settings = _settings.Current.Clone();
        settings.Transitions = new TransitionSettings { In = IntroEffect, Out = OutroEffect, InSeconds = IntroSeconds, OutSeconds = OutroSeconds };
        _settings.Save(settings);
        ScheduleLookUpdate();
    }

    private void SyncTransitionChoices()
    {
        foreach (var c in IntroChoices) c.IsSelected = c.Id == IntroEffect;
        foreach (var c in OutroChoices) c.IsSelected = c.Id == OutroEffect;
        foreach (var c in IntroDurations) c.IsSelected = Math.Abs(c.Seconds - IntroSeconds) < 0.01;
        foreach (var c in OutroDurations) c.IsSelected = Math.Abs(c.Seconds - OutroSeconds) < 0.01;
    }

    [RelayCommand]
    private void SelectIntro(TransitionEffect effect)
    {
        IntroEffect = effect;
        LookPreviewSeconds = Math.Min(IntroSeconds * 0.4, LookDuration);
    }

    [RelayCommand]
    private void SelectOutro(TransitionEffect effect)
    {
        OutroEffect = effect;
        LookPreviewSeconds = Math.Max(0, LookDuration - OutroSeconds * 0.5);
    }

    [RelayCommand]
    private void SelectIntroDuration(double seconds) => IntroSeconds = seconds;

    [RelayCommand]
    private void SelectOutroDuration(double seconds) => OutroSeconds = seconds;

    [RelayCommand]
    private async Task PlayIntro()
    {
        StopPlayback();
        _lookTimer?.Stop();
        LookPreviewSeconds = 0.3; // oynatma 0,3 sn öncesinden başlar → videonun en başı
        await TogglePlayback();
    }

    [RelayCommand]
    private async Task PlayOutro()
    {
        StopPlayback();
        _lookTimer?.Stop();
        LookPreviewSeconds = Math.Max(0.3, LookDuration - 4);
        await TogglePlayback();
    }

    /// <summary>Render için giriş/çıkış; efekt yoksa null.</summary>
    private TransitionSpec? BuildTransitions()
    {
        if (IntroEffect == TransitionEffect.None && OutroEffect == TransitionEffect.None) return null;
        var leak = IntroEffect == TransitionEffect.LightLeak || OutroEffect == TransitionEffect.LightLeak
            ? SafeAsset(OverlayAssets.LightLeakPath)
            : null;
        var spec = new TransitionSpec(IntroEffect, OutroEffect, IntroSeconds, OutroSeconds, LookDuration, leak);
        // Işık resmi üretilemediyse o efekt sessizce atlanır, diğeri yine çalışır.
        if (spec.NeedsLeak && leak is null)
            spec = spec with
            {
                In = IntroEffect == TransitionEffect.LightLeak ? TransitionEffect.Dip : IntroEffect,
                Out = OutroEffect == TransitionEffect.LightLeak ? TransitionEffect.Dip : OutroEffect,
            };
        return spec;
    }
}
