namespace HostFileManager.Models;

public class HostEntry
{
    public int LineNumber { get; set; }
    public bool IsActive { get; set; } = true; // True = active, False = commented out (#)
    public string IpAddress { get; set; } = string.Empty;
    public string HostNames { get; set; } = string.Empty;
    
    // Helper to recreate the file line string
    public override string ToString()
    {
        var prefix = IsActive ? "" : "# ";
        return $"{prefix}{IpAddress}\t{HostNames}";
    }
}