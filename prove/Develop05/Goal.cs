using System;

// base class that holds what every goal has in common.
public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public string GetName() { return _name; }
    public string GetDescription() { return _description; }
    public int GetPoints() { return _points; }

    // Each kind of goal records an event in its own way.
    public abstract int RecordEvent();

    // Each kind of goal looks different in the list.
    public abstract string GetDisplayString();

    // Each kind of goal is saved in its own format.
    public abstract string GetSaveString();
}