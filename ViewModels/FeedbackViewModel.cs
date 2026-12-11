using System.Collections.ObjectModel;
using System.Net.Mail;
using AarjuFix.Mobile.Models;
using AarjuFix.Mobile.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AarjuFix.Mobile.ViewModels;

public partial class StarViewModel : ObservableObject
{
    public StarViewModel(int value, Action<int> onTap)
    {
        Value = value;
        TapCommand = new RelayCommand(() => onTap(value));
    }

    public int Value { get; }
    public IRelayCommand TapCommand { get; }

    [ObservableProperty]
    private bool isOn;
}

public partial class FeedbackViewModel : ObservableObject
{
    private static readonly string[] RatingWords = { "Tap a star to rate", "Poor", "Fair", "Good", "Very good", "Excellent" };

    private readonly ApiClient _api;
    private readonly AppState _state;

    public FeedbackViewModel(ApiClient api, AppState state)
    {
        _api = api;
        _state = state;
        Stars = new ObservableCollection<StarViewModel>(
            Enumerable.Range(1, 5).Select(i => new StarViewModel(i, v => Rating = v)));
    }

    public ObservableCollection<StarViewModel> Stars { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RatingText))]
    private int rating;

    public string RatingText => RatingWords[Rating];

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string message = "";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? error;

    public bool HasError => Error != null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSuccess))]
    private string? success;

    public bool HasSuccess => Success != null;

    public void Prefill()
    {
        if (Name.Length == 0) Name = _state.CustomerName;
        if (Email.Length == 0) Email = _state.CustomerEmail;
    }

    partial void OnRatingChanged(int value)
    {
        foreach (var star in Stars)
            star.IsOn = star.Value <= value;
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        Success = null;
        Error = Validate();
        if (Error != null)
            return;

        IsBusy = true;
        var result = await _api.SendFeedbackAsync(new FeedbackRequest
        {
            Name = Name.Trim(),
            Email = string.IsNullOrWhiteSpace(Email) ? null : Email.Trim(),
            Rating = Rating,
            Message = Message.Trim()
        });
        IsBusy = false;

        if (!result.Ok)
        {
            Error = result.Error;
            return;
        }

        Success = result.Value!.Message;
        Rating = 0;
        Message = "";
    }

    private string? Validate()
    {
        if (Rating < 1)
            return "Please select a rating.";
        if (string.IsNullOrWhiteSpace(Name))
            return "Please enter your name.";
        if (!string.IsNullOrWhiteSpace(Email) && !MailAddress.TryCreate(Email.Trim(), out _))
            return "Please enter a valid email address, or leave it empty.";
        if (string.IsNullOrWhiteSpace(Message))
            return "Please write a message.";
        if (Message.Length > 1000)
            return "Message is too long (1000 characters max).";
        return null;
    }
}
