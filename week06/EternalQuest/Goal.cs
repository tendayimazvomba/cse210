public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    protected string GetDescription()
    {
        return _description;
    }

    protected int GetPoints()
    {
        return _points;
    }

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public virtual string GetDetailsString()
    {
        string status;

        if (IsComplete())
        {
            status = "[X]";
        }

        else
        {
            status = "[ ]";
        }

        return $"{status} {_shortName} ({_description})";
    }

    public abstract string GetStringRepresentation();
}