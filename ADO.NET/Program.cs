
// Amir Moeini Rad
// August 13, 2025

// Main Concept: Using pure ADO.NET to connect to a local SQL Server database.
// ADO.NET Classes used in this example:
// (1) SqlConnection
// (2) SqlCommand
// (3) SqlDataReader

// NuGet Package
using Microsoft.Data.SqlClient;


namespace AdoNetDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---------------");
            Console.WriteLine("Pure ADO.NET...");
            Console.WriteLine("---------------\n");


            // Local SQL Server connection string
            // Make sure to change the connection string according to your SQL Server instance.
            string connectionString = "Server=.\\SQLSERVER2022;Database=TestDB;Trusted_Connection=True;TrustServerCertificate=True;";


            // A list to hold the SQL query results
            // The table data in the database will be mapped to MyClass.
            List<MyClass> result = [];


            // Establishing the connection to the database.
            // The 'using' statement is used to ensure that the connection object is properly disposed of after use.
            // 'SqlConnection' is used to connect to a SQL Server database.
            using var connection = new SqlConnection(connectionString);
            {
                connection.Open();
                Console.WriteLine("Connection to SQL Server established successfully.\n");


                // SQL command to be executed on the database.
                // 'Customer': name of the table in the database.
                // You can manually create a table in the database (using SQL Server Management Studio) with the following columns:
                // - Id (int, primary key)
                // - Name (nvarchar(100))
                // - PhoneNumber (bigint)
                // - Address (nvarchar(255))
                string MySqlCommand = "SELECT * FROM Customer";


                // 'SqlCommand' represents a T-SQL command or a Stored Procedure (SP) and a database connection.
                // Here, the 'using' statement is used to ensure that the command object is disposed of after use.
                using SqlCommand command = new(MySqlCommand, connection);


                // Executing the SQL command.
                // 'SqlDataReader' is used to read the results of the SQL command executed against the database.
                // The retrieved data will be then mapped to a C# object (MyClass).
                // Here, the 'using' statement is used to ensure that the SqlDataReader object is disposed of after use.
                using SqlDataReader reader = command.ExecuteReader();
                {
                    Console.WriteLine("Querying the Database...");
                    Console.WriteLine("Manually mapping query results to a C# object...");
                    Console.WriteLine("The mapping stage can be done automatically using Dapper or Entity Framework ORMs...\n");
                    while (reader.Read())
                    {
                        var item = new MyClass
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name")).Trim(),
                            PhoneNumber = reader.GetInt64(reader.GetOrdinal("PhoneNumber")),
                            Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address"))
                        };

                        // Adding each record data in the table as a MyClass object to the result list.
                        result.Add(item);
                    }
                }
            }


            // Display results
            foreach (var item in result)
            {
                Console.WriteLine($"Id: {item.Id} \nName: {item.Name} \nPhone: {"0" + item.PhoneNumber.ToString()} \nAddress: {item.Address}\n");
            }


            Console.WriteLine("Done.");
        }
    }



    ///////////////////////////////////////////////////////



    // The class to map the SQL query results to a C# object.
    // The field types must match the SQL table column types.
    internal class MyClass
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public long PhoneNumber { get; set; }
        public string? Address { get; set; }
    }
}
