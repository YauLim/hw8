public interface IBeverage
{
    string GetDescription();
    double Cost();
}

public class Espresso : IBeverage
{
    public string GetDescription() => "Эспрессо";
    public double Cost() => 400; 
}

public class Tea : IBeverage
{
    public string GetDescription() => "Чай";
    public double Cost() => 250; 
}

public class Latte : IBeverage
{
    public string GetDescription() => "Латте";
    public double Cost() => 600; 
}

public class Mocha : IBeverage
{
    public string GetDescription() => "Мокка";
    public double Cost() => 650; 
}

public abstract class BeverageDecorator : IBeverage
{
    protected IBeverage _beverage;
    public BeverageDecorator(IBeverage beverage) => _beverage = beverage;

    public virtual string GetDescription() => _beverage.GetDescription();
    public virtual double Cost() => _beverage.Cost();
}

public class Milk : BeverageDecorator
{
    public Milk(IBeverage b) : base(b) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Молоко";
    public override double Cost() => _beverage.Cost() + 150; 
}

public class Sugar : BeverageDecorator
{
    public Sugar(IBeverage b) : base(b) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Сахар";
    public override double Cost() => _beverage.Cost() + 50; 
}

public class WhippedCream : BeverageDecorator
{
    public WhippedCream(IBeverage b) : base(b) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Взбитые сливки";
    public override double Cost() => _beverage.Cost() + 200; 
}

public class CaramelSyrup : BeverageDecorator
{
    public CaramelSyrup(IBeverage b) : base(b) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Карамельный сироп";
    public override double Cost() => _beverage.Cost() + 120; 
}

public class ChocolateSyrup : BeverageDecorator
{
    public ChocolateSyrup(IBeverage b) : base(b) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Шоколадный сироп";
    public override double Cost() => _beverage.Cost() + 140; 
}

public class Program
{
    static void Main(string[] args)
    {

        IBeverage order1 = new Espresso();
        order1 = new Milk(order1);
        order1 = new Sugar(order1);
        PrintOrder(order1);

        IBeverage order2 = new Latte();
        order2 = new WhippedCream(order2);
        order2 = new CaramelSyrup(order2);
        PrintOrder(order2);

        IBeverage order3 = new Mocha();
        order3 = new Milk(order3);
        order3 = new ChocolateSyrup(order3);
        order3 = new Sugar(order3);
        PrintOrder(order3);

    }

    private static void PrintOrder(IBeverage beverage)
    {
        Console.WriteLine($"{beverage.GetDescription()} = {beverage.Cost()}");
    }
}