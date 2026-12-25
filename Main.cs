using System;

class Program
{
    static void Main(string[] args)
    {
        Magazine magazine = new Magazine();
        Console.WriteLine(magazine.ToShortString());

        Console.WriteLine(magazine[Frequency.Weekly]);
        Console.WriteLine(magazine[Frequency.Monthly]);
        Console.WriteLine(magazine[Frequency.Yearly]);

        Person p1 = new Person("Иван", "Иванов", new DateTime(2026, 5, 22));
        Person p2 = new Person("Петр", "Петров", new DateTime(2025, 3, 25));

        Article a1 = new Article(p1, "Физика", 4.5);
        Article a2 = new Article(p2, "Химия", 4.8);

        magazine.Name = "Наука и жизнь";
        magazine.FrequencyInfo = Frequency.Weekly;
        magazine.ReleaseDate = new DateTime(2025, 5, 10);
        magazine.Circulation = 5000;
        magazine.ArticleList = new Article[] { a1, a2 };

        Console.WriteLine(magazine.ToString());

        Article a3 = new Article(p1, "Математика", 4.7);
        Article a4 = new Article(p2, "Информатика", 4.9);

        magazine.AddArticles(a3, a4);

        Console.WriteLine(magazine.ToString());
    }
}
