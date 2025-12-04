// See https://aka.ms/new-console-template for more information
Console.WriteLine("Ini adalah FizzBuzz Program");

// FizzBuzz adalah sebuah program yang mencetak angka dari 1 hingga 100.
// Namun, untuk kelipatan 3, program mencetak "Fizz" sebagai gantinya.
// Untuk kelipatan 5, program mencetak "Buzz".
// Untuk angka yang merupakan kelipatan dari 3 dan 5, program mencetak "FizzBuzz".

// Melakukan Looping dari 1-100
for (int i = 1; i <= 100; i++)
{
		if (i % 3 == 0 && i % 5 == 0) // Cek apakah i habis dibagi 3 dan habis dibagi 5
		{
				Console.WriteLine("FizzBuzz");
		}
		else if (i % 3 == 0) // Apakah i habis dibagi 3
		{
				Console.WriteLine("Fizz");
		}
		else if (i % 5 == 0) // Apakah i habis dibagi 5
		{
				Console.WriteLine("Buzz");
		}
		else // Perintah untuk kondisi lain, selain yg sudah ada
		{
				Console.WriteLine(i);
		}
}