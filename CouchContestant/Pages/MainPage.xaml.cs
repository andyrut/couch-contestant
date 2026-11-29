using CouchContestant.Models;
using CouchContestant.PageModels;

#if WINDOWS
using CouchContestant.Behaviors;
#endif

namespace CouchContestant.Pages;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageModel model)
    {
        InitializeComponent();
        BindingContext = model;
#if WINDOWS
		ProjectsCollectionView.Behaviors.Add(new SingleSelectionKeyboardGuardBehavior());
		TasksCollectionView.Behaviors.Add(new SingleSelectionKeyboardGuardBehavior());
#endif
    }
}
