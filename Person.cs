using System;

namespace exam;

public class Person
{
    private string name;
    private string addres;
    public Person(string Name, string Addres)
    {
        name = Name;
        addres = Addres;
    }
    public string GetName()
    {
        return name;
    }
    public string GetAddres()
    {
        return addres;
    }

    public void SetAdres(string addres)
    {
        this.addres = addres;
    }
    public override string ToString()
    {
        return $"Person[name = {name}], address = {addres}";
    }

}

 class Student : Person
{
    private string program;
    private int year;
    private double fee;
    public Student(string name, string addres, string program, int year, double fee) : base(name, addres)
    {
        this.program = program;
        this.year = year;
        this.fee = fee;
    }
    public string GetProgram()
    {
        return program;
    }
    public void SetProgram(string program)
    {
        this.program = program;
    }
    public int SetYear()
    {
        return year;
    }
    public void SetYear(int year)
    {
        this.year = year;
    }

    public double GetFee()
    {
        return fee;
    }
    public void SetFee(double fee)
    {
        this.fee = fee;
    }
    public override string ToString()
    {
        return $"Student[{base.ToString()}, name={program}, year={year}, fee={fee}]";
    }
}

class Stuff : Person
{
    private string school;
    private double pay;
    public Stuff(string name, string addres,string school, double pay)
    : base(name, addres)
    {
        this.school = school;
        this.pay = pay;
    }

    public string GetSchool()
    {
        return school;
    }
    public void SetSchool(string school)
    {
        this.school = school;
    }
    public double GetPay()
    {
        return pay;
    }
    public void SetPay(double pay)
    {
        this.pay = pay;
    }

    public override string ToString()
    {
        return $"Staff[Person{base.ToString}, school = {school}, pay = {pay}]";
    }

}
