using System;
using System.Collections;
using TeamProjectPart1;

class Magazine : Edition, IRateAndCopy, IEnumerable
{
    private Frequency frequency;
    private ArrayList articles = new ArrayList();
    private ArrayList editors = new ArrayList();

    public Magazine(string name, Frequency frequency, DateTime date, int circulation)
        : base(name, date, circulation)
    {
        this.frequency = frequency;
    }

    public Magazine() : this("Unknown", Frequency.Monthly, DateTime.Now, 0)
    {
    }

    public Magazine(string name, Frequency frequency, DateTime date,
                    int circulation, Article[] items)
        : this(name, frequency, date, circulation)
    {
        AddArticles(items);
    }

    public Frequency FrequencyInfo
    {
        get { return frequency; }
        set { frequency = value; }
    }

    public ArrayList ArticleList
    {
        get { return articles; }
        set { articles = value; }
    }

    public ArrayList EditorList
    {
        get { return editors; }
        set { editors = value; }
    }

    public bool this[Frequency requestedFrequency]
    {
        get { return frequency == requestedFrequency; }
    }

    public double AverageRating
    {
        get
        {
            if (articles.Count == 0)
            {
                return 0;
            }

            double sum = 0;
            foreach (Article article in articles)
            {
                sum += article.Rate;
            }

            return sum / articles.Count;
        }
    }

    public double Rating
    {
        get { return AverageRating; }
    }

    public void AddArticles(params Article[] newArticles)
    {
        articles.AddRange(newArticles);
    }

    public void AddEditors(params Person[] newEditors)
    {
        editors.AddRange(newEditors);
    }

    public Edition Edition
    {
        get
        {
            return new Edition(Name, ReleaseDate, Circulation);
        }
        set
        {
            Name = value.Name;
            ReleaseDate = value.ReleaseDate;
            Circulation = value.Circulation;
        }
    }

    public virtual string ToShortString()
    {
        string result = base.ToString();
        result += " Frequency: " + frequency;
        result += " Average rating: " + AverageRating;
        return result;
    }

    public override string ToString()
    {
        string result = ToShortString();

        result += "\nArticles:";
        foreach (Article article in articles)
        {
            result += "\n" + article;
        }

        result += "\nEditors:";
        foreach (Person editor in editors)
        {
            result += "\n" + editor;
        }

        return result;
    }

    public override object DeepCopy()
    {
        Magazine copy = new Magazine(Name, frequency, ReleaseDate, Circulation);

        foreach (Article article in articles)
        {
            copy.articles.Add(article.DeepCopy());
        }

        foreach (Person editor in editors)
        {
            copy.editors.Add(editor.DeepCopy());
        }

        return copy;
    }

    public IEnumerable ArticlesAbove(double rating)
    {
        foreach (Article article in articles)
        {
            if (article.Rate > rating)
            {
                yield return article;
            }
        }
    }

    public IEnumerable ArticlesContaining(string text)
    {
        foreach (Article article in articles)
        {
            if (article.Name != null && article.Name.Contains(text))
            {
                yield return article;
            }
        }
    }

    public IEnumerable ArticlesByEditors()
    {
        foreach (Article article in articles)
        {
            if (editors.Contains(article._Person))
            {
                yield return article;
            }
        }
    }

    private bool HasArticles(Person editor)
    {
        foreach (Article article in articles)
        {
            if (article._Person == editor)
            {
                return true;
            }
        }

        return false;
    }

    public IEnumerable EditorsWithoutArticles()
    {
        foreach (Person editor in editors)
        {
            if (!HasArticles(editor))
            {
                yield return editor;
            }
        }
    }

    public IEnumerator GetEnumerator()
    {
        return new MagazineEnumerator(articles, editors);
    }
}
