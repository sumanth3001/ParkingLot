using ParkingLot.Enums;
using System.Collections.Concurrent;
using System.Collections.Generic;


namespace ParkingLot.Models;

public class ParkingLevel
{
    public ConcurrentDictionary<int, ParkingSlot> ParkingSlots { get; set; } = new ConcurrentDictionary<int, ParkingSlot>();

    public void AddParkingSlots(SlotType slotType, int count)
    {
        var currentMaxSlotNumber = this.ParkingSlots.Count;
        for(int i = currentMaxSlotNumber; i < currentMaxSlotNumber+count; i++)
        {
            var slot = new ParkingSlot()
            {
                SlotType = slotType,
            };

            this.ParkingSlots.TryAdd(i, slot);
        }
    }

    public void RemoveParkingSlots(SlotType slotType, int count)
    {
        var emptySlots = this.ParkingSlots.Where(_ => _.Value.SlotType == slotType && _.Value.SlotStatus == SlotStatus.Free).ToList();
        if (emptySlots.Count < count)
        {
            Console.WriteLine("Cannot remove slots.");
            return;
        }

        foreach (var slot in emptySlots)
        {
            this.ParkingSlots.Remove(slot.Key, out _);
        }
    }
}
