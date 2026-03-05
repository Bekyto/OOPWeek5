namespace ConsoleApp6;

public class UniversityRegistery
{
    private List<UniversityMember> UniversityMembersList = new List<UniversityMember> { };

    public void AddMember(UniversityMember m)
    {
        UniversityMembersList.Add(m);
    }

    public void ExecuteAllDuties()
    {
        foreach (var universityMember in UniversityMembersList)
        {
            universityMember.PerformDuties();

        }
    }

    public int GetMemberStatistics()
    {
        int totalNumberOfActions = 0;
        foreach (var universityMember in UniversityMembersList)
        {
            Console.WriteLine($"{universityMember.Name}: did {universityMember.NumberOfActions} duties");
            totalNumberOfActions += universityMember.NumberOfActions;



        }

        return totalNumberOfActions;
    }
}    