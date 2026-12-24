using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;


class Magazine
{
    private string JName;
    private Frequency Inf;
    private DateTime Date;
    private int Tiraj;
    private Article[] Articles;
    public Magazine(string Jname,Frequency inf,DateTime date,int tiraj, Article[] articles)
    {
        JName=Jname;
        Inf=inf;
        Date=date;
        Tiraj=tiraj;
        Articles=articles;
    }
    public Magazine() : this("Неизвестно", Frequency.Monthly, DateTime.Now, 0, Array.Empty<Article>())
    {
    }
    public string Name
    {
        get { return JName; }
        set { JName = value; }
    }

    public Frequency FrequencyInfo
    {
        get{ return Inf; }
        set{ Inf = value; }
    }

    public DateTime ReleaseDate
    {
        get { return Date; }
        set { Date = value; }
    }

    public int Circulation
    {
        get { return Tiraj; }
        set { Tiraj = value; }
    }

    public Article[] ArticleList
    {
        get { return Articles; }
        set { Articles = value; }
    }
    public double AverageRating
    {
        get
        {
            if (Articles == null || Articles.Length == 0)
                return 0.0;

            return Articles.Average(a => a.Rate);
        }
    }

    public bool this[Frequency frequency] => FrequencyInfo == frequency;

    public void AddArticles(params Article[] articles)
    {
        if (articles == null)
            throw new ArgumentNullException(nameof(articles));

        ArticleList = (ArticleList ?? Array.Empty<Article>()).Concat(articles).ToArray();
    }

    public virtual string ToShortString()
    {
        return $"Журнал «{Name}», периодичность: {FrequencyInfo}, дата: {ReleaseDate:dd.MM.yyyy}, " +
               $"тираж: {Circulation}, средний рейтинг: {AverageRating:F2}";
    }

    public override string ToString()
    {
        var text = new StringBuilder(ToShortString());
        if (ArticleList == null || ArticleList.Length == 0)
            return text.AppendLine().Append("Статей нет").ToString();

        foreach (Article article in ArticleList)
            text.AppendLine().Append($"  «{article.Name}», {article._Person}, рейтинг: {article.Rate:F2}");

        return text.ToString();
    }
}
