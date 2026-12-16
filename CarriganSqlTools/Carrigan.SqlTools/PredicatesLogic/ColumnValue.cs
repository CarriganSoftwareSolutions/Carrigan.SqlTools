
using Carrigan.SqlTools.Dialects;
using Carrigan.SqlTools.Expressions;
using Carrigan.SqlTools.Fragments;

namespace Carrigan.SqlTools.PredicatesLogic;

/// <summary>
/// Represents the predicate <c>Column = Value</c> for use in SQL <c>WHERE</c> or <c>JOIN</c> conditions.
/// This class is a convenience wrapper that reduces the boilerplate required to compare a column
/// against a constant value using the SQL equality operator (<c>=</c>).
/// </summary>
public class ColumnValue : Predicates
{
    /// <summary>
    /// The composed predicate (e.g., <c>[T].[Column] = @Parameter_Column</c>) that this class builds.
    /// </summary>
    protected readonly Predicates value;

    /// <summary>
    /// Initializes a new instance of the <see cref="ColumnValue"/> class,
    /// representing a predicate that compares a column to a constant value using
    /// the SQL equality operator (<c>=</c>).
    /// </summary>
    /// <param name="left">
    /// The left-hand side of the predicate, representing the column to compare. This is used to construct
    /// </param>
    /// <param name="parameterValue">
    /// The constant value to compare against the column in the generated SQL.
    /// </param>
    public ColumnValue(Column left, object? parameterValue) : this(CreateValue(left, parameterValue))
    {
    }

    /// <summary>
    /// Private constructor used to ensure the base <see cref="Predicates"/> type is constructed
    /// with the composed predicate as a child node.
    /// </summary>
    /// <param name="equal">The composed <see cref="Equal"/> predicate.</param>
    private ColumnValue(Equal equal) : base([equal]) =>
        value = equal;

    /// <summary>
    /// Factory method that creates the <see cref="Equal"/> predicate comparing the column to the parameter value.
    /// </summary>
    /// <param name="left">
    /// The left-hand side of the predicate, representing the column to compare. This is used to construct
    /// </param>
    /// <param name="parameterValue">
    /// The constant value to compare against the column in the generated SQL.
    /// </param>
    /// <returns>An equality predicate comparing the column to the generated parameter.</returns>
    //TODO: Give this method a better name.
    protected static Equal CreateValue(Column left, object? parameterValue)
    {
        Parameter right = new(parameterValue, left.ColumnParameterTag);

        return new Equal(left, right);
    }

    /// <summary>
    /// Produces the SQL fragment represented by this predicate.
    /// </summary>
    /// <param name="dialect">The SQL dialect used to render the predicate.</param>
    /// <returns>
    /// The SQL fragment represented by this predicate, e.g., <c>[T].[Column] = @Parameter_Column</c>.
    /// </returns>
    public override IEnumerable<ISqlFragment> ToSqlFragments(ISqlDialects dialect)
    {
        foreach (ISqlFragment fragment in value.ToSqlFragments(dialect))
            yield return fragment;
    }
}
