namespace ConsoleApp6;

class Program
{
    static void Main(string[] args)
    {
        var UniMember1 = new UniversityMember("Nazar", "0");
        var Professor1 = new Professor("Yuriy", "1");
        Professor1.ConductReasearch("Astronomy");
        Professor1.PerformDuties();
        var UndergraduateStudent1 = new UndergraduateStudent("Maksym", "2");
        UndergraduateStudent1.PerformDuties();
        var GraduateStudent1 = new GraduateStudent("Tymofii", "3");
        GraduateStudent1.PerformDuties();
        var UniversityRegistery1 = new UniversityRegistery();
        UniversityRegistery1.AddMember(UniMember1);
        UniversityRegistery1.AddMember(Professor1);
        UniversityRegistery1.AddMember(GraduateStudent1);
        UniversityRegistery1.AddMember(UndergraduateStudent1);
        UniversityRegistery1.ExecuteAllDuties();
        Console.WriteLine($"{UniversityRegistery1.GetMemberStatistics()}");
    }
}