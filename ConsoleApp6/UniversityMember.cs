namespace ConsoleApp6;

public class UniversityMember
{
    private string _name;
    public string Name
    {
        get => _name; 
        set => _name = string.IsNullOrEmpty(value) ?
            throw new Exception("Invalid Name") : value;
         }
    public string MemberId { get; }
    protected List<string> ActionLog;

    public UniversityMember(string name, string memberId)
    {
        this.Name = name;
        this.MemberId = memberId;
        ActionLog = new List<string>();
    }
    public int NumberOfActions => ActionLog.Count;

    public virtual void PerformDuties()
    {
        if (ActionLog.Count == 5)
        {
            throw new Exception("You have reached the daily limit");
        }

        foreach (var action in ActionLog)
        {
            Console.WriteLine($"{action}");
        }
        
    }

}