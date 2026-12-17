using System;
					
public class Program
	

{
	public static void Main()
	{
		int myInt = 12;
		float myFloat = myInt;
		
		Console.WriteLine(myInt);
		Console.WriteLine(myFloat);
		
		float myFloat2 = 12.1212f;
		double myDouble = 12.1212;
		
		int myIntFromFloat = (int)myFloat2;
		int myIntFromDouble = (int)myDouble;
		
		Console.WriteLine(myFloat2);
		Console.WriteLine(myIntFromFloat);
		Console.WriteLine(myIntFromDouble);
		
		
		Console.WriteLine("Ange priset:");
		
		string priceInput = Console.ReadLine();
		int price = Convert.ToInt32(priceInput);
		Console.WriteLine("PRiset är " + price + "kr");
		
		string test = "12345";
		int numberString = int.Parse(test);
		Console.WriteLine(numberString);
		
		
		string numberInput = "12";
		int number = int.Parse(numberInput);
		
		string userInput = "12.12";
		double interest = double.Parse(userInput);
		bool success = int.TryParse(numberInput, out number);
		
		string theString = ""; // theString har initierats med tom sträng
		string? aString = null; // aString är nullable och har inte tillgång till någon textsträng
		string? anotherString = ""; // anotherString är nullable och har initierats med en tom sträng
		
		Console.WriteLine("Before");
		Console.WriteLine("1. " + theString);
		Console.WriteLine("2 " + aString);
		Console.WriteLine("3: " + anotherString);
		Console.WriteLine("After");
		
		/*
		int? age // Nullable interger
		*/
		
		string message = "Hello";
		string addOn = " world!";
		
		string newMessage = string.Concat(message, addOn);
		
		Console.WriteLine(newMessage);
		Console.WriteLine(newMessage[0]);
		Console.WriteLine(newMessage.IndexOf("w"));
		Console.WriteLine(newMessage.Substring(6));
		Console.WriteLine(message + addOn);
		newMessage += " Extra info!";
		Console.WriteLine(newMessage); // Ger utskriften Hello world! Extra info!
		
		string firstName = "Kasper";
		int age = 42;
		string message2 = $"Du heter {firstName} och är {age} gammal.";
		Console.WriteLine(message2);
		
		
		/*
		
		Specialtecken i strängar
Tecken	Resultat	Betyder
’	’	enkelfnutt
”	”	dubbelfnutt
\	\	‘backslash’
\n	ny rad	radbrytning
\t	tab	avstånd, typ 4 mellanslag
		
		*/
		Console.WriteLine(@"Mur\nphy"); // textsträng Mur\nphy som skrivs ut på 1 rad
		
		
		string choice = "1";
		
		switch (choice)
		
		{
			case "1":
			Console.WriteLine("Vi har valt menyval 1");
			break;
			case "2":
			Console.WriteLine("Vi har valt menyval 2");
			break;
			case "3":
			Console.WriteLine("Vi har valt menyval 3");
			break;
			default: // Om inte choice är 1,2 eller 3 så hamnar vi här
			Console.WriteLine("Ogiltigt menyval");
			break;
		}
		
		// Ger utskriften vi har valt menyval 1
		
		int choice2 = 1;
		
		switch (choice2)
		{
			case 1:
			Console.WriteLine("Vi har valt menyval 1");
			break;
			case 2:
			Console.WriteLine("Vi har valt menyval 2");
			break;
			case 3:
			Console.WriteLine("Vi har valt menyval 3");
			break;
			default: // Om inte choice är 1,2 eller 3 så hamnar vi här
			Console.WriteLine("Ogiltigt menyval");
			break;
		}
		
		int choice3 = 1;
		
		switch (choice3)
		{
			case 0:
			case 1:
				Console.WriteLine("Vi har valt menyval 0 och 1");
				break;
			case 2:
			Console.WriteLine("Vi har valt menyval 2");
			break;
			case 3:
			Console.WriteLine("Vi har valt menyval 3");
			break;
			default: // Om inte choice är 1,2 eller 3 så hamnar vi här
			Console.WriteLine("Ogiltigt menyval");
			break;
		}
		
		
		for (int i = 1; i < 10; i++)
		{
			if (i == 5)
				break;
			Console.WriteLine(i);
		}
		
		for (int i = 0; i < 10; i++)
		{
			if (i == 5)
				continue;
			Console.WriteLine(i);
		}
		
		/*
		ARRAYEREn array är en variabel som innehåller flera värden av samma typ, där denna typ till exempel kan vara strängar. 
		I C# har arrayer en fast längd och därför behöver vi ange storleken på arrayen när vi skapar den. För att komma åt element i arrayen använder vi oss av index inom hakparanteser [].
		
		*/
		
		string[] names = new string[3];
		names[0] = "Sokrates";
		names[1] = "Platon";
		names[2] = "Herodotos";
		
		string[] subNames = names[1..2];
		Console.WriteLine(subNames[0]);
		
		string[] nameshit = {"Hitler", "Göring", "Himmler"};
		Array.Sort(nameshit);
		foreach (string aName in nameshit)
		{
			Console.WriteLine(aName);
		}
		
		
		
		/*
		Flerdimensionella arrayer. I en endimensionell array får vi åtkomst till respektive element med ett index medan en tvådimensionell array kräver två index. 
		Vi tänker oss luffarschack som har 3 rader och 3 kolumner vars element antingen är tomt (vilket här representeras av tecknet ’-’) eller innehåller tecknet ‘O’ eller tecknet ‘X’.
		*/
		
		char[,] board = new char[3, 3];
		
		for (int row = 0; row < 3; row++)
		{
			for (int col = 0; col < 3; col++)
			{
				board[row,col] = ' '; // toma ruta

			}
		
		
		
		
		}
		
		var month2 = "September"; // Kompilatorn gör om det till en sträng
		
		
		var myTuple = (42, "Murphy", true);
		
		Console.WriteLine("Ditt namn är " + myTuple.Item2);
		
		var myTuple2 = (43, "Murphy", true);
		bool areEqual = myTuple.Equals(myTuple2); // blir false då 42 inte är lika med 43
		(string, int)[] topList = new (string, int)[10]; // en array med tuple
		topList[0] = ("Murphy", 10);
		Console.WriteLine(topList[0].Item1 + " har " + topList[0].Item2 + " poäng");
		
		string name = null;
		string result = name ?? "default name";
		Console.WriteLine(result);
		
		int age5 = 42;
		string result2 = age5 >=18 ? "Myndig" : "Omyndig";
		Console.WriteLine(result2);
		
		
	
		
			
		
	}
}