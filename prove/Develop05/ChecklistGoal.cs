using System;

// a goal that must be done a certain number of times, with a bonus at the end.
public class ChecklistGoal : Goal
{
    private int _timesCompleted;
    private int _targetCount;
    private int _bonusPoints;

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonusPoints, int timesCompleted = 0)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _bonusPoints = bonusPoints;
        _timesCompleted = timesCompleted;
    }

    public override int RecordEvent()
    {
        if (_timesCompleted >= _targetCount)
        {
            Console.WriteLine("This goal is already complete.");
            return 0;
        }

        _timesCompleted++;
        int points = GetPoints();

        if (_timesCompleted == _targetCount)
        {
            Console.WriteLine($"Bonus! You earned {_bonusPoints} extra points!");
            points += _bonusPoints;
        }
        return points;
    }

    public override string GetDisplayString()
    {
        string box = _timesCompleted >= _targetCount ? "[X]" : "[ ]";
        return $"{box} {GetName()} ({GetDescription()}) -- Completed {_timesCompleted}/{_targetCount} times";
    }

    public override string GetSaveString()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_targetCount}|{_bonusPoints}|{_timesCompleted}";
    }
}