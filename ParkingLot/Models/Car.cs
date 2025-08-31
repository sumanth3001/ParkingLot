using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models;

public class Car : Vehicle
{
    public Car(string vehicleNumber) : base(vehicleNumber)
    {
        this.SlotType = Enums.SlotType.Car;
        this.VehicleType = "Car";
    }

    private static decimal ParkingFeePerHour = 2;

    public override decimal CalculateParkingFee(TimeSpan duration)
    {
        return (decimal)duration.TotalHours * ParkingFeePerHour;
    }
}