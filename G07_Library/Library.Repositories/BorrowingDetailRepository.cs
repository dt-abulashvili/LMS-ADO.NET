using Library.DTO.Borrowing;
using Library.DTO.Books;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public sealed class BorrowingDetailRepository
{
    private readonly string _connectionString;

    public BorrowingDetailRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public BorrowingDetailDto? Get(int bookId, int borrowingId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_GetBorrowingDetail";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@BorrowingID", borrowingId);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        if (!reader.Read()) return null;

        return new BorrowingDetailDto
        {
            BookID = (int)reader["BookID"],
            BorrowingID = (int)reader["BorrowingID"],
            Quantity = (int)reader["Quantity"],
            UnitPrice = (decimal)reader["UnitPrice"]
        };
    }

    public void Insert(BorrowingDetailDto dto)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_InsertBorrowingDetail";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", dto.BookID);
        cmd.Parameters.AddWithValue("@BorrowingID", dto.BorrowingID);
        cmd.Parameters.AddWithValue("@Quantity", dto.Quantity);
        cmd.Parameters.AddWithValue("@UnitPrice", dto.UnitPrice);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(BorrowingDetailDto dto)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_UpdateBorrowingDetail";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", dto.BookID);
        cmd.Parameters.AddWithValue("@BorrowingID", dto.BorrowingID);
        cmd.Parameters.AddWithValue("@Quantity", dto.Quantity);
        cmd.Parameters.AddWithValue("@UnitPrice", dto.UnitPrice);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(int bookId, int borrowingId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_DeleteBorrowingDetail";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@BookID", bookId);
        cmd.Parameters.AddWithValue("@BorrowingID", borrowingId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public IEnumerable<BookDto> GetBooksForBorrowing(int borrowingId)
    {
        using SqlConnection conn = new(_connectionString);
        using SqlCommand cmd = conn.CreateCommand();

        cmd.CommandText = "usp_GetBooksForBorrowing";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BorrowingID", borrowingId);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            yield return new BookDto
            {
                BookID = (int)reader["BookID"],
                Title = (string)reader["Title"],
                Annotation = reader["Annotation"] as string,
                PublisherID = reader["PublisherID"] as int?,
                ISBN = (string)reader["ISBN"],
                PublishedYear = (int)reader["PublishedYear"],
                Condition = (byte)reader["Condition"],
                Comment = reader["Comment"] as string,
                IsActive = (bool)reader["IsActive"],
                CreateDate = (DateTime)reader["CreateDate"],
                UpdateDate = reader["UpdateDate"] as DateTime?
            };
        }
    }
}

