namespace EveningPractice05._03;

class Program
{
    static void Main(string[] args)
    {
        UniversityRegistry registry = new UniversityRegistry();
        Professor prof = new Professor("Vadym", "101");
        UndergraduateStudent undergraduateStudent = new UndergraduateStudent("Anna","123");
        GraduateStudent graduateStudent = new GraduateStudent("Mykola", "111");
        
        registry.AddMember(prof);
        registry.AddMember(undergraduateStudent);
        registry.AddMember(graduateStudent);
        
        registry.ExecuteAllDuties();
        registry.GetMemberStatistic();
        prof.ConductResearch("Brawl Stars");
        registry.ExecuteAllDuties();
        registry.GetMemberStatistic();
    }
}