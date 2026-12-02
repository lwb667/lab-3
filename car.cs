using System;
namespace lab_5;
{
public class Car
{
	private string _brand;
	private double _fuel;
	private string _model;
	private double _probeg;
	public Car()
	{
		_brand = null;
		_fuel = 0.0;
		_probeg = 0.0;
			_model=null;
	}
	public Car(string brand, string model)
	{
		_brand=brand;
		_model = model;
	}
	public Car(string brand, string modelm double fuel, double probeg)
	{
		_fuel=fuel;
		_probeg=probeg;
		_brand = brand;
		_model=_model;
	}
	public void Refill(double litr)
	{
		if (litr > 0)
		{
			_fuel += litr;
				Console.WriteLine($"машина заправлена на{litr}");

		}
	}
	public void Dobeg(double distance)
	{
		distance = (_fuel * 10) / 100;
		if(_fuel>0)
		{
			_probeg += distance;
		}
	}
	public void PrintInformarion()
	{
		Console.WriteLine($"авто {_brand} {_model}, пробег{_probeg}, топливо{_fuel}");
	}
}
