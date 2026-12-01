namespace Loops_Allee_Derek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Prompt the user to enter a sentence and count the number of spaces
            Console.Write("Enter a sentence: ");
            // Read the sentence from the user
            string sentence = Console.ReadLine();
            //  Count the number of spaces in the sentence
            int totalSpaces = CountSpaces(sentence);
            // Display the result   
            Console.WriteLine($"\"{sentence}\" has {totalSpaces} space(s).");
            // Prompt the user to enter a whole number and calculate the sum of its digits
            Console.Write("Enter a whole number: ");
            // Read the number from the user
            string number = Console.ReadLine();
            // Calculate the sum of the digits in the number
            int sumOfDigits = SumDigits(number);
            // Display the result
            Console.WriteLine($"The sum of the digits in {number} is {sumOfDigits}.");
        }
        // Method to count the number of spaces in a sentence
        static int CountSpaces(string sentence)
        {
            // Initialize a counter for spaces
            int spaceCount = 0;
            // Loop through each character in the sentence
            foreach (char c in sentence)
            {
                //  If the character is a space, increment the counter
                if (c == ' ')
                {
                    spaceCount++;
                }
            }
            //  Return the total count of spaces
            return spaceCount;
        }
        // Method to calculate the sum of the digits in a number string
        static int SumDigits(string numberString)
        {
            //  Initialize a variable to hold the sum of the digits
            int sum = 0;
            foreach (char c in numberString)
            {
                if (char.IsDigit(c))
                {
                    sum += (int)char.GetNumericValue(c);
                }
            }
            //  Return the total sum of the digits
            return sum;
        }
    }
}
