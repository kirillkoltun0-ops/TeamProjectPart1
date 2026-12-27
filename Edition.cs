using System;

class Edition
{
    protected string name;
    protected DateTime date;
    protected int circulation;
    public Edition(string name, DateTime date, int circulation)
    {
        Name = name;
        ReleaseDate = date;
        Circulation = circulation;
    }
    public Edition() : this("Неизвестно", DateTime.MinValue, 0) { }
    public string Name { get { return name; } set { name = value; } }
    public DateTime ReleaseDate { get { return date; } set { date = value; } }
    public int Circulation
    {
        get { return circulation; }
        set
        {
            if (value < 0) throw new ArgumentOutOfRangeException("value", "Тираж не может быть отрицательным");
            circulation = value;
        }
    }
    public virtual object DeepCopy() { return new Edition(name, date, circulation); }
    public override bool Equals(object obj)
    {
        if (!(obj is Edition)) return false;
        Edition other = (Edition)obj;
        return name == other.name && date == other.date && circulation == other.circulation;

    }
    public override int GetHashCode() { return name == null ? 0 : name.GetHashCode(); }
    public static bool operator ==(Edition left, Edition right)
    {
        return ReferenceEquals(left, right) || (!ReferenceEquals(left, null) && left.Equals(right));
    }
    public static bool operator !=(Edition left, Edition right) { return !(left == right); }
    public override string ToString() { return $"Название: {name}, дата: {date:d}, тираж: {circulation}"; }
}
