namespace ParkingLot.Commands;

public static class CommandPatterns
{
    public const string AddLevel =
        @"^ADD_LEVEL\s+([1-9]\d*)\s+(\d+)\s+(\d+)\s+(\d+)$";

    public const string RemoveLevel =
        @"^REMOVE_LEVEL\s+([1-9]\d*)$";

    public const string ParkVehicle =
        @"^PARK_VEHICLE\s+(motorcycle|car|bus)\s+([A-Za-z0-9-]+)$";

    public const string ExitVehicle =
        @"^EXIT_VEHICLE\s+([A-Za-z0-9-]+)$";

    public const string ViewStatus =
        @"^VIEW_STATUS$";

    public const string AddSlots =
        @"^ADD_SLOTS\s+([1-9]\d*)\s+(motorcycle|car|bus)\s+(\d+)$";

    public const string RemoveSlots =
        @"^REMOVE_SLOTS\s+([1-9]\d*)\s+(motorcycle|car|bus)\s+(\d+)$";
}
