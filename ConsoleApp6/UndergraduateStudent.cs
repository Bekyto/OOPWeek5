namespace ConsoleApp6;

public class UndergraduateStudent : UniversityMember
{
    public UndergraduateStudent(string name, string memberId ) : base(name, memberId) { }
    public override void PerformDuties()
    {
        ActionLog.Add("Lab work completed");
        base.PerformDuties();
    }
}