using Avalonia.Platform.Storage;

namespace UI.services;

public interface IFilesService
{
    public Task<IStorageFile?> OpenFileAsync();
}
