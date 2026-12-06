using CouchContestant.Models;

namespace CouchContestant.Pages.Controls;

public partial class AmountButton : Button
{
    public static readonly BindableProperty BaseAmountProperty = BindableProperty.Create(
        nameof(BaseAmount),
        typeof(int),
        typeof(AmountButton),
        1);

    public int BaseAmount
    {
        get => (int)GetValue(BaseAmountProperty);
        set => SetValue(BaseAmountProperty, value);
    }

    public int Amount => BaseAmount * Game.Round;

    public AmountButton()
	{
        InitializeComponent();
        BindingContext = this;
    }

    private void Button_Loaded(object sender, EventArgs e)
    {
        UpdateText();
    }

    public void Update()
    {
        UpdateText();
    }

    private void UpdateText()
    {
        Text = $"${Amount}";
    }
}