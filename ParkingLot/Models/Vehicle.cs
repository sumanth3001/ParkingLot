using ParkingLot.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models;

public abstract class Vehicle
{
    public Vehicle(string vehicleNumber)
    {
        this.VehicleNumber = vehicleNumber;
    }
        
    public string VehicleNumber { get; set; }

    public SlotType SlotType { get; set; }

    public string VehicleType { get; set; }

    public abstract decimal CalculateParkingFee(TimeSpan durationInHours);
}
