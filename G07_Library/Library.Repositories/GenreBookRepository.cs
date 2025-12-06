using Library.DTO.Books;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public sealed class GenreBookRepository
{
    private readonly string _connectionString;

    public GenreBookRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public void AssignGenreToBook(int bookId, int genreId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_AssignGenre";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@GenreID", genreId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void UnassignAuthorFromBook(int bookId, int genreId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_UnassignGenre";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@GenreID", genreId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public IEnumerable<GenreDto> GetGenresForBook(int bookId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_GetGenresForBook";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BookID", bookId);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            yield return new GenreDto
            {
                GenreID = (int)reader["GenreID"],
                Name = (string)reader["Name"].ToString()!,
                ParentID = reader["ParentID"] as int?,
                Description = reader["Description"].ToString()!,
                IsForKids = (bool)reader["IsForKids"],
                IsActive = (bool)reader["IsActive"],
                CreateDate = (DateTime)reader["CreateDate"],
                UpdateDate = reader["UpdateDate"] as DateTime?
            };
        }
    }
}
