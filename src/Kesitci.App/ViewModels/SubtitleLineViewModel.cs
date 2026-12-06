using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.Core;
using Kesitci.Core.Subtitles;

namespace Kesitci.App.ViewModels;

/// <summary>Satır listesindeki tek kelime: tıklanınca vurgulanır.</summary>
public sealed partial class SubtitleWordChip(SubtitleWord word, Action changed) : ObservableObject
{
    public string Text => word.Text;

    public bool Emphasized
    {
        get => word.Emphasized;
        set
        {
            if (word.Emphasized == value) return;
            word.Emphasized = value;
            OnPropertyChanged();
            changed();
        }
    }
}

/// <summary>Düzenleme listesindeki altyazı satırı. Değişiklikler doğrudan <see cref="SubtitleLine"/>'a yazılır.</summary>
public sealed partial class SubtitleLineViewModel : ObservableObject
{
    private readonly Action _changed;
    private readonly Action<string, string> _addCorrection;

    /// <summary>Whisper'ın yazdığı ilk hali; kullanıcı tek kelime değiştirirse "hep böyle düzelt" önerisi için.</summary>
    private readonly List<string> _originalWords;

    public SubtitleLine Line { get; }

    public SubtitleLineViewModel(SubtitleLine line, Action changed, Action<string, string> addCorrection)
    {
        Line = line;
        _changed = changed;
        _addCorrection = addCorrection;
        _originalWords = line.Words.Select(w => w.Text).ToList();
        RebuildWords();
    }

    public string TimeText => SubtitleDocument.FormatTime(Line.Start);

    public ObservableCollection<SubtitleWordChip> Words { get; } = [];

    public string Text
    {
        get => Line.Text;
        set
        {
            if (value == Line.Text) return;
            Line.SetText(value);
            RebuildWords();
            OnPropertyChanged();
            UpdateSuggestion();
            _changed();
        }
    }

    public bool Hidden
    {
        get => Line.Hidden;
        set
        {
            if (Line.Hidden == value) return;
            Line.Hidden = value;
            OnPropertyChanged();
            _changed();
        }
    }

    public bool IsArabic
    {
        get => Line.IsArabic;
        set
        {
            if (Line.IsArabic == value) return;
            Line.IsArabic = value;
            OnPropertyChanged();
            _changed();
        }
    }

    public string ArabicText
    {
        get => Line.ArabicText;
        set
        {
            if (Line.ArabicText == value) return;
            Line.ArabicText = value;
            OnPropertyChanged();
            _changed();
        }
    }

    public string Meaning
    {
        get => Line.Meaning;
        set
        {
            if (Line.Meaning == value) return;
            Line.Meaning = value;
            OnPropertyChanged();
            _changed();
        }
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSuggestion))]
    private string? _suggestionText;

    private (string Wrong, string Right)? _suggestion;

    public bool HasSuggestion => SuggestionText is not null;

    private void UpdateSuggestion()
    {
        _suggestion = TextCorrections.FindSingleWordChange(_originalWords, Line.Words.Select(w => w.Text).ToList());
        SuggestionText = _suggestion is { } s ? string.Format(Strings.CorrectionSuggestion, s.Wrong, s.Right) : null;
    }

    [RelayCommand]
    private void AcceptSuggestion()
    {
        if (_suggestion is not { } s) return;
        _addCorrection(s.Wrong, s.Right);
        _suggestion = null;
        SuggestionText = null;
    }

    /// <summary>Satırın kelimeleri dışarıdan değiştiyse (ör. düzeltme uygulandı) görünümü yeniler.</summary>
    public void Refresh()
    {
        RebuildWords();
        OnPropertyChanged(nameof(Text));
    }

    private void RebuildWords()
    {
        Words.Clear();
        foreach (var word in Line.Words) Words.Add(new SubtitleWordChip(word, _changed));
    }
}
