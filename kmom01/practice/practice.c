using System;
using System.Collections.Generic;
					
public class Program
{
	static void Calculate()
	{
		Console.WriteLine(12 + 10);
	}
	
	static int Calculate1(int no1, int no2)
	{
		return no1 + no2;
		
	}
	
	public static void Main()
	{
		Console.WriteLine("Min schatz");
		int age = 42; // Heltal
		int numberofCars = 43; // heltal, flera ord
		const int LIMIT = 18; // Konstant som heter LIMIT
		double interest = 0.011; // Decimaltal.
		
		int value = 10;
		int resultOne = 2 * value++; // Värdet i value används innan ökningen med 1 utförs¨
		Console.WriteLine("resultOne = " + resultOne);
		
		Console.WriteLine("value = " + value); // Ökningen med 1 för value utförs innan värdet används
		
		int resultTwo = 3 * ++value; // Ökningen med 1 för value utförs innan värdet används 
		Console.WriteLine("resultTwo = " + resultTwo); // Ger utskriften resultTwo = 36
		 
		Console.WriteLine("value = " + value); // Get utskriften value = 12
		
		int amount = 360; // 360 kronor
		int noOf100Bills = amount / 100; // antal hundralappar på 360 kronor
		Console.WriteLine(noOf100Bills); // Skriver ut antalet 100 lappar
		
		
		
		string firstName; // Deklarera variabel
		 
		Console.WriteLine("Skriv in ditt namn: "); // Skriv ut information till användaren
		
		Console.Write(age); // Används för att skriva ut utan radbrytning
		
		firstName = Console.ReadLine();
		
		Console.WriteLine("Hej på dig " + firstName);
		
		int price1 = 20;
		int price2 = 30;
		
		Console.WriteLine("Totalt: " + (price1 + price2) + " kr");
		Console.WriteLine("Totalt: " + price1 + price2 + " kr");
		
		Console.WriteLine(firstName.ToUpper());
		Console.WriteLine(firstName.ToLower());
		
		
		
		int numberOfApples = 13;
		
		if (numberOfApples > 10)
		{
			Console.WriteLine("Vi har mer än 10 äpplen");
						  
		}
		else if (numberOfApples < 10)
		{
			Console.WriteLine("Vi har mindre än 10 äpplen");
			
		}
		else
		{
			Console.WriteLine("Vi har nog varit hungrig och ätit upp dina äpplen");
		}
		
		for (int i = 0; i < 10; i++)
		{
			Console.WriteLine(i);
		}
		
		foreach (char letter in "räksmörgås")
		{
			if ("åäö".Contains(letter))
				{
					Console.WriteLine(letter);
			}
		}
		
		int numberWhile = 5;
			
		while (numberWhile < 20)
		{
			Console.WriteLine(numberWhile);
			numberWhile += numberWhile;
		}
		
		do
		{
			Console.WriteLine(numberWhile);
			numberWhile += numberWhile;
			
		} while(numberWhile < 30);
		
		
		string[] myStrArray = {"1", "text", "5", "42"};
		int[] myIntArray = { 1, 4, 66, 11 };
		
		Console.WriteLine(myStrArray[2]);
		Console.WriteLine(myIntArray[3]);
		Console.WriteLine("Längden på myStrArray: " + myStrArray.Length);
		
		string[] names = new string[5];
		names[0] = "Kasper";
		names[2] = "Stacey";
		Console.WriteLine("Längden på names: " + names.Length);
		foreach (string name in names)
		{
			Console.WriteLine(name);
		};
		
		for (int i = 0; i < names.Length; i++)
		{
			Console.WriteLine(names[i]);
		};
		names[1] = "John";
		names[3] = "Maiden";
		names[4] = "Nova";
		
		string pets = string.Join(", ", names);
		Console.WriteLine("Alla husdjur: " + pets);
		string[] newArray = pets.Split(", ");
		
		
		List<string> myList = new List<string>() {"1", "text", "fem", "hej"};
		
		myList.RemoveAt(1);
		Console.WriteLine(string.Join(", ", myList));
		myList.Add("sist");
		Console.WriteLine(string.Join(", ", myList));
		
		List<string> emptyList = [];
		
		List<string> myList2 = ["1", "TEXT", "FEM", "hej"];
		
		
		List<string> stringList = new List<string>();
		List<Object> myList3 = new List<Object>();
		
		string month = "September";
		int year = 2026;
		
		List<Object> things = new List<Object>();
		
		things.Add(month);
		things.Add(year);
		
		Console.WriteLine("Innehåll i listan: " + things[0] + " och " + things[1]);
		
		Calculate();
		
		int sum = Calculate1(29, 13);
		Console.WriteLine(sum);
		
		
		try
		{
			int divider = 0;
			int x = 10 / divider;
		}
		catch (DivideByZeroException divideE)
		{
			Console.WriteLine("Det gick inte att dela med noll!");
		}
		catch (Exception e)
		{
			Console.WriteLine("Ett fel uppstod: " + e.Message);
		}
		finally
		{
			Console.WriteLine("Slut på felhanteringen!");
		}
		
		
		
		
		
		
		
		
		
	}
	
	
}