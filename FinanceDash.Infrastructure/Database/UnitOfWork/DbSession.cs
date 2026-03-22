using System.Data;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace FinanceDash.Infrastructure.Database.UnitOfWork;

public class DbSession : IDisposable
{
    public IDbConnection Connection { get; }
    public IDbTransaction? Transaction { get; set; }

    static DbSession()
    {
        SqlMapper.AddTypeHandler(new GuidTypeHandler());
    }

    public DbSession(IConfiguration configuration)
    {
        Connection = new SqliteConnection(configuration.GetConnectionString("DefaultConnection"));
        Connection.Open();
    }

    public void Dispose()
    {
        Transaction?.Dispose();
        Connection?.Dispose();
    }
}

public class GuidTypeHandler : SqlMapper.TypeHandler<Guid>
{
    public override Guid Parse(object value)
    {
        if (value is byte[] bytes) return new Guid(bytes);
        if (value is string str) return Guid.Parse(str);
        return Guid.Parse(value.ToString()!);
    }

    public override void SetValue(IDbDataParameter parameter, Guid value)
    {
        parameter.Value = value.ToString();
    }
}
