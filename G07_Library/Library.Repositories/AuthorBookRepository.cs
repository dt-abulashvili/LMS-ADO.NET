using Library.DTO.People;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public sealed class AuthorBookRepository
{
    private readonly string _connectionString;

    public AuthorBookRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public void AssignAuthorToBook(int bookId, int authorId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_AssignAuthor";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@AuthorID", authorId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void UnassignAuthorFromBook(int bookId, int authorId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_UnassignAuthor";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@AuthorID", authorId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public IEnumerable<AuthorDto> GetAuthorsForBook(int bookId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_GetAuthorsForBook";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BookID", bookId);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            yield return new AuthorDto
            {
                AuthorID = (int)reader["AuthorID"],
                FirstName = reader["FirstName"].ToString()!,
                LastName = reader["LastName"] as string,
                Gender = Convert.ToChar(reader["Gender"]),
                BirthDate = reader["BirthDate"] as DateTime?,
                NationalityID = reader["NationalityID"] as int?,
                CityID = reader["CityID"] as int?,
                Biography = reader["Biography"] as string,
                Comment = reader["Comment"] as string,
                IsActive = (bool)reader["IsActive"],
                CreateDate = (DateTime)reader["CreateDate"],
                UpdateDate = reader["UpdateDate"] as DateTime?
            };
        }
    }
}
