using CommunityToolkit.Mvvm.ComponentModel;

namespace UI.viewmodels;

public partial class MainViewModel : ViewModelBase
{
    // https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/observableproperty
    [ObservableProperty]
    public partial string ProgramText { get; set; } = "";

    [ObservableProperty]
    public partial string Output { get; set; } = "";
}
