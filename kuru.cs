using System;

abstract class Vehicle
{
    public virtual void StartEngine()
    {
        Console.WriteLine("Vehicle engine started");
    }

    public abstract void Drive();
}

class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine starts quietly");
    }

    public override void Drive()
    {
        Console.WriteLine("Car is driving on the road");
    }
}

class Program
{
    static void Main()
    {
        Vehicle myVehicle = new Car();
        myVehicle.StartEngine();
        myVehicle.Drive();
    }
}
