using ParkingLot.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models;

public class ParkingSlot
{
    public SlotType SlotType { get; set; }

    public SlotStatus SlotStatus { get; set; }
}