namespace Oefeningen_klassendiagrammen_en_muziekschool;

public class Teacher
{
    private string name;
    private string email;
    private int lessonsGiven;
    private List<SeriesOfLessons> givenSeries = new List<SeriesOfLessons>();

    public string getName()
    {
        return name;
    }

    public string getEmail()
    {
        return email;
    }

    public int getLessonsGiven()
    {
        return lessonsGiven;
    }

    public void setName(string name)
    {
        this.name = name;
    }

    public void setEmail(string email)
    {
        this.email = email;
    }

    public void setLessonsGiven(int lessonsGiven)
    {
        this.lessonsGiven = lessonsGiven;
    }
    public void assignLesson(SeriesOfLessons series)
    {
        if (givenSeries.Count < 2)
        {
            givenSeries.Add(series);
            lessonsGiven++;
        }
        else
        {
            Console.WriteLine($"{name} kan maximum 2 lessenreeksen geven.");
        }
    }

    public void showAssignments()
    {
        Console.WriteLine($"Leerkracht {name} geeft:");
        foreach (var s in givenSeries)
        { 
            Console.WriteLine($"  - {s.getTitle()}");

        }
    }
    
}