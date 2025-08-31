using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models;

public class TwoWheeler : Vehicle
{
    public TwoWheeler(string vehicleNumber) : base(vehicleNumber)
    {
        this.SlotType = Enums.SlotType.MotorCycle;
        this.VehicleType = "Motor Cycle";
    }

    private static decimal ParkingFeePerHour = 1;

    public override decimal CalculateParkingFee(TimeSpan duration)
    {
        return (decimal)duration.TotalHours * ParkingFeePerHour;
    }
}