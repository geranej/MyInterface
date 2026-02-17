using System;

namespace MyInterface
{
    interface IVehicle
    {
        //Properties
        public int ModelYear { get; set; }
        public string ModelName { get; set; }
        public string ManufacturerName { get; set; }

        //Methods
        public string BasicModelInfo();
    }
    class Program
    {
        class Car : IVehicle
        {
            public int ModelYear { get; set; }
            public string ModelName{ get; set; }
            public string ManufacturerName { get; set; }
            public string CarType { get; set; }
            public int FuelEfficiencyMPG { get; set; }
            public Car()
            {
                ModelYear = 0;
                ModelName = string.Empty;
                ManufacturerName = string.Empty;
                CarType = string.Empty;
                FuelEfficiencyMPG = 0;
            }
            public Car(int modelyear, string modelName, string manufacturerName, string carType, int fuelEfficiencyMPG)
            {
                ModelYear = modelyear;
                ModelName = modelName;
                ManufacturerName = manufacturerName;
                CarType = carType;
                FuelEfficiencyMPG = fuelEfficiencyMPG;
            }
            
            public string BasicModelInfo()
            {
                return ModelYear + " " + ManufacturerName+ " " + ModelName;
            }
            public void DisplayClub(Car car)
            {
                string carModel = car.BasicModelInfo();
                Console.WriteLine($"Model: {carModel} \nBody Type: {car.CarType} \nFuel Efficiency: {car.FuelEfficiencyMPG} MPG");
            }
        }

        static void Main(string[] args)
        {
            Car cadillac = new Car(1972, "El Dorado", "Cadillac", "Luxury Sedan", 10);
            cadillac.DisplayClub(cadillac);

        }
    }
}