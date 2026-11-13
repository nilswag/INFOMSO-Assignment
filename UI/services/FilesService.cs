using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace UI.services;

// https://docs.avaloniaui.net/docs/basics/user-interface/file-dialogs
public class FilesService(Window target) : IFilesService
{
    public async Task<IStorageFile?> OpenFileAsync()
    {
        var files = await target.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Program",
            AllowMultiple = false
        });

        return files.Count >= 1 ? files[0] : null;
    }
}
