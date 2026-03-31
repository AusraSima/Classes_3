using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_3
{
	internal class PersonCreator
	{
		public static Person Create()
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

		public static Person Create(Person person)
		{
			Console.WriteLine("Enter first name");
			person.FirstName = Console.ReadLine();
			Console.WriteLine("Enter last name");
			person.LastName = Console.ReadLine();
			Console.WriteLine("Enter city");
			person.City = Console.ReadLine();
			Console.WriteLine("Enter birthdate");
			person.Birthdate = DateOnly.Parse(Console.ReadLine());
			person.Age = Program.CalculateAge(person);
			return person;
		}
	}
}
