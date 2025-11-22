using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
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
            var line = lines[i];

            if (string.IsNullOrWhiteSpace(line))
            {
                entries.Add(new HostEntry
                {
                    LineNumber = i + 1, 
                    IsBlank = true
                });
                continue;
            }

            var trimmedLine = line.Trim();
            var entry = new HostEntry
            {
                LineNumber = i + 1,
                IsActive = !trimmedLine.StartsWith("#")
            };

            var parseableLine = trimmedLine.TrimStart('#').Trim();

            string contentPart;
            string commentPart = string.Empty;

            int commentIndex = parseableLine.IndexOf('#');
            if (commentIndex != -1)
            {
                contentPart = parseableLine.Substring(0, commentIndex).Trim();
                commentPart = parseableLine.Substring(commentIndex + 1).Trim();
            }
            else
            {
                contentPart = parseableLine;
            }

            var parts = contentPart.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length > 0 && IPAddress.TryParse(parts[0], out _))
            {
                entry.IpAddress = parts[0];
                if (parts.Length > 1)
                {
                    entry.HostNames = string.Join(" ", parts.Skip(1));
                }
                entry.Comment = commentPart;
            }
            else
            {
                // Not a valid host entry, treat the whole line as a comment (if it's not blank)
                entry.IsActive = false;
                entry.Comment = parseableLine;
            }
            
            entries.Add(entry);
        }
        return entries;
    }
    
    public string GenerateHostFileContent(IEnumerable<HostEntry> entries)
    {
        var sb = new System.Text.StringBuilder();
        
        // Add header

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
        //File.WriteAllText(_path, content);
    }
}