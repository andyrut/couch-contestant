using CouchContestant.Models;
using CouchContestant.Pages.Controls;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CouchContestant.Pages;

public partial class BoardPage : ContentPage
{
    public static readonly BindableProperty ScoreProperty = BindableProperty.Create(
        nameof(Score),
        typeof(int),
        typeof(BoardPage),
        0);

    public int Round { get; set; }

	public int Score
    {
        get => (int)GetValue(ScoreProperty);
        set
        {
            Game.Score = value;
            SetValue(ScoreProperty, value);
        }
    }

    public int CurrentAmount { get; set; }

	public BoardPage(int round = 1)
	{
		Game.Round = Round = round;
		InitializeComponent();
		BindingContext = this;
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
            otherButton?.BackgroundColor = null;
        }
    }
}