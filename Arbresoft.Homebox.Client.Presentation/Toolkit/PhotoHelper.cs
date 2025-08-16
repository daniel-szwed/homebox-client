namespace Arbresoft.Homebox.Client.Presentation.Toolkit;

public class PhotoHelper
{
    public static async Task<byte[]> TakePhotoAsync()
    {
        try
        {
            if (MediaPicker.Default.IsCaptureSupported)
            {
                var photo = await MediaPicker.Default.CapturePhotoAsync();

                if (photo != null)
                {
                    await using var stream = await photo.OpenReadAsync();

                    return await StreamToByteArrayAsync(stream);
                }
            }
            else
            {
                await SnackbarHelper.AlertAsync("Camera is unavailable.");
            }
        }
        catch (Exception ex)
        {
            await SnackbarHelper.AlertAsync(ex.Message);
        }

        return [];
    }
    
    private static async Task<byte[]> StreamToByteArrayAsync(Stream input)
    {
        using var memoryStream = new MemoryStream();
        await input.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }
}