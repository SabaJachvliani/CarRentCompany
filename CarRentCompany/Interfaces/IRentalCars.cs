using CarRentCompany.CarModels;

namespace CarRentCompany.Interfaces
{
    public interface IRentalCars
    {
        public string CreateCar(RentalCars cars);

        public RentalCars GetCarById(string carVin);

        public List<RentalCars> GetRentalCarList();

        public RentalCars UpdateCars(RentalCars car);

        public string DelateRentalCar(int id);

    }
}
