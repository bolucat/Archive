using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using WinRT.Interop;

namespace SFW.Services;

internal static class FileShareDialog
{
    internal static async Task ShowAsync(Window window, string path)
    {
        var file = await StorageFile.GetFileFromPathAsync(path);
        await ShowAsync(window, file);
    }

    internal static async Task ShowAsync(Window window, string fileName, byte[] content)
    {
        var file = await StorageFile.CreateStreamedFileAsync(fileName, async request =>
        {
            try
            {
                await request.WriteAsync(content.AsBuffer());
                await request.FlushAsync();
                request.Dispose();
            }
            catch (Exception)
            {
                request.FailAndClose(StreamedFileFailureMode.Failed);
            }
        }, null);
        await ShowAsync(window, file);
    }

    private static async Task ShowAsync(Window window, StorageFile file)
    {
        var handle = WindowNative.GetWindowHandle(window);
        var manager = DataTransferManagerInterop.GetForWindow(handle);
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void DataRequested(DataTransferManager sender, DataRequestedEventArgs args)
        {
            try
            {
                args.Request.Data.Properties.Title = file.Name;
                args.Request.Data.SetStorageItems(new IStorageItem[] { file });
                ready.TrySetResult();
            }
            catch (Exception error)
            {
                args.Request.FailWithDisplayText(error.Message);
                ready.TrySetException(error);
            }
        }
        manager.DataRequested += DataRequested;
        try
        {
            DataTransferManagerInterop.ShowShareUIForWindow(handle);
            await ready.Task.WaitAsync(TimeSpan.FromSeconds(30));
        }
        finally
        {
            manager.DataRequested -= DataRequested;
        }
    }
}
