using CommunityToolkit.Mvvm.ComponentModel;
using Trama.Application.Storage;

namespace Trama.Desktop.ViewModels;

public sealed class AppearanceEditorViewModel : ObservableObject
{
    private readonly IAppearancePreferences _preferences;
    private readonly AppearancePalette _defaultDraft;
    private readonly AppearanceAdvancedColors _defaultAdvanced;
    private AppearancePalette? _saved;
    private AppearancePalette _draft;
    private AppearancePalette _preview;
    private bool _loaded;
    private bool _draftValid = true;
    private bool _restoreRequested;
    private bool _isBusy;
    private string _errorMessage = string.Empty;

    public AppearanceEditorViewModel(IAppearancePreferences preferences, AppearancePalette defaults)
    {
        ArgumentNullException.ThrowIfNull(preferences);
        ArgumentNullException.ThrowIfNull(defaults);
        _preferences = preferences;
        _defaultDraft = defaults with { Advanced = null };
        _defaultAdvanced = defaults.Advanced ?? new AppearanceAdvancedColors();
        _draft = _defaultDraft;
        _preview = MergeDefaults(_draft);
    }

    public AppearancePalette Draft
    {
        get => _draft;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (!IsBusy) UpdateDraft(value, restoreRequested: false);
        }
    }

    public AppearancePalette Preview => _preview;
    public bool IsBusy => _isBusy;
    public string ErrorMessage => _errorMessage;

    public bool CanApply => _loaded && !IsBusy && _draftValid &&
        (_restoreRequested ? _saved is not null : Draft != (_saved ?? _defaultDraft));

    public async Task<bool> LoadAsync()
    {
        if (IsBusy) return false;

        SetBusy(true);
        SetError(string.Empty);
        try
        {
            _saved = await _preferences.ReadAsync();
            _loaded = true;
            UpdateDraft(_saved ?? _defaultDraft, restoreRequested: false);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _loaded = false;
            SetError("Não foi possível carregar a paleta salva. Tente novamente.");
            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    public async Task<bool> ApplyAsync()
    {
        if (!CanApply) return false;

        SetBusy(true);
        SetError(string.Empty);
        try
        {
            if (_restoreRequested)
            {
                await _preferences.ResetAsync();
                _saved = null;
            }
            else
            {
                await _preferences.SaveAsync(Draft);
                _saved = Draft;
            }

            _restoreRequested = false;
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            SetError("Não foi possível salvar a paleta. Suas alterações continuam disponíveis.");
            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    public void RestoreDefaults()
    {
        if (!IsBusy) UpdateDraft(_defaultDraft, restoreRequested: true);
    }

    public void Cancel()
    {
        if (!IsBusy) UpdateDraft(_saved ?? _defaultDraft, restoreRequested: false);
    }

    private void UpdateDraft(AppearancePalette value, bool restoreRequested)
    {
        _restoreRequested = restoreRequested;
        _draftValid = IsValid(value);
        SetProperty(ref _draft, value, nameof(Draft));
        if (_draftValid) SetProperty(ref _preview, MergeDefaults(value), nameof(Preview));
        SetError(_draftValid ? string.Empty : "Use #RRGGBB para informar uma cor.");
        OnPropertyChanged(nameof(CanApply));
    }

    private AppearancePalette MergeDefaults(AppearancePalette draft)
    {
        var colors = draft.Advanced;
        return draft with
        {
            Advanced = new AppearanceAdvancedColors
            {
                Sidebar = colors?.Sidebar ?? _defaultAdvanced.Sidebar,
                Input = colors?.Input ?? _defaultAdvanced.Input,
                Border = colors?.Border ?? _defaultAdvanced.Border,
                SecondaryText = colors?.SecondaryText ?? _defaultAdvanced.SecondaryText,
                NotebookPaper = colors?.NotebookPaper ?? _defaultAdvanced.NotebookPaper,
                NotebookMargin = colors?.NotebookMargin ?? _defaultAdvanced.NotebookMargin,
                Success = colors?.Success ?? _defaultAdvanced.Success,
                Error = colors?.Error ?? _defaultAdvanced.Error
            }
        };
    }

    private static bool IsValid(AppearancePalette palette)
    {
        if (!IsRgb(palette.Background) || !IsRgb(palette.Surface) || !IsRgb(palette.Text) || !IsRgb(palette.Accent))
            return false;

        return palette.Advanced is not { } colors ||
            IsOptionalRgb(colors.Sidebar) && IsOptionalRgb(colors.Input) && IsOptionalRgb(colors.Border) &&
            IsOptionalRgb(colors.SecondaryText) && IsOptionalRgb(colors.NotebookPaper) &&
            IsOptionalRgb(colors.NotebookMargin) && IsOptionalRgb(colors.Success) && IsOptionalRgb(colors.Error);
    }

    private static bool IsOptionalRgb(string? color) => color is null || IsRgb(color);

    private static bool IsRgb(string? color) =>
        color is { Length: 7 } && color[0] == '#' && color.Skip(1).All(char.IsAsciiHexDigit);

    private void SetBusy(bool value)
    {
        if (SetProperty(ref _isBusy, value, nameof(IsBusy))) OnPropertyChanged(nameof(CanApply));
    }

    private void SetError(string message) => SetProperty(ref _errorMessage, message, nameof(ErrorMessage));
}
