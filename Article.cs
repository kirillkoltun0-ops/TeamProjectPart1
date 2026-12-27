using System;
using TeamProjectPart1;

enum Frequency 
{
  Weekly, 
  Monthly, 
  Yearly 
 }
class Article : IRateAndCopy
{
    public Person _Person { get; set; }
    public string Name { get; set; }
    public double Rate { get; set; }
   
   public Article(Person person, string name, double rate)
    {
        _Person = person;
        Name = name;
        Rate = rate;
    }
    public Article() : this(new Person("Неизвестно", "Неизвестно", DateTime.MinValue), "Неизвестно", 0.0)
    {

    }
    public override string ToString()
    {
        return $"Автор:{_Person} Имя: {Name} Рейтинг{Rate}";
    }

    public double Rating { get { return Rate; } }
    public virtual object DeepCopy()
    {
        return new Article(_Person == null ? null : (Person)_Person.DeepCopy(), Name, Rate);
    }

}
