namespace Oefeningen_klassendiagrammen_en_muziekschool;

public class Student
{
    private string name;
    private string email;
    private int followedLessons;
    private List<SeriesOfLessons> enrolledSeries = new List<SeriesOfLessons>();

    public string getName()
    {
        return name;
    }

    public string getEmail()
    {
        return email;
    }

    public int getFollowedLessons()
    {
        return followedLessons;
    }

    public void setName(string name)
    {
        this.name = name;
    }

    public void setEmail(string email)
    {
        this.email = email;
    }

    public void setFollowedLessons(int followedLessons)
    {
        this.followedLessons = followedLessons;
    }
    public void enrollLesson(SeriesOfLessons series)
    {
        enrolledSeries.Add(series);
        followedLessons++;
    }
    public void showEnrollments()
    {
        Console.WriteLine($"Leerling {name} volgt:");
        foreach (var s in enrolledSeries)
        {
            Console.WriteLine($"  - {s.getTitle()}");
        }
    }
}