namespace Classes_3
{
	internal class Program
	{
		static void Main(string[] args)
		{
			/*  1.Pridėkite Birthdate lauką, kuriuo tipas yra DateTime. 
                Įrašykite reikšmes į naujai sukurtą lauką iš failo. */

			var filePath = "person.txt";
			WriteToFile(filePath);

			//  2.Padarykite Age išskaičiuojama iš Birthdate lauko.

			WriteToFileWithAgeCalculated(filePath);

			//  3.Padaryti galimybe rikiuoti pagal kelis stulpelius vienu metu.

			OrderBySelection(filePath);

			//  4.Padaryti galimybe filtruoti pagal kelis stulpelius vienu metu. 

			FilterByFewColumns(filePath);

		}

		public static void OrderBySelection(string filePath)
		{
			List<string> criteria = new List<string>();

			Console.WriteLine("Enter sorting criteria:");

			while (true)
			{
				Console.WriteLine("Criteria available: FirstName, LastName, Age, City, Birthdate.");
				string input = Console.ReadLine();

				if (string.IsNullOrEmpty(input))
					break;

				criteria.Add(input);
			}

			var person = ReadFromFile(filePath);

			person.Sort((a, b) =>
			{
				foreach (var criterion in criteria)
				{
					int result = CompareByField(a, b, criterion);
					if (result != 0)
						return result;
				}
				return 0;
			});
			Console.WriteLine();
			Console.WriteLine("Ordered List:");
			foreach (var p in person)
			{
				Console.WriteLine($"{p.FirstName} {p.LastName} {p.Age} {p.City} {p.Birthdate}");
			}
		}

		public static int CompareByField(Person a, Person b, string field)
		{
			if (field == "FirstName".ToLower())
				return a.FirstName.CompareTo(b.FirstName);

			if (field == "LastName".ToLower())
				return a.LastName.CompareTo(b.LastName);

			if (field == "Age".ToLower())
				return a.Age.CompareTo(b.Age);

			if (field == "City".ToLower())
				return a.City.CompareTo(b.City);

			if (field == "Birthdate".ToLower())
				return a.Birthdate.CompareTo(b.Birthdate);

			return 0;
		}

		public static void FilterByFewColumns(string filePath)
		{
			Console.WriteLine("Enter first name");
			string firstName = Console.ReadLine();
			Console.WriteLine("Enter last name");
			string lastName = Console.ReadLine();
			Console.WriteLine("Enter age");
			int age = ReadNumber();
			Console.WriteLine("Enter city");
			string city = Console.ReadLine();
			Console.WriteLine("Enter birth date");
			DateOnly birthDate = ReadDate();

			var person = ReadFromFile(filePath);
			var newPerson = person
				.Where(p => p.FirstName == firstName ||
				p.LastName == lastName ||
				p.Age == age ||
				p.City == city ||
				p.Birthdate == birthDate)
				.ToList();
			Console.WriteLine();
			Console.WriteLine("Filtered list:");
			foreach (var n in newPerson)
			{
				PrintPerson(n);
			}
		}

		public static List<Person> ReadFromFile(string filePath)
		{
			var list = new List<Person>();
			using (var reader = new StreamReader(filePath))
			{
				while (!reader.EndOfStream)
				{
					Person person = new Person();
					var line = reader.ReadLine();
					string[] text = line.Split(' ');
					person.FirstName = text[0];
					person.LastName = text[1];
					person.Age = int.Parse(text[2]);
					person.City = text[3];
					person.Birthdate = DateOnly.Parse(text[4]);
					list.Add(person);
				}
				return list;
			}
		}

		public static void WriteToFileWithAgeCalculated(string filePath)
		{
			using (var writer = new StreamWriter(filePath, true))
			{
				Person person = new Person();
				var line = CreatePersonWithAgeCalculated(person);
				writer.WriteLine($"{line.FirstName} {line.LastName} {line.Age} {line.City} {line.Birthdate}");
			}
		}

		public static void WriteToFile(string filePath)
		{
			using (var writer = new StreamWriter(filePath, true))
			{
				Person person = new Person();
				var line = CreatePerson();
				writer.WriteLine($"{line.FirstName} {line.LastName} {line.Age} {line.City} {line.Birthdate}");
			}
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

		public static Person CreatePersonWithAgeCalculated(Person person)
		{
			Console.WriteLine("Enter first name");
			person.FirstName = Console.ReadLine();
			Console.WriteLine("Enter last name");
			person.LastName = Console.ReadLine();
			Console.WriteLine("Enter city");
			person.City = Console.ReadLine();
			Console.WriteLine("Enter birthdate");
			person.Birthdate = DateOnly.Parse(Console.ReadLine());
			person.Age = CalculateAge(person);
			return person;
		}

		public static Person CreatePerson()
		{
			var person = new Person();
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
			Console.WriteLine($"{person.FirstName} {person.LastName} {person.Age} {person.City} {person.Birthdate}");
		}

		public static DateOnly ReadDate()
		{
			var value = Console.ReadLine();

			if (!DateOnly.TryParse(value, out DateOnly number))
				Console.WriteLine("Invalid value, must be a DateOnly type");
			return number;
		}

		public static int ReadNumber()
		{
			var value = Console.ReadLine();

			if (!int.TryParse(value, out int number))
				Console.WriteLine("Invalid value, must be an integer");
			return number;
		}
	}
}


