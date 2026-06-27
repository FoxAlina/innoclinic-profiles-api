using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace InnoclinicProfiles.Infrastructure.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> ApplySearch<T>(this IQueryable<T> query, string? searchValue, string? propertyName)
    {
        var allowedProperties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(propertyName)
            || string.IsNullOrWhiteSpace(searchValue)
            || allowedProperties.Contains(propertyName))
            return query;

        var property = typeof(T).GetProperty(propertyName);

        if (property == null)
            throw new ArgumentException($"Property '{propertyName}' not found.");

        if (property.PropertyType != typeof(string))
            throw new ArgumentException($"Property '{propertyName}' must be a string.");

        var parameter = Expression.Parameter(typeof(T), "x");
        var propertyExpression = Expression.Property(parameter, property);

        var efFunctions = Expression.Property(null, typeof(EF), nameof(EF.Functions));

        var ilikeMethod = typeof(NpgsqlDbFunctionsExtensions)
            .GetMethod(
                nameof(NpgsqlDbFunctionsExtensions.ILike),
                new[]
                {
                    typeof(DbFunctions),
                    typeof(string),
                    typeof(string)
                });

        var pattern = $"%{searchValue}%";

        var body = Expression.Call(
            ilikeMethod!,
            efFunctions,
            propertyExpression,
            Expression.Constant(pattern));

        var predicate = Expression.Lambda<Func<T, bool>>(body, parameter);

        return query.Where(predicate);
    }
}
