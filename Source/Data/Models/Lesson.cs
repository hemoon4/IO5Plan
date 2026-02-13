namespace Source.Data.Models;

public class Lesson
{
    public string SubjectName { get; set; } = string.Empty;
    public string Teacher { get; set; } = string.Empty;
    
    public int DurationInMinutes { get; set; } = 45;

    public Lesson(string subjectName, string teacher, int duration = 45)
    {
        if (duration <= 0) 
            throw new ArgumentException("Lesson duration must be above 0.");
            
        SubjectName = subjectName;
        Teacher = teacher;
        DurationInMinutes = duration;
    }
}