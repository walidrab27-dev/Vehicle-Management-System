namespace Vehicle_Management_System
{
    public abstract class Vehicle
    {
        public string Brand;
        public string Model;
        protected int _year;
        public abstract void Drive();
        public abstract void Fuel();
        public abstract void Start();
        public abstract void Stop();
        public abstract void Refuel();
    }
    public class Car : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine("The car is driving.");
        }
        public override void Fuel()
        {
            Console.WriteLine("The car is being fueled.");
        }
        public override void Start()
        {
            Console.WriteLine("The car is starting.");
        }
        public override void Stop()
        {
            Console.WriteLine("The car is stopping.");
        }
        public override void Refuel()
        {
            Console.WriteLine("The car is refueling.");
        }
    }
    public class Motorcycle : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine("The motorcycle is driving.");
        }
        public override void Fuel()
        {
            Console.WriteLine("The motorcycle is being fueled.");
        }
        public override void Start()
        {
            Console.WriteLine("The motorcycle is starting.");
        }
        public override void Stop()
        {
            Console.WriteLine("The motorcycle is stopping.");
        }
        public override void Refuel()
        {
            Console.WriteLine("The motorcycle is refueling.");
        }
    }
    public class Plane : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine("The plane is flying.");
        }
        public override void Fuel()
        {
            Console.WriteLine("The plane is being fueled.");
        }
        public override void Start()
        {
            Console.WriteLine("The plane is starting.");
        }
        public override void Stop()
        {
            Console.WriteLine("The plane is stopping.");
        }
        public override void Refuel()
        {
            Console.WriteLine("The plane is refueling.");
        }
    }
    public class Ship : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine("The ship is sailing.");
        }
        public override void Fuel()
        {
            Console.WriteLine("The ship is being fueled.");
        }
        public override void Start()
        {
            Console.WriteLine("The ship is starting.");
        }
        public override void Stop()
        {
            Console.WriteLine("The ship is stopping.");
        }
        public override void Refuel()
        {
            Console.WriteLine("The ship is refueling.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            Motorcycle motorcycle = new Motorcycle();
            Plane plane = new Plane();
            Ship ship = new Ship();
            car.Drive();
            motorcycle.Drive();
            plane.Drive();
            ship.Drive();
        }
    }
}
