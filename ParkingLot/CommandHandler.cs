using ParkingLot.Commands;
using ParkingLot.Enums;
using ParkingLot.Models;
using System.Text.RegularExpressions;

namespace ParkingLot;

public class CommandHandler
{
    public void HandleCommands(string command)
    {
        var commandStart = command.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        if (commandStart != null)
        {
            var parkingLot = ParkingLot.Models.ParkingLot.Instance;
            switch (commandStart)
            {
                case "ADD_LEVEL":
                    {
                        var match = Regex.Match(command, CommandPatterns.AddLevel, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            var levelId = match.Groups[1].Value;
                            int motorcycleSlots = int.Parse(match.Groups[2].Value);
                            int carSlots = int.Parse(match.Groups[3].Value);
                            int busSlots = int.Parse(match.Groups[4].Value);

                            parkingLot.AddParkingLevel(levelId, motorcycleSlots, carSlots, busSlots);
                        }
                        else
                        {
                            Console.WriteLine("Invalid ADD_LEVEL command format");
                        }
                        break;
                    }

                case "PARK_VEHICLE":
                    {
                        var match = Regex.Match(command, CommandPatterns.ParkVehicle, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            string vehicleType = match.Groups[1].Value;
                            string licensePlate = match.Groups[2].Value;

                            Vehicle? vehicle = vehicleType switch
                            {
                                "BUS" => new Bus(licensePlate),
                                "CAR" => new Car(licensePlate),
                                "MOTORCYCLE" => new TwoWheeler(licensePlate),
                                _ => null
                            };


                            if (vehicle != null)
                            {
                                parkingLot.ParkVehicle(vehicle);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid PARK_VEHICLE command format");
                        }
                        break;
                    }

                case "EXIT_VEHICLE":
                    {
                        var match = Regex.Match(command, CommandPatterns.ExitVehicle, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            string licensePlate = match.Groups[1].Value;
                            parkingLot.ExitVehicle(licensePlate);                        }
                        else
                        {
                            Console.WriteLine("Invalid EXIT_VEHICLE command format");
                        }
                        break;
                    }

                case "VIEW_STATUS":
                    {
                        var match = Regex.Match(command, CommandPatterns.ViewStatus, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            parkingLot.ViewParkingLotStatus();
                        }
                        else
                        {
                            Console.WriteLine("Invalid VIEW_STATUS command format");
                        }
                        break;
                    }

                case "ADD_SLOTS":
                    {
                        var match = Regex.Match(command, CommandPatterns.AddSlots, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            var levelId = match.Groups[1].Value;
                            string slotTypeString = match.Groups[2].Value;
                            int numberOfSlots = int.Parse(match.Groups[3].Value);

                            if (Enum.TryParse<SlotType>(slotTypeString, true, out var slotType))
                            {
                                parkingLot.AddParkingSlots(levelId, slotType, numberOfSlots);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid ADD_SLOTS command format");
                        }
                        break;
                    }

                case "REMOVE_SLOTS":
                    {
                        var match = Regex.Match(command, CommandPatterns.RemoveSlots, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            var levelId = match.Groups[1].Value;
                            string slotTypeString = match.Groups[2].Value;
                            int numberOfSlots = int.Parse(match.Groups[3].Value);

                            if (Enum.TryParse<SlotType>(slotTypeString, true, out var slotType))
                            {
                                parkingLot.RemoveParkingSlots(levelId, slotType, numberOfSlots);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid REMOVE_SLOTS command format");
                        }
                        break;
                    }

                default:
                    Console.WriteLine("Unknown command");
                    break;
            }
        }
    }
}