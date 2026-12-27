using System;

namespace TeamProjectPart1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Edition a = new Edition("Журнал", new DateTime(2026, 1, 1), 100);
            Edition b = new Edition("Журнал", new DateTime(2026, 1, 1), 100);
            Console.WriteLine("Ссылки равны: " + ReferenceEquals(a, b));
            Console.WriteLine("Объекты равны: " + (a == b));
            Console.WriteLine("Хэши: " + a.GetHashCode() + " " + b.GetHashCode());
            try { a.Circulation = -1; }
            catch (ArgumentOutOfRangeException e) { Console.WriteLine(e.Message); }
            
            Person editor = new Person("Anna", "Ivanova", new DateTime(1990, 1, 1));
            Person idle = new Person("Oleg", "Ivanov", new DateTime(1991, 1, 1));
            Person author = new Person("Ivan", "Petrov", new DateTime(1992, 1, 1));
            Magazine m = new Magazine("Science", Frequency.Monthly, new DateTime(2026, 1, 1), 1000);
            m.AddEditors(editor, idle);
            m.AddArticles(new Article(editor, "Space", 4.5), new Article(author, "Stars", 3));
            Console.WriteLine(m);
            Console.WriteLine(m.Edition);
            Magazine copy = (Magazine)m.DeepCopy();
            m.Name = "Changed";
            editor.FirstName = "Changed";
            Console.WriteLine(m);
            Console.WriteLine(copy);
            Console.WriteLine("Rating > 3.5:");
            foreach (Article x in m.ArticlesAbove(3.5)) Console.WriteLine(x);
            Console.WriteLine("Name contains Space:");
            foreach (Article x in m.ArticlesContaining("Space")) Console.WriteLine(x);
            Console.WriteLine("Authors outside editorial staff:");
            foreach (Article x in m) Console.WriteLine(x);
            Console.WriteLine("Articles by editors:");
            foreach (Article x in m.ArticlesByEditors()) Console.WriteLine(x);
            Console.WriteLine("Editors without articles:");
            foreach (Person x in m.EditorsWithoutArticles()) Console.WriteLine(x);


        }
    }
}
