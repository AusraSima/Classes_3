namespace Classes_3
{
	internal class Program
	{
		// Nebaigta, dar nepadaryti 3 ir 4
		static void Main(string[] args)
		{
			/*  1.Pridėkite Birthdate lauką, kuriuo tipas yra DateTime. 
                Įrašykite reikšmes į naujai sukurtą lauką iš failo. */

			var filePath = "person.txt";
			//WriteToFile(filePath);

			//  2.Padarykite Age išskaičiuojama iš Birthdate lauko.

			WriteToFileAgeNotGiven(filePath);

			//  3.Padaryti galimybe rikiuoti pagal kelis stulpelius vienu metu.


			//  4.Padaryti galimybe filtruoti pagal kelis stulpelius vienu metu. 

		}

		public static void WriteToFileAgeNotGiven(string filePath)
		{
			using (var writer = new StreamWriter(filePath, true))
			{
				Person person = new Person();
				var line = AddPersonWithoutGivenAge(person);
				writer.WriteLine($"{line.FirstName} {line.LastName} {line.AgeCalculated} {line.City} {line.Birthdate}");
			}
		}

		public static void WriteToFile(string filePath)
		{
			using (var writer = new StreamWriter(filePath, true))
			{
				Person person = new Person();
				var line = AddPerson(person);
				writer.WriteLine($"{line.FirstName} {line.LastName} {line.Age} {line.City} {line.Birthdate}");
			}
		}

		public static Person AddPersonWithoutGivenAge(Person person)
		{
			Console.WriteLine("Enter first name");
			person.FirstName = Console.ReadLine();
			Console.WriteLine("Enter last name");
			person.LastName = Console.ReadLine();
			Console.WriteLine("Enter city");
			person.City = Console.ReadLine();
			Console.WriteLine("Enter birthdate");
			person.Birthdate = DateOnly.Parse(Console.ReadLine());
			person.AgeCalculated = CalculateAge(person);   // reikia sutvarkyti
			return person;
		}

		public static int CalculateAge(Person person)
		{
			var dateNow = DateOnly.FromDateTime(DateTime.Now);
			int age = dateNow.Year - person.Birthdate.Year;
			if (person.Birthdate.Month > dateNow.Month)
				age -= 1;
			else if (person.Birthdate.Month == dateNow.Month)
			{
				if (person.Birthdate.Day > dateNow.Day)
					age -= 1;
			}
			return age;
		}

		public static Person AddPerson(Person person)
		{
			Console.WriteLine("Enter first name");
			person.FirstName = Console.ReadLine();
			Console.WriteLine("Enter last name");
			person.LastName = Console.ReadLine();
			Console.WriteLine("Enter age");
			person.Age = int.Parse(Console.ReadLine());
			Console.WriteLine("Enter city");
			person.City = Console.ReadLine();
			Console.WriteLine("Enter birthdate");
			person.Birthdate = DateOnly.Parse(Console.ReadLine());
			return person;
		}

		public static void PrintPerson(Person person)
		{
			Console.WriteLine($"{person.FirstName} {person.LastName} {person.Age} {person.City}");
		}

		public static int ReadNumber()
		{
			Console.WriteLine("Enter an integer");
			var value = Console.ReadLine();

			if (!int.TryParse(value, out int number))
				Console.WriteLine("Invalid value, must be an integer");
			return number;
		}
	}
}


