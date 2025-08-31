using ParkingLot.Enums;
using System.Collections.Concurrent;

namespace ParkingLot.Models;

public sealed class ParkingLot
{
	private static readonly Lazy<ParkingLot> _instance = new(() => new ParkingLot()); 

	public static ParkingLot Instance => _instance.Value; 

	private ParkingLot()
	{
	}

    public ConcurrentDictionary<string, ParkingLevel> ParkingLevels { get; set; } = new ConcurrentDictionary<string, ParkingLevel>();

	public ConcurrentDictionary<string, Ticket> Tickets { get; set; } = new ConcurrentDictionary<string, Ticket>();

	public List<Bill> Bills { get; set; } = new List<Bill>();

	public void AddParkingLevel(string parkingLevelId, int motorcycleSlots, int carSlots, int busSlots)
	{
		var parkingLevel = new ParkingLevel();
		parkingLevel.AddParkingSlots(Enums.SlotType.MotorCycle, motorcycleSlots);
        parkingLevel.AddParkingSlots(Enums.SlotType.Bus, busSlots);
        parkingLevel.AddParkingSlots(Enums.SlotType.Car, carSlots);

		ParkingLot.Instance.ParkingLevels.TryAdd(parkingLevelId, parkingLevel);
	}

	public void RemoveParkingLevel(string parkingLevelId)
	{
		var isParkingLevelFound = ParkingLot.Instance.ParkingLevels.TryGetValue(parkingLevelId, out _);
		if (isParkingLevelFound)
		{
            ParkingLot.Instance.ParkingLevels.Remove(parkingLevelId, out _);
			Console.WriteLine($"Removed parking level {parkingLevelId}.");
			return;
        }

		Console.WriteLine($"No parking level found for {parkingLevelId}");
    }

	public void AddParkingSlots(string parkingLevelId, SlotType slotType, int noOfSlots)
	{
        var isParkingLevelFound = ParkingLot.Instance.ParkingLevels.TryGetValue(parkingLevelId, out ParkingLevel? parkingLevel);
		if (isParkingLevelFound)
		{
            parkingLevel?.AddParkingSlots(slotType, noOfSlots);
			Console.WriteLine("Added parking slots.");
			return;
        }

        Console.WriteLine($"No parking level found for {parkingLevelId}");
    }

    public void RemoveParkingSlots(string parkingLevelId, SlotType slotType, int noOfSlots)
    {
        var isParkingLevelFound = ParkingLot.Instance.ParkingLevels.TryGetValue(parkingLevelId, out ParkingLevel? parkingLevel);
        if (isParkingLevelFound)
        {
            parkingLevel?.RemoveParkingSlots(slotType, noOfSlots);
            Console.WriteLine("Removed parking slots.");
            return;
        }

        Console.WriteLine($"No parking level found for {parkingLevelId}");
    }

    public void ViewParkingLotStatus()
	{
		var parkingLevels = ParkingLot.Instance.ParkingLevels;
		if (parkingLevels.Any())
		{
            foreach (var parkingLevel in parkingLevels)
            {
                var noOfMotorCycleSlots = parkingLevel.Value.ParkingSlots.Where(_ => _.Value.SlotType == Enums.SlotType.MotorCycle);
                var freeMotorCycleSlots = noOfMotorCycleSlots.Where(_ => _.Value.SlotStatus == Enums.SlotStatus.Free);

                var noOfCarSlots = parkingLevel.Value.ParkingSlots.Where(_ => _.Value.SlotType == Enums.SlotType.Car);
                var freeCarSlots = noOfCarSlots.Where(_ => _.Value.SlotStatus == Enums.SlotStatus.Free);

                var noOfBusSlots = parkingLevel.Value.ParkingSlots.Where(_ => _.Value.SlotType == Enums.SlotType.Bus);
                var freeBusSlots = noOfBusSlots.Where(_ => _.Value.SlotStatus == Enums.SlotStatus.Free);

                Console.WriteLine($"{parkingLevel.Key}: {freeMotorCycleSlots.Count()}/{noOfMotorCycleSlots.Count()} motorcycle slots, {freeCarSlots.Count()}/{noOfCarSlots.Count()} car slots, {freeBusSlots.Count()}/{noOfBusSlots.Count()} bus slots available");
            }
        }
		else
		{
			Console.WriteLine("No parking levels found.");
		}
	}

	public Ticket? ParkVehicle(Vehicle vehicle)
	{
		var parkingLevels = ParkingLot.Instance.ParkingLevels;
		foreach (var parkingLevel in parkingLevels)
		{
            var freeSlots = parkingLevel.Value.ParkingSlots.Where(_ => _.Value.SlotType == vehicle.SlotType && _.Value.SlotStatus == Enums.SlotStatus.Free);
			if (!freeSlots.Any())
			{
				continue;
			}

			var allocatedSlot = freeSlots.First();
			var ticket = new Ticket(DateTime.UtcNow, allocatedSlot.Value, vehicle);
			allocatedSlot.Value.SlotStatus = SlotStatus.Occupied;
            ParkingLot.Instance.Tickets.TryAdd(vehicle.VehicleNumber, ticket);
			Console.WriteLine($"{vehicle.VehicleType} with license plate {vehicle.VehicleNumber} parked at level {parkingLevel.Key}, slot {allocatedSlot.Key}.");

			return ticket;
        }

        Console.WriteLine($"No slots left.");
		return null;
    }

	public Bill? ExitVehicle(string vehicleNumber)
	{
		ParkingLot.Instance.Tickets.TryGetValue(vehicleNumber, out Ticket? ticket);
		if (ticket != null)
		{
            var durationParked = DateTime.UtcNow - ticket.ParkedOn;
			var billAmount = ticket.Vehicle.CalculateParkingFee(durationParked);
			var bill = new Bill(durationParked, billAmount);
			ParkingLot.Instance.Bills.Add(bill);
			ticket.ParkingSlot.SlotStatus = SlotStatus.Free;
			ParkingLot.Instance.Tickets.TryRemove(vehicleNumber, out var exitedTicket);

            Console.WriteLine($"Car with license plate {ticket.Vehicle.VehicleNumber} exited. Fee: ${bill.BillAmount}.");

			return bill;
        }

		return null;
	}
}