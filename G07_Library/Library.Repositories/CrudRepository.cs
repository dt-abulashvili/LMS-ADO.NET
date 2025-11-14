using Library.DTO.Shared;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public abstract class CrudRepository<TDto> : BaseRepository<TDto>
{
    protected CrudRepository(string connectionString) : base(connectionString) { }

    protected abstract string GetProcedureName { get; }
    protected abstract string SearchProcedureName { get; }
    protected abstract string InsertProcedureName { get; }
    protected abstract string UpdateProcedureName { get; }
    protected abstract string DeleteProcedureName { get; }

    protected abstract TDto MapFromReader(SqlDataReader reader);
    protected abstract SqlParameter[] GetInsertParameters(TDto dto);
    protected abstract SqlParameter[]? GetUpdateParameters(TDto dto);

    public virtual TDto? GetById(int id)
    {
        return ExecuteReaderSingle(GetProcedureName, MapFromReader, new SqlParameter("@ID", id));
    }

    public virtual IEnumerable<TDto> Search(string text)
    {
        return ExecuteReader(SearchProcedureName, MapFromReader, new SqlParameter("@SearchText", text ?? (object)DBNull.Value));
    }

    public virtual int Insert(TDto dto)
    {
        var outputIdParameter = new SqlParameter("@NewID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };

        var parameters = GetInsertParameters(dto).ToList();
        parameters.Add(outputIdParameter);

        ExecuteNonQuery(InsertProcedureName, parameters.ToArray());

        return (int)outputIdParameter.Value;
    }

    public virtual void Update(TDto dto) => ExecuteNonQuery(UpdateProcedureName, GetUpdateParameters(dto));

    public virtual void Delete(int id) => ExecuteNonQuery(DeleteProcedureName, new SqlParameter("@ID", id));
}
