using System;
using System.Collections.Generic;
using System.IO;

class Journal
{
    public List<Entry> _entries = new List<Entry>();

    public void AddEntry(Entry entry)
    {
        if (entry != null)
        {
            _entries.Add(entry);
        }
    }

    public void DisplayAll()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("No entries in the journal yet.\n");
            return;
        }

        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    public void SaveToFile(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Invalid filename.");
            return;
        }

        List<string> lines = new List<string>
        {
            "Date,Prompt,Entry,Mood"
        };

        foreach (Entry entry in _entries)
        {
            lines.Add(entry.ToCsvRow());
        }

        File.WriteAllLines(filename, lines);
        Console.WriteLine($"Saved {_entries.Count} entries to {filename}.");
    }

    public void LoadFromFile(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        List<Entry> loadedEntries = new List<Entry>();

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            // Skip header row if present
            if (i == 0 && line.StartsWith("Date,Prompt,Entry", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            loadedEntries.Add(Entry.FromCsvRow(line));
        }

        _entries = loadedEntries;
        Console.WriteLine($"Loaded {_entries.Count} entries from {filename}.");
    }
}
