namespace DesignPatterns.Creational.AbstractFactory;

// Two related products that must always come from the same "family" (database).
public interface IIdentifierQuoter
{
    string Quote(string identifier);
}

public interface IPagingBuilder
{
    string Page(string sql, int skip, int take);
}

/// <summary>Abstract factory: creates a matching family of SQL helpers.</summary>
public interface ISqlDialectFactory
{
    IIdentifierQuoter CreateQuoter();
    IPagingBuilder CreatePaging();
}

public sealed class SqlServerDialectFactory : ISqlDialectFactory
{
    public IIdentifierQuoter CreateQuoter() => new SqlServerQuoter();
    public IPagingBuilder CreatePaging() => new SqlServerPaging();

    private sealed class SqlServerQuoter : IIdentifierQuoter
    {
        public string Quote(string identifier) => $"[{identifier.Replace("]", "]]")}]";
    }

    private sealed class SqlServerPaging : IPagingBuilder
    {
        public string Page(string sql, int skip, int take) => $"{sql} OFFSET {skip} ROWS FETCH NEXT {take} ROWS ONLY";
    }
}

public sealed class PostgreSqlDialectFactory : ISqlDialectFactory
{
    public IIdentifierQuoter CreateQuoter() => new PostgreSqlQuoter();
    public IPagingBuilder CreatePaging() => new PostgreSqlPaging();

    private sealed class PostgreSqlQuoter : IIdentifierQuoter
    {
        public string Quote(string identifier) => $"\"{identifier.Replace("\"", "\"\"")}\"";
    }

    private sealed class PostgreSqlPaging : IPagingBuilder
    {
        public string Page(string sql, int skip, int take) => $"{sql} LIMIT {take} OFFSET {skip}";
    }
}

/// <summary>Client code: works with any dialect without knowing which one.</summary>
public sealed class QueryWriter(ISqlDialectFactory dialect)
{
    private readonly IIdentifierQuoter _quoter = dialect.CreateQuoter();
    private readonly IPagingBuilder _paging = dialect.CreatePaging();

    public string SelectPage(string table, string orderBy, int page, int pageSize)
    {
        var sql = $"SELECT * FROM {_quoter.Quote(table)} ORDER BY {_quoter.Quote(orderBy)}";
        return _paging.Page(sql, (page - 1) * pageSize, pageSize);
    }
}
