using System.Xml.Schema;

namespace EveningPractice05._03;

public class Professor : UniversityMember
{
    public Professor(string name, string memberID) : base
        (name, memberID) { }

    public override void PerformDuties()
    {
        base.PerformDuties();
        ActionLog.Add("Lecture delivered");
    }

    public void ConductResearch(string topic)
    {
        base.PerformDuties();
        ActionLog.Add($"Researched {topic}");
    }
}