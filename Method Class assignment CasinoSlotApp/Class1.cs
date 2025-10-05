namespace Method_Class_assignment_CasinoSlotApp
{
    internal class SlotMachine // create a class
    {
        // This method is simulating a slot machine spin using two integers parameters
        // The first integer parameter represents the number of spins to play.
        // The second integer parameter represents the player's bet amount per spin.
        public void PlaySlots(int numberOfSpins, int betAmount)
        {
            Random random = new Random(); // Generates random numbers for the slot results
            Console.WriteLine($"Welcome to the Slot Machine! You will Play {numberOfSpins} spins with a bet of {betAmount} each.");

            for (int i = 1; i <= numberOfSpins; i++)
            {
                // Simulate a slot machine spin with 5 reels, each reel can show a number between 1 and 9
                int reel1 = random.Next(1, 10);
                int reel2 = random.Next(1, 10);
                int reel3 = random.Next(1, 10);
                int reel4 = random.Next(1, 10);
                int reel5 = random.Next(1, 10);

                Console.WriteLine($"Spin {i}: [{reel1}] [{reel2}] [{reel3}] [{reel4}] [{reel5}]");
                // Verify if the player wins (e.g., all reels show the same number)
                if (reel1 == reel2 && reel2 == reel3 && reel3 == reel4 && reel4 == reel5)
                {
                    int winnings = betAmount * 10; // Hit JackPot Payout is 10 times the bet amount
                    Console.WriteLine($"JACKPOT! You won {winnings}!");
                }
                else if (reel1 == reel2 && reel2 == reel3) // Example of a smaller win scenario
                {
                    int winnings = betAmount * 2; // Small win payout is 2 times the bet amount
                    Console.WriteLine($"Small Win! You won {winnings}!");
                }
                else // No win scenario
                {
                    Console.WriteLine("No win this time. You lost ${betAmount}. Better luck next time!");
                }
                Console.WriteLine("Thank you for playing the Slot Machine!");
            }

        }
    }
}
