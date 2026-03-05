namespace ConsoleApp6;

public class Professor : UniversityMember
{
    public Professor(string name, string memberId ) : base(name, memberId) { }
    public override void PerformDuties()
    {
        ActionLog.Add("Lecture delivered");
        base.PerformDuties();
    }

    public void ConductReasearch(string topic)
    {
        ActionLog.Add("Conducting reasearch");
        Console.WriteLine("Conducting reasearch");
    }
}