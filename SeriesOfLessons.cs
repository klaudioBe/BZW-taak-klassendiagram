namespace Oefeningen_klassendiagrammen_en_muziekschool;

public class SeriesOfLessons
{
    private string title;
    private int NumberOfLessons;
    private DateTime  startDate;
    private DateTime endDate;

    public string getTitle()
    {
        return title;
    }

    public int getNumberOfLessons()
    {
        return NumberOfLessons;
    }
    public DateTime StartDate()
    {
        return startDate;
    }

    public DateTime EndDate()
    {
        return endDate;
    }

    public void setTitle(string title)
    {
        this.title = title;
    }

    public void setNumberOfLessons(int numberOfLessons)
    {
        this.NumberOfLessons = numberOfLessons;
    }

    public void setStartDate(DateTime startDate)
    {
        this.startDate = startDate;
    }

    public void setEndDate(DateTime endDate)
    {
        this.endDate = endDate;
    }

    public SeriesOfLessons(string title, int numberOfLessons, DateTime startDate, DateTime endDate)
    {
        this.title = title;
        this.NumberOfLessons = numberOfLessons;
        this.startDate = startDate;
        this.endDate = endDate;
        
    }
}