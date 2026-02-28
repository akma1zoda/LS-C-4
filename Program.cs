// using System.Net.NetworkInformation;

// Shape rectangle = new Rectangle(5,32);
// Shape cirle = new Cirle(4);
// System.Console.WriteLine(rectangle.CalculateArea());
// System.Console.WriteLine(cirle.CalculateArea());
// public abstract class Shape
// {
//     public abstract double CalculateArea();
//     public virtual string PrintDescription()
//     {
//         return $"It's Shape object!";
//     }
// }

// class Rectangle : Shape
// {
//     double _length;
//     double _width;
//     public Rectangle(double length, double width)
//     {
//         _length = length;
//         _width = width;
//     }
//     public override double CalculateArea()
//     {
//         return _length * _width;
//     }

//     public override string PrintDescription()
//     {
//         return "It's Rectangle object!";
//     }
// }

// public class Cirle : Shape
// {
//     double _radius;
//     public double _pi = 3.14;
//     public Cirle(double radius)
//     {
//         _radius = radius;
//     }
//     public override double CalculateArea()
//     {
//         return _pi * (_radius*_radius);
//     }
//     public override string PrintDescription()
//     {
//         return $"It's Circle object!";
//     }
// }

//Home Task
//Home Task
//Home Task

// //Task 1
// Person person =new Person();
// Student student = new Student();
// Teacher teacher = new Teacher();
// student.SetAge(19);
// person.Greet();
// person.Greet();
// System.Console.WriteLine(student.ShowAge());
// student.Study();
// person.Greet();
// teacher.Explain();

// class Person
// {
//     public int _age;
//     public void Greet()
//     {
//         System.Console.WriteLine("Hello!");
//     }
//     public void SetAge(int age)
//     {
//        _age = age;  
//     } 
// }

// class Student : Person
// {


//     public void Study()
//     {
//         System.Console.WriteLine("I'm studing!");
//     }
//     public string ShowAge()
//     {
//         return $"My age is {_age} years old!";
//     }
// }

// class Teacher : Person
// {
//     public void Explain()
//     {
//         System.Console.WriteLine("I'm explaning!");
//     }
// }

//Task 2

// class Shape
// {
//     string _color;
//     public Shape(string color)
//     {
//         _color = color;
//     }
// }

// class Rectangle : Shape
// {

//     double _length;
//     double _width;
//     public Rectangle(string color,double length, double width) 
//     : base(color)
//     {
//         _length = length;
//         _width = width;
//     }
// }

// class Circle : Shape
// {
//     double _radius;
//     public Circle(string color, double radius) 
//     : base(color)
//     {
//         _radius = radius;
//     }

// }

//TAsk 3

interface IDevice
{
    void TurnOn();
    void TurnOff();
}

class Lamp : IDevice
{
    public void TurnOn()
    {
        System.Console.WriteLine("it's on");
    }
    public void TurnOff()
    {
        System.Console.WriteLine("it's off");
    }
}
class Thermostat : IDevice
{
    public void TurnOn()
    {
        System.Console.WriteLine("it's on");
    }
    public void TurnOff()
    {
        System.Console.WriteLine("it's off");
    }
}