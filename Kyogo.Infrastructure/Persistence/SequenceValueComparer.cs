using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Kyogo.Infrastructure.Persistence;

internal static class SequenceValueComparer
{
    public static ValueComparer<TCollection> Create<TCollection, TElement>()
        where TCollection : class, IEnumerable<TElement>
        => new(
            (left, right) => ReferenceEquals(left, right) || (left != null && right != null && left.SequenceEqual(right)),
            collection => collection == null
                ? 0
                : collection.Aggregate(0, (hash, element) => HashCode.Combine(hash, EqualityComparer<TElement>.Default.GetHashCode(element!))),
            collection => collection == null ? null! : (TCollection)(object)collection.ToList());
}