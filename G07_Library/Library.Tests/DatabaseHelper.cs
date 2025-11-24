using Microsoft.Data.SqlClient;

namespace Library.Tests
{
    internal static class DatabaseHelper
    {
        private const string ConnectionString = "Server=.;Database=G07_Library_DEV;Integrated Security=True;TrustServerCertificate=True;";

        internal static void ClearDatabase()
        {
            using SqlConnection connection = new(ConnectionString);
            connection.Open();
            //todo: Clear all other tables and reset their identity columns.
            using SqlCommand command = new(@"
                delete from Countries;
                dbcc checkident ('Countries', reseed, 0);
            ", connection);
            command.ExecuteNonQuery();
        }

        internal static void SeedDatabase()
        {
            using SqlConnection connection = new(ConnectionString);
            connection.Open();
            //todo: Seed all other necessary tables with minimum 3 records in each of them.
            using SqlCommand command = new(@"
                insert into Countries (Name, Description) values
                ('USA', 'United States of America'),
                ('Canada', 'Country in North America'),
                ('Armenia', 'Country in Caucasus');
            ", connection);
            command.ExecuteNonQuery();
        }
    }
}
