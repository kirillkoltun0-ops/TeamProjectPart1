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
    public Magazine() : this("Неизвестно", Frequency.Monthly, DateTime.Now, 0,new Article[0])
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

            return Articles.Average(a => a.Rating);
        }
    }
    public bool this[Frequency frequency]
{
    get { return Inf == frequency; }
}
public void AddArticles(params Article[] articles)
{
    Articles = Articles.Concat(articles).ToArray();
}
public override string ToString()
{
    return $"{JName} {Inf} {Date} {Tiraj} {string.Join<Article>(" ", Articles)}";
}

public virtual string ToShortString()
{
    return $"{JName} {Inf} {Date} {Tiraj} {AverageRating}";
}
}
