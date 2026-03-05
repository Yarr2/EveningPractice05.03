namespace EveningPractice05._03;

public class UniversityRegistry
{
    private List<UniversityMember> _members = new List<UniversityMember>();

    public void AddMember(UniversityMember member)
    {
        _members.Add(member);
    }

    public void ExecuteAllDuties()
    {
        foreach (UniversityMember member in _members)
        {
            member.PerformDuties();
        }
    }

    public void GetMemberStatistic()
    {
        Console.WriteLine("New statistic part ------------------");
        foreach (UniversityMember member in _members)
        {
            member.ShowStatistic();
        }
    }
}