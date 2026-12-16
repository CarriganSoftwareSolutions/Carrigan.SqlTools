using Carrigan.SqlTools.Base.Tests.Helpers;
using Carrigan.SqlTools.Base.Tests.TestEntities;
using Carrigan.SqlTools.Exceptions;
using Carrigan.SqlTools.Expressions;
using Carrigan.SqlTools.IdentifierTypes;
using Carrigan.SqlTools.JoinTypes;
using Carrigan.SqlTools.PostgreSql;
using Carrigan.SqlTools.PredicatesLogic;
using Carrigan.SqlTools.Sets;
using Carrigan.SqlTools.SqlGenerators;
using Carrigan.SqlTools.Tags;

//ignore spelling: finalrow

namespace Carrigan.SqlTools.Generators.PostgreSql.Tests.GeneratorTests;

public sealed class AliasedMutationTests
{
    private static readonly SqlGenerator<JoinLeftTable> Generator = new();

    private static Column ResultColumn(ISelectable source, string name) =>
        Assert.IsType<Column>(Assert.Single(source.SelectTags.GetByResultColumns([name])).SqlExpression, exactMatch: false);

    private static Join InnerJoinRightTable
    {
        get
        {
            TableAlias alias = new("finalrow");
            From from = new From<JoinLastTable>(alias);
            return new InnerJoin<JoinLastTable>(new Equal(new Column<JoinRightTable>(nameof(JoinRightTable.LastId)), ResultColumn(from, nameof(JoinLastTable.Id))), alias);
        }
    }

    private static And CreateWhere(Join join) =>
        new 
        (
            new Equal(new Column<JoinLeftTable>(nameof(JoinLeftTable.RightId)), new Column<JoinRightTable>(nameof(JoinRightTable.Id))),
            new ColumnValue(ResultColumn(join, nameof(JoinLastTable.Id)), 7)
        );

    [Fact]
    public void Delete_AliasedUsingJoin()
    {
        Join join = InnerJoinRightTable;
        SqlQuery query = Generator.Delete<JoinRightTable>([TableTag.Get<JoinRightTable>()], join, CreateWhere(join));

        Assert.Equal("DELETE FROM \"Left\" USING \"Right\" INNER JOIN \"Last\" AS \"finalrow\" ON (\"Right\".\"LastId\" = \"finalrow\".\"Id\") WHERE ((\"Left\".\"RightId\" = \"Right\".\"Id\") AND (\"finalrow\".\"Id\" = $1))", query.QueryText);
        SqlQueryTestHelper.AssertSingleParameterName(query, "$1");
        SqlQueryTestHelper.AssertSingleParameterValue(query, 7);
    }

    [Fact]
    public void Update_AliasedFromJoin()
    {
        Join join = InnerJoinRightTable;
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));
        SqlQuery query = Generator.Update<JoinRightTable>(values, columns, [TableTag.Get<JoinRightTable>()], join, CreateWhere(join));

        Assert.Equal("UPDATE \"Left\" SET \"Col1\" = $1 FROM \"Right\" INNER JOIN \"Last\" AS \"finalrow\" ON (\"Right\".\"LastId\" = \"finalrow\".\"Id\") WHERE ((\"Left\".\"RightId\" = \"Right\".\"Id\") AND (\"finalrow\".\"Id\" = $2))", query.QueryText);
        SqlQueryTestHelper.AssertParameterCount(query, 2);
        SqlQueryTestHelper.AssertParameterValue(query, "$1", "Updated");
        SqlQueryTestHelper.AssertParameterValue(query, "$2", 7);
    }

    [Fact]
    public void Mutation_Update_HiddenPhysicalTable_Exception()
    {
        Join join = InnerJoinRightTable;
        Predicates where = new ColumnValue(new Column<JoinLastTable>(nameof(JoinLastTable.Id)), 7);
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));
        TableTag[] sources = [TableTag.Get<JoinRightTable>()];

        Assert.Throws<InvalidTableException>(() => Generator.Update<JoinRightTable>(values, columns, sources, join, where));
    }

    [Fact]
    public void Mutation_Delete_HiddenPhysicalTable_Exception()
    {
        Join join = InnerJoinRightTable;
        Predicates where = new ColumnValue(new Column<JoinLastTable>(nameof(JoinLastTable.Id)), 7);
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));
        TableTag[] sources = [TableTag.Get<JoinRightTable>()];

        Assert.Throws<InvalidTableException>(() => Generator.Delete<JoinRightTable>(sources, join, where));
    }

    [Fact]
    public void Mutation_Update_TargetTableCannotBeReferencedInsideSourceJoin_Exception()
    {
        Predicates on = new Equal(new Column<JoinLeftTable>(nameof(JoinLeftTable.RightId)), new Column<JoinLastTable>(nameof(JoinLastTable.Id)));
        Joins joins = new InnerJoin<JoinLastTable>(on);
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));
        TableTag[] sources = [TableTag.Get<JoinRightTable>()];

        Assert.Throws<InvalidTableException>(() => Generator.Update<JoinRightTable>(values, columns, sources, joins, null));
    }

    [Fact]
    public void Mutation_Delete_TargetTableCannotBeReferencedInsideSourceJoin_Exception()
    {
        Predicates on = new Equal(new Column<JoinLeftTable>(nameof(JoinLeftTable.RightId)), new Column<JoinLastTable>(nameof(JoinLastTable.Id)));
        Joins joins = new InnerJoin<JoinLastTable>(on);
        JoinLeftTable values = new() { Col1 = "Updated" };
        ColumnCollection<JoinLeftTable> columns = new(nameof(JoinLeftTable.Col1));
        TableTag[] sources = [TableTag.Get<JoinRightTable>()];

        Assert.Throws<InvalidTableException>(() => Generator.Delete<JoinRightTable>(sources, joins, null));
    }

    [Fact]
    [Obsolete("Use the Aggregate Select Count instead.")]
    public void SelectCount_AliasedJoin()
    {
        TableAlias alias = new("r");
        From from = new From<JoinRightTable>(alias);
        Column id = ResultColumn(from, nameof(JoinRightTable.Id));
        Join join = new InnerJoin<JoinRightTable>(new Equal(new Column<JoinLeftTable>(nameof(JoinLeftTable.RightId)), id), alias);
        SelectTag select = new(id, "IgnoredAlias");
        SqlQuery query = Generator.SelectCount(true, select, join, null);

        Assert.Equal("SELECT COUNT(DISTINCT \"r\".\"Id\") FROM \"Left\" INNER JOIN \"Right\" AS \"r\" ON (\"Left\".\"RightId\" = \"r\".\"Id\")", query.QueryText);
        Assert.Empty(query.Parameters);
    }
}
