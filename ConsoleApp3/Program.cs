using System;

interface IParent
{
    string Info();
    double Metod1();
    double Metod2();
}

// Працівник на ставці
class Child1 : IParent
{
    public double pole1; // зарплата
    public double pole2; // премія

    public Child1(double salary)
    {
        pole1 = salary;
        pole2 = 0;
    }

    public double Metod1()
    {
        return pole1;
    }

    public double Metod2()
    {
        pole2 = pole1 * 0.25;
        return pole2;
    }

    public string Info()
    {
        return "На ставке: зарплата=" + pole1 + ", премия=" + pole2;
    }
}

// Працівник з погодинною оплатою
class Child2 : IParent
{
    public double pole1; // зарплата
    public double pole2; // премія
    public int pole3;    // кількість годин
    public double pole4; // вартість години

    public Child2(int hours, double priceHour)
    {
        pole1 = 0;
        pole2 = 0;
        pole3 = hours;
        pole4 = priceHour;
    }

    public double Metod1()
    {
        pole1 = pole3 * pole4;
        return pole1;
    }

    public double Metod2()
    {
        pole2 = 2000;
        return pole2;
    }

    public string Info()
    {
        return "Почасовик: количество часов=" + pole3 +
               ", стоимость часа=" + pole4 +
               ", зарплата=" + pole1 +
               ", премия=" + pole2;
    }
}

// Працівник на відсотку від продажів
class Child3 : IParent
{
    public double pole1; // зарплата
    public double pole2; // премія
    public double pole5; // сума продажу

    public Child3(double sales)
    {
        pole1 = 0;
        pole2 = 0;
        pole5 = sales;
    }

    public double Metod1()
    {
        pole1 = pole5 * 0.10;
        return pole1;
    }

    public double Metod2()
    {
        pole2 = pole1 * 0.20;
        return pole2;
    }

    public string Info()
    {
        return "На проценте: сумма продаж=" + pole5 +
               ", зарплата=" + pole1 +
               ", премия=" + pole2;
    }
}

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        for (int i = 0; i < 5; i++)
        {
            int type = rnd.Next(1, 4);

            IParent obj;

            if (type == 1)
            {
                double salary = rnd.Next(3000, 7000);
                obj = new Child1(salary);
            }
            else if (type == 2)
            {
                int hours = rnd.Next(80, 201);
                double priceHour = rnd.Next(100, 501);
                obj = new Child2(hours, priceHour);
            }
            else
            {
                double sales = rnd.Next(10000, 50000);
                obj = new Child3(sales);
            }

            obj.Metod1();
            obj.Metod2();

            Console.WriteLine(obj.Info());
        }

        Console.ReadKey();
    }
}