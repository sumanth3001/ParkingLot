using ParkingLot.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models;

public class Ticket
{
    public Ticket(DateTime parkedOn, ParkingSlot parkingSlot, Vehicle vehicle)
    {
        this.ParkedOn = parkedOn;
        this.Vehicle = vehicle;
        this.ParkingSlot = parkingSlot;
    }

    public DateTime ParkedOn { get; set; }

    public ParkingSlot ParkingSlot { get; set; }

    public Vehicle Vehicle { get; set; }
}
