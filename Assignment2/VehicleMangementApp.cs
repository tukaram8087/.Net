namespace VehicleManagementApp
{

    internal class MainVehicle
    {
        static void Main(string[] args)
        {
            Vehicle car = new Car
            {
                RegistrationNumber = 1001,
                Brand = "Toyota",
                Model = "Corolla",
                Speed = 120,
                NumberOfDoors = 4
            };
            Vehicle bike = new Bike
            {
                RegistrationNumber = 2001,
                Brand = "Honda",
                Model = "CBR",
                Speed = 90
            };

            car.Start();
            car.DisplayDetails();
            car.Stop();

            Console.WriteLine();

            bike.Start();
            bike.DisplayDetails();
            bike.Stop();
        }
    }

   public interface Vehicle
   {
       int RegistrationNumber { get; set; }
       string Brand { get; set; }
       string Model { get; set; }
       decimal Speed { get; set; }

       void Start();
       void Stop();
       void DisplayDetails();
   }


    class Car : Vehicle
    {
        public int RegistrationNumber { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal Speed { get; set; }
        public int NumberOfDoors { get; set; }

        public void Start()
        {
            Console.WriteLine($"Car {RegistrationNumber} started.");
        }

        public void Stop()
        {
            Console.WriteLine($"Car {RegistrationNumber} stopped.");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Car: {Brand} {Model}, Registration: {RegistrationNumber}, Speed: {Speed}, Doors: {NumberOfDoors}");
        }
    }

    class Bike : Vehicle
    {
        public int RegistrationNumber { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal Speed { get; set; }

        public void Start()
        {
            Console.WriteLine($"Bike {RegistrationNumber} started.");
        }

        public void Stop()
        {
            Console.WriteLine($"Bike {RegistrationNumber} stopped.");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Bike: {Brand} {Model}, Registration: {RegistrationNumber}, Speed: {Speed}");
        }
    }







}