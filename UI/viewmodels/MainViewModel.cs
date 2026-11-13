using App.game;
using App.programs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using UI.services;

namespace UI.viewmodels;

public partial class MainViewModel : ViewModelBase
{
    private Func<Program> _createProgram = ProgramFactory.CreateExpert;

    // https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/observableproperty
    [ObservableProperty]
    public partial string ProgramText { get; set; } = "";

    [ObservableProperty]
    public partial string Output { get; set; } = "";

    [ObservableProperty]
    public partial string Level { get; set; } = "Expert";

    [ObservableProperty]
    public partial GameState GameState { get; set; } = new();

    // https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/relaycommand
    [RelayCommand]
    private void LoadBasic()
    {
        SetLevel("Basic", ProgramFactory.CreateBasic);
        ProgramText = ExamplePrograms.RandomBasic();
    }

    [RelayCommand]
    private void LoadAdvanced()
    {
        SetLevel("Advanced", ProgramFactory.CreateAdvanced);
        ProgramText = ExamplePrograms.RandomAdvanced();
    }

    [RelayCommand]
    private void LoadExpert()
    {
        SetLevel("Expert", ProgramFactory.CreateExpert);
        ProgramText = ExamplePrograms.RandomExpert();
    }

    // https://github.com/AvaloniaUI/AvaloniaUI.QuickGuides/tree/main/IoCFileOps
    [RelayCommand]
    private async Task LoadFromFile(CancellationToken token)
    {
        try
        {
            var filesService = MainApp.Current?.Services?.GetService<IFilesService>();
            if (filesService is null) throw new NullReferenceException("Missing File Service instance.");

            var file = await filesService.OpenFileAsync();
            if (file is null) return;

            await using var readStream = await file.OpenReadAsync();
            using var reader = new StreamReader(readStream);
            ProgramText = await reader.ReadToEndAsync(token);
            Output = "";
            GameState = new GameState();
        }
        catch (Exception e)
        {
            Output = e.Message;
        }
    }

    [RelayCommand]
    private void Run()
    {
        Program program;
        try
        {
            program = ParseProgram();
        }
        catch (Exception e)
        {
            Output = e.Message;
            return;
        }

        string result;
        try
        {
            program.Run();
            var player = program.GameState.Player;
            result = $"Program finished at ({player.X}, {player.Y}) facing {player.Facing.ToString().ToLower()}.";
        }
        catch (Exception e)
        {
            result = e.Message;
        }

        GameState = program.GameState;
        Output = string.Join("\n", GameState.Trace) + "\n\n" + result;
    }

    [RelayCommand]
    private void Metrics()
    {
        try
        {
            var metrics = ParseProgram().GetMetrics();
            Output = $"Number of commands: {metrics.NrCommands}\n" +
                     $"Maximum nesting level: {metrics.MaxNesting}\n" +
                     $"Number of repeats: {metrics.NrRepeats}";
        }
        catch (Exception e)
        {
            Output = e.Message;
        }
    }

    private void SetLevel(string level, Func<Program> createProgram)
    {
        Level = level;
        _createProgram = createProgram;
        Output = "";
        GameState = new GameState();
    }

    private Program ParseProgram()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, ProgramText);
            var program = _createProgram();
            program.LoadProgram(path);
            return program;
        }
        finally
        {
            File.Delete(path);
        }
    }
}
