// Represents one word in a scripture. It can be shown or hidden.
public class Word
{
    private string _text;
    private bool _isHidden;

    public Word(string text)
    {
        _text = text;
        _isHidden = false;
    }

    public void Hide()
    {
        _isHidden = true;
    }

    public bool IsHidden()
    {
        return _isHidden;
    }

    public string GetDisplayText()
    {
        if (_isHidden)
        {
            // Show underscores the same length as the word so the shape stays visible.
            return new string('_', _text.Length);
        }
        return _text;
    }
}