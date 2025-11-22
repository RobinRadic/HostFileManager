namespace HostFileManager.Models;

public class HostEntry
{
    public int LineNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsBlank { get; set; } = false;

    // CHANGE HERE: Use => to calculate the value dynamically
    public bool HasComment => !string.IsNullOrWhiteSpace(Comment);

    public string IpAddress { get; set; } = string.Empty;
    public string HostNames { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;


    // Helper to recreate the file line string
    public override string ToString()
    {
        if (IsBlank)
        {
            return string.Empty;
        }
        
        var prefix = IsActive ? "" : "# ";
        // Note: You might want to update this to include the comment if HasComment is true
        var commentSuffix = HasComment ? $" # {Comment}" : ""; 
        
        return $"{prefix}{IpAddress}\t{HostNames}{commentSuffix}";
    }
}