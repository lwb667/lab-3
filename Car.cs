using System;
using System.Diagnostics.Metrics;
namespace lab_5
{
public class Car
{
    private string _brand;
    private double _fuel;
    private string _model;
    private double _probeg;

    public static int counter = 0;

    private void inc(){ counter++; }

    public Car()
    {
        _brand = null;
        _fuel = 0.0;
        _probeg = 0.0;
        _model = null;
            inc();
    }
    public Car(string brand, string model)
    {
        _brand = brand;
        _model = model;
            inc();
    }
    public Car(string brand, string model, double fuel, double probeg)
    {
        _fuel = fuel;
        _probeg = probeg;
        _brand = brand;
        _model = model;
            inc();
    }
    public void Refill(double litr)
    {
        if (litr > 0)
        {
            _fuel += litr;
            Console.WriteLine($"машина заправлена на {litr}");

        }
    }
    public void Dobeg(double distance)
    {
        distance = (_fuel * 10) / 100;
        if (_fuel > 0)
        {
            _probeg += distance;
        }
    }
    public void PrintInformarion()
    {
        Console.WriteLine($"авто {_brand} {_model}, пробег {_probeg}, топливо {_fuel}");
    }
}

}
