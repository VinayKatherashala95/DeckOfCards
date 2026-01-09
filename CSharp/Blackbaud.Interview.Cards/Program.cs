namespace Blackbaud.Interview.Cards;

public static class Program
{
    static void Main()
    {
        // Part 1 Create a new deck and deal out all the cards

        Console.WriteLine("**********");
        Console.WriteLine("Part 1 - Create a new deck, shuffle, then deal out all the cards");

        // Create a new deck
        var deck = Deck.NewDeck();

        Console.WriteLine("Shuffling...");
        Console.WriteLine("Enter number of times to shuffle. Default 1.");
        var shuffleCountInput = Console.ReadLine();

        if (!int.TryParse(shuffleCountInput, out int nShuffleCount))
        {
            Console.WriteLine($"Error: '{shuffleCountInput}' is not a valid number. Using default value: 1.");
            nShuffleCount = 1;
        }
        deck.Shuffle(nShuffleCount);
        Console.WriteLine("Shuffling completed.");
        Console.WriteLine("Deal all the cards...");

        // Deal all the cards
        while (!deck.Empty)
        {
            var card = deck.NextCard();
            Console.WriteLine($"{card.ToShortString()} - {card}");
        }

        Console.WriteLine();
        Console.WriteLine("**********");
        Console.WriteLine();
    }
}
