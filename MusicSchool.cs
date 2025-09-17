namespace Oefeningen_klassendiagrammen_en_muziekschool;

public class MusicSchool
{
    private List<SeriesOfLessons> _LessonSeries;

    public MusicSchool()
    {
        this._LessonSeries = new List<SeriesOfLessons>();   
    }

    public void AddLesson(SeriesOfLessons l)
    {
        if (this._LessonSeries.Count < 5)
        {
            this._LessonSeries.Add(l);  
        }
        else
        {
            Console.WriteLine("De muziek school kan max 5 lessen aanbieden.");
        }
    }

    public void ShowAllLessons()
    {
        foreach (SeriesOfLessons l in this._LessonSeries)
        {
            Console.WriteLine(l);
        }
    }
}