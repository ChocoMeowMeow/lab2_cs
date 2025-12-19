using System;
using Lab2;
namespace Lab2;

public class Pupil //материнский класс, в котором используется метод virtual для переопределения функций
{
    public virtual void Study()
    {
        Console.WriteLine("Ученик учится средне");
    }
    public virtual void Read()
    {
        Console.WriteLine("Ученик читает средне");
    }
    public virtual void Write()
    {
        Console.WriteLine("Ученик пишет средне");
    }
    public virtual void Relax()
    {
        Console.WriteLine("Ученик отдыхает средне");
    }
}
public class ExelentPupil : Pupil //дочерний класс, где метод override позволяет использовать переопределенные функции
{
    public override void Study()
    {
        Console.WriteLine("Ученик учится отлично");
    }
    public override void Read()
    {
        Console.WriteLine("Ученик читает отлично");
    }
    public override void Write()
    {
        Console.WriteLine("Ученик пишет отлично");
    }
    public override void Relax()
    {
        Console.WriteLine("Ученик отдыхает отлично");
    }
}
public class GoodPupil : Pupil
{
    public override void Study()
    {
        Console.WriteLine("Ученик учится хорошо");
    }
    public override void Read()
    {
        Console.WriteLine("Ученик читает хорошо");
    }
    public override void Write()
    {
        Console.WriteLine("Ученик пишет хорошо");
    }
    public override void Relax()
    {
        Console.WriteLine("Ученик отдыхает хорошо");
    }
}
public class BadPupil : Pupil
{
    public override void Study()
    {
        Console.WriteLine("Ученик учится плохо");
    }
    public override void Read()
    {
        Console.WriteLine("Ученик читает плохо");
    }
    public override void Write()
    {
        Console.WriteLine("Ученик пишет плохо");
    }
    public override void Relax()
    {
        Console.WriteLine("Ученик отдыхает плохо");
    }
}
public class ClassRoom
{
    private Pupil[] pupils;

    public ClassRoom(params Pupil[] pupils) //конструктор, где params позволяет передавать переменной количество аргументов
    {
        if (pupils.Length < 2 || pupils.Length > 4)
        {
            throw new ArgumentException("Класс должен содержать от 2 до 4 учеников");
        }
        this.pupils = new Pupil[4]; //создание массива с 4 учениками
        for (int i = 0; i < pupils.Length; i++)
        {
            this.pupils[i] = pupils[i];
        }
        for (int i = pupils.Length; i < 4; i++) //если передано меньше 4 учеников - заполнение обычными учениками
        {
            this.pupils[i] = new Pupil();
        }
    }
    public void ShowClassInfo()
    {
        for (int i = 0; i < pupils.Length; i++)
        {
            Console.WriteLine($"Ученик {i + 1}:");
            Console.Write("Учеба: "); pupils[i].Study();
            Console.Write("Чтение: "); pupils[i].Read();
            Console.Write("Письмо: "); pupils[i].Write();
            Console.Write("Отдых: "); pupils[i].Relax();
        }
    }
}

public class Vehicle  //2 задание
{
    private double x;
    private double y;
    private decimal price;
    private double speed;
    private int year;
    public Vehicle(double x, double y, decimal price, double speed, int year)
    {
        this.x = x;
        this.y = y;
        this.price = price;
        this.speed = speed;
        this.year = year;
    }
    public virtual void PrintInfo()
    {
        Console.WriteLine($"Координаты: ({x}, {y})");
        Console.WriteLine($"Цена: {price}");
        Console.WriteLine($"Скорость: {speed}");
        Console.WriteLine($"Год выпуска: {year}");
    }
}

public class Plane : Vehicle
{
    private double height;
    private int passangers;
    public Plane(double x, double y, decimal price, double speed, int year,
    double height, int passangers) : base(x, y, price, speed, year)
    {
        this.height = height;
        this.passangers = passangers;
    }
    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Высота: {height}");
        Console.WriteLine($"Пассажиры: {passangers}");
    }
}

public class Car : Vehicle
{
    public Car(double x, double y, decimal price, double speed, int year) : base(x, y, price, speed, year) { }
    public override void PrintInfo()
    {
        base.PrintInfo();
    }
}

public class Ship : Vehicle
{
    private string port;
    private int passangers;
    public Ship(double x, double y, decimal price, double speed, int year,
    string port, int passangers) : base(x, y, price, speed, year)
    {
        this.port = port;
        this.passangers = passangers;
    }
    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Порт: {port}");
        Console.WriteLine($"Пассажиры: {passangers}");
    }
}

public class DocumentWorker
{
    public virtual void OpenDocument() { Console.WriteLine("Документ открыт"); }
    public virtual void EditDocument() { Console.WriteLine("Редактирование документа доступно в версии Pro"); }
    public virtual void SaveDocument() { Console.WriteLine("Сохранение документа доступно в версии Pro"); }
}

public class ProDocumentWorker : DocumentWorker
{
    public override void EditDocument() { Console.WriteLine("Документ отредактирован"); }
    public override void SaveDocument() { Console.WriteLine("Сохранение документа доступно в версии Expert"); }
}

public class ExpertDocumentWorker : ProDocumentWorker
{
    public override void SaveDocument() { Console.WriteLine("Документ сохранен"); }
}



class Program
{
    static void Main()
    {
        ClassRoom classstud = new ClassRoom(new ExelentPupil(), new GoodPupil(), new BadPupil()); //тест 1 задания
        classstud.ShowClassInfo();

        Console.WriteLine();

        Vehicle[] vehicles = new Vehicle[] //тест 2 задания
        {
            new Plane(100.1, 200.5, 50000000m, 950, 2020, 15000, 200),
            new Car(50.5, 75.65, 2500000m, 180, 2022),
            new Ship(350.33, 667.6, 150000000m, 65, 2006, "Шанхай", 1500)
        };
        foreach (Vehicle veh in vehicles)
        {
            veh.PrintInfo();
        }

        Console.WriteLine();

        Console.Write("Введите код доступа: "); //тест 3 задания
        string code = Console.ReadLine();
        DocumentWorker doc;
        switch (code)
        {
            case "Pro":
                doc = new ProDocumentWorker();
                break;
            case "Expert":
                doc = new ExpertDocumentWorker();
                break;
            default:
                doc = new DocumentWorker();
                break;
        }
        doc.OpenDocument();
        doc.EditDocument();
        doc.SaveDocument();
    }
}
