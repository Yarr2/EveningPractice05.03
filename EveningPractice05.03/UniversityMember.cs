namespace EveningPractice05._03;

public class UniversityMember
{
    private string _name;

    public string Name
    {
        get => _name;
        set => _name = value ?? throw new Exception("Name can't be null");
    }

    private string _memberId;

    public string MemberId
    {
        get => _memberId;
        private set => _memberId = value ?? throw new Exception("Id can't be null");
    }

    protected List<string> ActionLog = new List<string>();

    public UniversityMember(string name, string memberId)
    {
        Name = name;
        MemberId = memberId;
    }

    public virtual void PerformDuties()
    {
        if (ActionLog.Count >= 5)
        {
            throw new Exception("Already reached daily limit of tasks");
        }
    }

    public void ShowStatistic()
    {
        Console.WriteLine(Name);
        foreach (string action in ActionLog)
        {
            Console.WriteLine(action);
        }
    }
    
    
}