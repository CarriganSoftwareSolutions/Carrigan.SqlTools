using Carrigan.Core.Enums;
using Carrigan.Core.Extensions;
using Carrigan.SqlTools.Attributes;
using Carrigan.SqlTools.Expressions;
using Carrigan.SqlTools.IdentifierTypes;
using Carrigan.SqlTools.JoinTypes;
using Carrigan.SqlTools.Tags;

namespace Carrigan.SqlTools.SqlGenerators;

public static class ITableExpressionExtensions
{
    public static Column GetColumnByExpression(this ITableExpression tableExpression, SqlExpression sqlExpression) =>
        tableExpression
            .GetColumnByExpressions(sqlExpression)
            .Single();

    public static IEnumerable<Column> GetColumnByExpressions(this ITableExpression tableExpression, params IEnumerable<SqlExpression> sqlExpressions) =>
        tableExpression
            .SelectTags
            .GetByExpressions(sqlExpressions)
            .Select(select => GetReferenceColumn(tableExpression, select));

    [ExternalOnly]
    public static Column GetColumnByColumnAlias(this ITableExpression tableExpression, string columnAlias) =>
        tableExpression
            .GetColumnByColumnAliases(new ColumnAlias(columnAlias))
            .Single();

    public static Column GetColumnByColumnAlias(this ITableExpression tableExpression, ColumnAlias columnAliasTag) =>
        tableExpression
            .GetColumnByColumnAliases(columnAliasTag)
            .Single();

    [ExternalOnly]
    public static IEnumerable<Column> GetColumnByColumnAliases(this ITableExpression tableExpression, params IEnumerable<string> columnAliases) =>
        tableExpression
            .GetColumnByColumnAliases
            (
                columnAliases
                    .Materialize(NullOrWhiteSpaceOptionsEnum.ArgumentException)
                    .Select(columnAlias => new ColumnAlias(columnAlias))
            );

    public static IEnumerable<Column> GetColumnByColumnAliases(this ITableExpression tableExpression, params IEnumerable<ColumnAlias> columnAliasTags)
    {
        SelectTags? derivedSelectTags = tableExpression switch
        {
            From { FromFragment: Subquery subquery } => subquery.SelectTags,
            Join join => join.DerivedSelectTags,
            _ => null
        };

        return derivedSelectTags is not null
            ? derivedSelectTags.GetByColumnAliases(columnAliasTags).Select(select => select.ToColumn(tableExpression.TableAlias))
            : tableExpression.SelectTags.GetByColumnAliases(columnAliasTags).Select(select => GetReferenceColumn(tableExpression, select));
    }


    [ExternalOnly]
    public static Column GetColumnByResultColumn(this ITableExpression tableExpression, string resultColumnName) =>
        tableExpression
            .GetColumnByResultColumns(new ResultColumnName(resultColumnName))
            .Single();

    public static Column GetColumnByResultColumn(this ITableExpression tableExpression, ResultColumnName resultColumnName) =>
        tableExpression
            .GetColumnByResultColumns(resultColumnName)
            .Single();

    [ExternalOnly]
    public static IEnumerable<Column> GetColumnByResultColumns(this ITableExpression tableExpression, params IEnumerable<string> resultColumnNames) =>
        tableExpression
            .GetColumnByResultColumns
            (
                resultColumnNames
                    .Materialize(NullOrWhiteSpaceOptionsEnum.ArgumentException)
                    .Select(resultColumnName => new ResultColumnName(resultColumnName))
            );

    public static  IEnumerable<Column> GetColumnByResultColumns(this ITableExpression tableExpression, params IEnumerable<ResultColumnName> resultColumnName) =>
        tableExpression
            .SelectTags            
            .GetByResultColumns(resultColumnName)
            .Select(select => GetReferenceColumn(tableExpression, select));

    private static Column GetReferenceColumn(ITableExpression tableExpression, SelectTag selectTag) =>
        tableExpression is From or Join && selectTag.SqlExpression is Column column
            ? column
            : selectTag.ToColumn(tableExpression.TableAlias);
}
