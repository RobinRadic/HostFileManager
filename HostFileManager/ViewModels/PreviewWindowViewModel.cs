namespace HostFileManager.ViewModels;

public class PreviewWindowViewModel : ViewModelBase
{
// We use a property to hold the text
    public string FileContent { get; }

    public PreviewWindowViewModel(string content)
    {
        FileContent = content;
    }
}