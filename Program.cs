// See https://aka.ms/new-console-template for more information
Console.WriteLine("Ini adalah FizzBuzz Program");

// FizzBuzz adalah sebuah program yang mencetak angka dari 1 hingga 100.
// Namun, untuk kelipatan 3, program mencetak "Fizz" sebagai gantinya.
// Untuk kelipatan 5, program mencetak "Buzz".
// Untuk angka yang merupakan kelipatan dari 3 dan 5, program mencetak "FizzBuzz".

for (int i = 1; i <= 100; i++)
{
		if (i % 3 == 0 && i % 5 == 0)
		{
				Console.WriteLine("FizzBuzz");
		}
		else if (i % 3 == 0)
		{
				Console.WriteLine("Fizz");
		}
		else if (i % 5 == 0)
		{
				Console.WriteLine("Buzz");
		}
		else
		{
				Console.WriteLine(i);
		}
}

// PR 1. Sum even number between 1-100
// 2. Palindrome Checker