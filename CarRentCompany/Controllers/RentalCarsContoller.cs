using CarRentCompany.CarModels;
using CarRentCompany.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace CarRentCompany.Controllers
{
    [ApiController]
    [Route("RentaCars")]
    public class RentalCarsContoller : ControllerBase
    {        
        private readonly IRentalCars _userDb;
        public RentalCarsContoller(IRentalCars userDb)
        {
            _userDb = userDb;
        }

        [HttpPost]
        public string Create([FromBody] RentalCars car)
        {
            var carVin = _userDb.CreateCar(car);
            return carVin;
        }

        [HttpGet]
        public RentalCars SearchCar(string vin)
        {
            var car = _userDb.GetCarById(vin);
            return car;
        }

        [HttpGet("List")]
        public List<RentalCars> GetCarList()
        {
            var cars = _userDb.GetRentalCarList();
            return cars;

        }

        [HttpDelete]
        public string DelateCar(int id)
        {
            string result = _userDb.DelateRentalCar(id);
            return result;
        }

        [HttpPut]
        public RentalCars UpdCars(RentalCars car)
        {
            var updatedCar = _userDb.UpdateCars(car);
            return updatedCar;
        }


    }
}
