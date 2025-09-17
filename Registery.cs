namespace Oefeningen_klassendiagrammen_en_muziekschool;

public class Registery
{
    public static void Main()
    {
        MusicSchool school = new MusicSchool();
        List<SeriesOfLessons> seriesOfLessons = new List<SeriesOfLessons>();
        SeriesOfLessons sLessonsOne = new SeriesOfLessons
            ("Rap",
            12,
            startDate: new DateTime(2025,11,12),
            endDate: new DateTime(2025,11,20)
            );
        SeriesOfLessons sLessonTwo = new SeriesOfLessons
            (
                "Piano",
                20,
                startDate: new DateTime(2025,11,20),
                endDate: new DateTime(2025,11,30)
            );
        SeriesOfLessons sLessonThree = new SeriesOfLessons
        (
            "Guitar",
            10,
            startDate: new DateTime(2025,10,12),
            endDate: new DateTime(2025,10,30)
        );
        SeriesOfLessons sLessonFour = new SeriesOfLessons
        (
            "Drums",
            9,
            startDate: new DateTime(2025,12,11),
            endDate: new DateTime(2025,12,29)
        );
        SeriesOfLessons sLessonsFive = new SeriesOfLessons(
            title: "Zang",
            numberOfLessons: 18,
            startDate: new DateTime(2025, 9, 15),
            endDate: new DateTime(2026, 2, 15)
        );
        school.AddLesson(sLessonsOne);
        school.AddLesson(sLessonTwo);
        school.AddLesson(sLessonThree);
        school.AddLesson(sLessonFour);
        school.AddLesson(sLessonsFive);
        Teacher t1 = new Teacher();
        t1.setName("mevr.Blij");
        Teacher t2 = new Teacher();
        t2.setName("mevor.Hond");
        t1.assignLesson(sLessonFour);
        t2.assignLesson(sLessonsFive);
        
        Student st1 = new Student();
        st1.setName("John");
        Student st2 = new Student();
        st2.setName("Jane");
        st1.enrollLesson(sLessonFour);
        st2.enrollLesson(sLessonsFive);
        Console.WriteLine("Teachers");
        t1.showAssignments();
        t2.showAssignments();
        Console.WriteLine("Students");
        st1.showEnrollments();
        st2.showEnrollments();
        Console.WriteLine("Lessen reeksen in de school");
        school.ShowAllLessons();
    }
}