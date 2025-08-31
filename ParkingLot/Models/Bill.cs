using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Models;

public class Bill
{
    public Bill(TimeSpan parkedForDuration, decimal billAmount )
    {
        ParkedForDuration = parkedForDuration;
        BillAmount = billAmount;
        BilledOn = DateTime.UtcNow;
    }

    public TimeSpan ParkedForDuration { get; set; }

    public DateTime BilledOn { get; set; }

    public decimal BillAmount { get; set; }
}
