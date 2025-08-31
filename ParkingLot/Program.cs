using ParkingLot;

var commandHandler = new CommandHandler();
while (true)
{
    Console.WriteLine("Please enter command: ");
    var command = Console.ReadLine();
    commandHandler.HandleCommands(command);
}