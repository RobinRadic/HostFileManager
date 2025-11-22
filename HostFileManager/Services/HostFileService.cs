using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HostFileManager.Models;

namespace HostFileManager.Services;

public class HostFileService
{
    // Detects OS to find the correct path
    private readonly string _path = Environment.OSVersion.Platform == PlatformID.Unix 
        ? "/etc/hosts" 
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"drivers\etc\hosts");

    public List<HostEntry> LoadHosts()
    {
        var entries = new List<HostEntry>();
        if (!File.Exists(_path)) return entries;

        var lines = File.ReadAllLines(_path);

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            bool isActive = !line.StartsWith("#");
            
            // Remove comment hash for parsing if it exists
            var parseableLine = line.TrimStart('#', ' ').Trim();
            
            // Split by whitespace (tabs or spaces)
            var parts = parseableLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 2)
            {
                entries.Add(new HostEntry
                {
                    LineNumber = i + 1,
                    IsActive = isActive,
                    IpAddress = parts[0], // First part is IP
                    HostNames = string.Join(" ", parts.Skip(1)) // Rest are hosts
                });
            }
        }
        return entries;
    }
    public string GenerateHostFileContent(IEnumerable<HostEntry> entries)
    {
        var sb = new System.Text.StringBuilder();
        
        // Add header
        sb.AppendLine($"# Modified by HostFileManager at {DateTime.Now}");

        foreach (var entry in entries)
        {
            sb.AppendLine(entry.ToString());
        }

        return sb.ToString();
    }

    public void SaveHosts(IEnumerable<HostEntry> entries)
    {
        var content = GenerateHostFileContent(entries);
        // Write the string to the file
        File.WriteAllText(_path, content);
    }
}