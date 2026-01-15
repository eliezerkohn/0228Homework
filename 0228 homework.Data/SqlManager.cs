using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace _0228_homework.Data
{
    public class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; } = -1;
    }

    public class SqlManager
    {
        private string _connectionString = @"Data Source=.\sqlexpress; Initial Catalog=People; Integrated Security=true;";

        public List<Person> GetAllPeople()
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT * FROM People";

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            List<Person> people = new();

            while (reader.Read())
            {
                people.Add(new Person
                {
                    Id = (int)reader["Id"],
                    FirstName = (string)reader["FirstName"],
                    LastName = (string)reader["LastName"],
                    Age = (int)reader["Age"]
                });
            }

            return people;
        }

        public void AddPerson(Person person)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
        INSERT INTO People (FirstName, LastName, Age)
        VALUES (@FirstName, @LastName, @Age);
    ";

            cmd.Parameters.AddWithValue("@FirstName", person.FirstName);
            cmd.Parameters.AddWithValue("@LastName", person.LastName);
            cmd.Parameters.AddWithValue("@Age", person.Age);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void AddPeople(List<Person> people)
        {
           foreach (Person person in people)
            {
                AddPerson(person);
            }
        }
    }
}
