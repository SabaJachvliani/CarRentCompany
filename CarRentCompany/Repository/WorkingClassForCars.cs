using CarRentCompany.CarModels;
using CarRentCompany.Interfaces;

namespace CarRentCompany.Repository
{
    public class WorkingClassForCars : IRentalCars
    {
        private List<RentalCars> users = new List<RentalCars>();

        private int nextId = 1;

        public string CreateCar(RentalCars cars)

        {
            cars.carId = nextId++;
            users.Add(cars);
            return cars.CarVin;
        }

        public RentalCars GetCarById(string carVin)

        {
            var rentalCars = users.FirstOrDefault(x => x.CarVin == carVin);
            if (rentalCars == null) throw new Exception("ther is no such car");
            return rentalCars;

        }

        public List<RentalCars> GetRentalCarList()
        {
            var carList = users.ToList();
            return carList;
        }

        public string DelateRentalCar(int id)
        {
            var car = users.FirstOrDefault(x => x.carId == id);
            if (car == null)
            {
                throw new Exception("there is no such car");
            }

            users.Remove(car);
            return " car has been deleted";

        }

        public RentalCars UpdateCars(RentalCars car)
        {
            var currentCar = users.FirstOrDefault(x => x.CarVin == car.CarVin);

            currentCar = car;
            

            return currentCar;
        }

    }

}

