using Carrigan.SqlTools.Base.Tests.Helpers;
using Carrigan.SqlTools.Base.Tests.TestEntities;
using Carrigan.SqlTools.Exceptions;
using Carrigan.SqlTools.Expressions;
using Carrigan.SqlTools.IdentifierTypes;
using Carrigan.SqlTools.JoinTypes;
using Carrigan.SqlTools.PredicatesLogic;
using Carrigan.SqlTools.Sets;
using Carrigan.SqlTools.SqlGenerators;
using Carrigan.SqlTools.SqlServer;
using Carrigan.SqlTools.Tags;

namespace Carrigan.SqlTools.Generators.SqlServer.Tests.GeneratorsTests;

public sealed class AliasedMutationTests
{
    private static readonly SqlGenerator<JoinLeftTable> Generator = new();

    private static Column ResultColumn(ISelectable source, string name) =>
        Assert.IsType<Column>(Assert.Single(source.SelectTags.GetByResultColumns([name])).SqlExpression, exactMatch: false);

    private static Join InnerJoinRightTable
    {
        get
        {
            TableAlias alias = new("r");
            From from = new From<JoinRightTable>(alias);
            return new InnerJoin<JoinRightTable>(new Equal(new Column<JoinLeftTable>(nameof(JoinLeftTable.RightId)), ResultColumn(from, nameof(JoinRightTable.Id))), alias);
        }
    }

    [Fact]
    public void Delete_AliasedJoin()
    {
        Join join = InnerJoinRightTable;
        SqlQuery query = Generator.Delete(join, new ColumnValue(ResultColumn(join, nameof(JoinRightTable.Id)), 7));

        Assert.Equal("DELETE [Left] FROM [Left] INNER JOIN [Right] AS [r] ON ([Left].[RightId] = [r].[Id]) WHERE ([r].[Id] = @Id_1)", query.QueryText);
        SqlQueryTestHelper.AssertSingleParameterName(query, "@Id_1");
        SqlQueryTestHelper.AssertSingleParameterValue(query, 7);
    }

    [Fact]
    public void Update_AliasedJoin()
    {
        Join join = InnerJoinRightTable;
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));
        SqlQuery query = Generator.Update(values, columns, join, new ColumnValue(ResultColumn(join, nameof(JoinRightTable.Id)), 7));

        Assert.Equal("UPDATE [Left] SET [Left].[Col1] = @Col1_1 FROM [Left] INNER JOIN [Right] AS [r] ON ([Left].[RightId] = [r].[Id]) WHERE ([r].[Id] = @Id_2)", query.QueryText);
        SqlQueryTestHelper.AssertParameterCount(query, 2);
        SqlQueryTestHelper.AssertParameterValue(query, "@Col1_1", "Updated");
        SqlQueryTestHelper.AssertParameterValue(query, "@Id_2", 7);
    }

    [Fact]
    public void Mutation_Delete_HiddenPhysicalTable_Exception()
    {
        Join join = InnerJoinRightTable;
        Predicates where = new ColumnValue(new Column<JoinRightTable>(nameof(JoinRightTable.Id)), 7);
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));

        Assert.Throws<InvalidTableException>(() => Generator.Delete(join, where));
    }

    [Fact]
    public void Mutation_Delete_GetWhereFromAlias()
    {
        Join join = InnerJoinRightTable;
        Predicates where = new ColumnValue(join.GetColumnByResultColumn("Id"), 7);
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));
        SqlQuery query = Generator.Update(values, columns, join, new ColumnValue(ResultColumn(join, nameof(JoinRightTable.Id)), 7));

        Assert.Equal("UPDATE [Left] SET [Left].[Col1] = @Col1_1 FROM [Left] INNER JOIN [Right] AS [r] ON ([Left].[RightId] = [r].[Id]) WHERE ([r].[Id] = @Id_2)", query.QueryText);
        SqlQueryTestHelper.AssertParameterCount(query, 2);
        SqlQueryTestHelper.AssertParameterValue(query, "@Col1_1", "Updated");
        SqlQueryTestHelper.AssertParameterValue(query, "@Id_2", 7);
    }

    [Fact]
    public void Mutation_Update_HiddenPhysicalTable_Exception()
    {
        Join join = InnerJoinRightTable;
        Predicates where = new ColumnValue(new Column<JoinRightTable>(nameof(JoinRightTable.Id)), 7);
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));

        Assert.Throws<InvalidTableException>(() => Generator.Update(values, columns, join, where));
    }

    [Fact]
    [Obsolete("Use the Aggregate Select Count instead.")]
    public void SelectCount_AliasedJoin()
    {
        Join join = InnerJoinRightTable;
        SelectTag select = new(ResultColumn(join, nameof(JoinRightTable.Id)), "IgnoredAlias");
        SqlQuery query = Generator.SelectCount(true, select, join, null);

        Assert.Equal("SELECT COUNT(DISTINCT [r].[Id]) FROM [Left] INNER JOIN [Right] AS [r] ON ([Left].[RightId] = [r].[Id])", query.QueryText);
        Assert.Empty(query.Parameters);
    }
}
