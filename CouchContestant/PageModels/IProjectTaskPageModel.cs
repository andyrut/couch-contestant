using CommunityToolkit.Mvvm.Input;
using CouchContestant.Models;

namespace CouchContestant.PageModels;

public interface IProjectTaskPageModel
{
    IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
    bool IsBusy { get; }
}