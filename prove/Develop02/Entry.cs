using System;
using System.Collections.Generic;
using System.Text;

class Entry
{
    public string _date;
    public string _prompt;
    public string _entryLog;
    public string _mood;

    public int GetWordCount()
    {
        if (string.IsNullOrWhiteSpace(_entryLog))
        {
            return 0;
        }

        string[] words = _entryLog.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length;
    }

    public void Display()
    {
        Console.WriteLine($"Date: {_date} | Mood: {_mood} | Words: {GetWordCount()}");
        Console.WriteLine($"Prompt: {_prompt}");
        Console.WriteLine($"Entry: {_entryLog}");
        Console.WriteLine();
    }

    public string ToCsvRow()
    {
        return $"{EscapeCsv(_date)},{EscapeCsv(_prompt)},{EscapeCsv(_entryLog)},{EscapeCsv(_mood)}";
    }

    public static Entry FromCsvRow(string csvLine)
    {
        string[] fields = ParseCsvLine(csvLine);
        Entry entry = new Entry
        {
            _date = fields.Length > 0 ? fields[0] : "",
            _prompt = fields.Length > 1 ? fields[1] : "",
            _entryLog = fields.Length > 2 ? fields[2] : "",
            _mood = fields.Length > 3 ? fields[3] : ""
        };
        return entry;
    }

    private static string EscapeCsv(string value)
    {
        string safeValue = value ?? "";
        string escaped = safeValue.Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }

    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        fields.Add(current.ToString());
        return fields.ToArray();
    }
}
