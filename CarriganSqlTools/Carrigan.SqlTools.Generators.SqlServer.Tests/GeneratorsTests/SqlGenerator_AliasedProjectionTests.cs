using Carrigan.SqlTools.Base.Tests.Helpers;
using Carrigan.SqlTools.Base.Tests.TestEntities.Attributes;
using Carrigan.SqlTools.SqlServer;
using Carrigan.SqlTools.SqlGenerators;

namespace Carrigan.SqlTools.Generators.SqlServer.Tests.GeneratorsTests;

public sealed class SqlGenerator_AliasedProjectionTests
{
    [Fact]
    public void SelectAll_WithAliasedColumns()
    {
        SqlGenerator<AliasEntity> generator = new();
        SqlQuery query = generator.SelectAll();

        string expectedSql =
            """
            SELECT [AliasEntity].[Id], [AliasEntity].[TestColumn] AS [AnAlias], [AliasEntity].[NoAlias] FROM [AliasEntity]
            """;

        Assert.Equal(expectedSql, query.QueryText);
        SqlQueryTestHelper.AssertParameterCount(query, 0);
    }

    [Fact]
    public void SelectById_WithAliasedColumns()
    {
        SqlGenerator<TableWithAliases> generator = new();
        TableWithAliases entity = new() { Id = 42 };
        SqlQuery query = generator.SelectById(entity);

        string expectedSql =
            """
            SELECT [TableWithAliases].[Id] AS [TableId], [TableWithAliases].[Name] FROM [TableWithAliases] WHERE ([TableWithAliases].[Id] = @Id_1)
            """;

        Assert.Equal(expectedSql, query.QueryText);
        SqlQueryTestHelper.AssertSingleParameterValue(query, 42);
    }
}
