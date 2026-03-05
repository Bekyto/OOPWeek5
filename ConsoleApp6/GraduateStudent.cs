namespace ConsoleApp6;

public class GraduateStudent : UndergraduateStudent
{
    public GraduateStudent(string name, string memberId ) : base(name, memberId) { }

    public override void PerformDuties()
    {
        ActionLog.Add("Thesis reasearch update");
        base.PerformDuties();
    }
}