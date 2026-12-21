using CouchContestant.Models;
using CouchContestant.Pages.Controls;

namespace CouchContestant.Pages;

public partial class BoardPage : ContentPage
{
    public static readonly BindableProperty ScoreProperty = BindableProperty.Create(
        nameof(Score),
        typeof(int),
        typeof(BoardPage),
        0);

    public static readonly BindableProperty RoundProperty = BindableProperty.Create(
        nameof(Round),
        typeof(int),
        typeof(BoardPage),
        1);

    public static readonly BindableProperty RoundTextProperty = BindableProperty.Create(
        nameof(RoundText),
        typeof(string),
        typeof(BoardPage),
        "Round: 1");

    public int Round
    {
        get => (int)GetValue(RoundProperty);
        set
        {
            Game.Round = value;
            SetValue(RoundProperty, value);
        }
    }

	public int Score
    {
        get => (int)GetValue(ScoreProperty);
        set
        {
            Game.Score = value;
            SetValue(ScoreProperty, value);
        }
    }

    public string RoundText
    {
        get => (string)GetValue(RoundTextProperty);
        set
        {
            SetValue(RoundTextProperty, value);
        }
    }

    public int CurrentAmount { get; set; }

	public BoardPage(int round = 1)
	{
		Game.Round = Round = round;
        RoundText = $"Round {round}";

        InitializeComponent();
		BindingContext = this;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var firstAmountButton = this.GetVisualTreeDescendants().First(x => x is AmountButton);
        AmountButton_Clicked(firstAmountButton, EventArgs.Empty);
    }

    private void CorrectButton_Clicked(object sender, EventArgs e)
    {
        if (CurrentAmount == 0)
            return;

        Score += CurrentAmount;
    }

    private void IncorrectButton_Clicked(object sender, EventArgs e)
    {
        if (CurrentAmount == 0)
            return;

        Score -= CurrentAmount;
    }

    private void AmountButton_Clicked(object sender, EventArgs e)
    {
        var amountButton = (AmountButton)sender;
        int amount = amountButton.Amount;

        amountButton.BackgroundColor = Color.FromRgb(0, 200, 200);
        CurrentAmount = amountButton.Amount;

        foreach (var other in this.GetVisualTreeDescendants().Where(x => (x as AmountButton)?.Amount != amount))
        {
            var otherButton = other as AmountButton;
            otherButton?.BackgroundColor = Color.FromRgb(128, 128, 128);
        }
    }

    private void RoundLink_Clicked(object sender, EventArgs e)
    {
        Round = Round == 1 ? 2 : 1;
        RoundText = $"Round {Round}";

        foreach (var other in this.GetVisualTreeDescendants().Where(x => x is AmountButton))
        {
            var otherButton = other as AmountButton;
            otherButton?.Update();
        }
    }
}