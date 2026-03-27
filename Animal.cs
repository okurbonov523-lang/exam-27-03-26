using System;

namespace exam;

abstract class Animal
{
    protected string name;

    public Animal(string name)
    {
        this.name = name;
    }

    public abstract void Greets();
}

class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override void Greets()
    {
        Console.WriteLine("Meow");
    }
}

class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public override void Greets()
    {
        Console.WriteLine("Woof");
    }

    public void Greets(Dog another)
    {
        Console.WriteLine("Wooof");
    }
}

class BigDog : Dog
{
    public BigDog(string name) : base(name) { }

    public override void Greets()
    {
        Console.WriteLine("Woooof");
    }

    public void Greets(BigDog another)
    {
        Console.WriteLine(" Woooooooow");
    }
}
