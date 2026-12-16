using System;
using System.Collections.Generic;
using System.Text;

// Represents a scripture: a reference plus a list of words.
public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    private Random _random = new Random();

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = new List<Word>();

        foreach (string piece in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            _words.Add(new Word(piece));
        }
    }

    // Hides a random word. Per the core requirements, we may pick any word
    // at random, even one that is already hidden.
    public void HideRandomWord()
    {
        int index = _random.Next(_words.Count);
        _words[index].Hide();
    }

    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }
        return true;
    }

    public string GetDisplayText()
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(_reference.GetDisplayText());
        builder.Append(' ');

        for (int i = 0; i < _words.Count; i++)
        {
            builder.Append(_words[i].GetDisplayText());
            if (i < _words.Count - 1)
            {
                builder.Append(' ');
            }
        }

        return builder.ToString();
    }
}