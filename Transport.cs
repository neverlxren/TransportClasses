using System.Runtime.CompilerServices;
using TransportClasses;
namespace TransportClasses;

//--------------ABSCTRACT(TEMPLATE)------------------
public abstract class Transport
{
    protected string speedInKm; // per hour
    protected string transportType;
    private string price;


    protected string yearOfProduction; 
    protected string model; 
    
  //  public string fuel { get; set; } // литры топлвиа для заправки или электричество для зарядки
  
  public void Sell()
  {
      SellTransport();
  }

  protected virtual void SellTransport()
  {
      Console.WriteLine($"-------------------- \nBase info: {ShowInfo()}");
  }

  protected virtual string ShowInfo()
  {
      return $"\nSpeed: {speedInKm} \nPrice: {price} \nModel: {model}";
  }
  
  
}

//------------------CAR----------------
public class Car : Transport
{
    public decimal Fuel { get; set; }

    public Car(string model,decimal fuel, string speedInKm, string yearOfProduction)
    {
        this.model = model;
        this.speedInKm = speedInKm;
        Fuel = fuel;
        this.yearOfProduction = yearOfProduction;
    }

    protected override void SellTransport()
    {
        Console.WriteLine($"Selling auto.");
        base.SellTransport();
    }

    protected override string ShowInfo()
    {
        return base.ShowInfo() + $"Model {model} \nYear of Production : {yearOfProduction} \nSpeed/KM :{speedInKm}\nFuel: {Fuel} ";
    }
    
    
}


//----------------BIKE------------------

public class Bike : Transport
{
    public bool isElectrical { get; set; }

    public Bike(string model, string speedInKm, bool isElectrical, string yearOfProduction)
    {
        this.model = model;
        this.speedInKm = speedInKm;
        isElectrical = isElectrical;
        this.yearOfProduction = yearOfProduction;
    }

    protected override void SellTransport()
    {
        Console.WriteLine("selling bike.");
        base.SellTransport();
    }

    protected override string ShowInfo()
    {
        return base.ShowInfo() + $"Model {model}\nYear of Production: {yearOfProduction} \nSpeed/KM :{speedInKm} \nisElectrical {isElectrical}\n ";
    }
}

//-------------------Plane-------------

public class Plane : Transport
{
    public decimal Fuel { get; set; }

    public Plane(string model, string speedInKm, decimal fuel, string yearOfProduction)
    {
        this.model = model;
        this.speedInKm = speedInKm;
        Fuel = fuel;
        this.yearOfProduction = yearOfProduction;
    }
    
    protected override void SellTransport()
    {
        Console.WriteLine($"Selling plane.");
        base.SellTransport();
    }

    protected override string ShowInfo()
    {
        return base.ShowInfo() + $"Model {model}\nYear Of Production : {yearOfProduction} \nSpeed/KM :{speedInKm}\nFuel: {Fuel}";
    }
}



//TODO : car, bike, plane ++ abstract classes (animals -> birds & walking animals) methods: sounds, born, population, location of living, 