using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models;

public class Bus : Vehicle
{
    public Bus(string vehicleNumber) : base(vehicleNumber)
    {
        this.SlotType = Enums.SlotType.Bus;
        this.VehicleType = "Bus";
    }

    private static decimal ParkingFeePerHour = 3;

    public override decimal CalculateParkingFee(TimeSpan duration)
    {
        return (decimal)duration.TotalHours * ParkingFeePerHour;
    }
}
