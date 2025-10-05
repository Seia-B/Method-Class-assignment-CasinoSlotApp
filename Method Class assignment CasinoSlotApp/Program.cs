namespace Method_Class_assignment_CasinoSlotApp;
class Program
{
    static void Main(string[] args)
    {
        //Instantiate the Class
        SlotMachine slot = new SlotMachine();
        // Call the method with two integer arguments
        slot.PlaySlots(5, 15); // Play 5 spins with a bet of 15 each

        // Call the method by Parameters names
        slot.PlaySlots(betAmount: 15, numberOfSpins: 5); // Play 5 spins with a bet of 15 each

        // Keep the console window open
        Console.WriteLine("Press any key to exit...");
        Console.ReadLine();
    }
}
