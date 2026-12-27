using System;
using System.Collections;

class MagazineEnumerator : IEnumerator
{
    private ArrayList articles;
    private ArrayList editors;
    private int index = -1;
    public MagazineEnumerator(ArrayList articles, ArrayList editors)
    {
        this.articles = articles;
        this.editors = editors;
    }
    public object Current
    {
        get
        {
            if (index < 0 || index >= articles.Count) throw new InvalidOperationException();
            return articles[index];
        }
    }
    public bool MoveNext()
    {
        while (++index < articles.Count)
        {
            Article a = (Article)articles[index];
            if (!editors.Contains(a._Person)) return true;
        }
        return false;
    }
    public void Reset() { index = -1; }
}
