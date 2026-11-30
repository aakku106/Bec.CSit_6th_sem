
var Cat = new Cat();
var rat = new Rat();
var ddog = new Dog();
Cat.cat = "cat";
ddog.dog = "dog";
rat.rat = "rat";
Console.WriteLine(Cat.cat);
Console.WriteLine(ddog.dog);
Console.WriteLine(rat.rat);
class Cat
{
    public string? cat;
}
class Dog
{
    public string? dog
    {
        get; set;
    }
}
class Rat
{
    private string? _rat;
    public string? rat
    {
        get { return _rat; }
        set { _rat = value; }
    }
}

