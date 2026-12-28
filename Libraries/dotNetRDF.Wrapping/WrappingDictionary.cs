using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace VDS.RDF.Wrapping;

public class WrappingDictionary<T, K>(GraphWrapperNode subject, INode predicate, NodeMapping<KeyValuePair<T, K>> nodeMapping, ValueMapping<KeyValuePair<T, K>> valueMapping) : IDictionary<T, K>
{
    public K this[T key]
    {
        get => TryGetValue(key, out var value)
            ? value
            : throw new KeyNotFoundException($"The key [{key}] was not found");

        set
        {
            Remove(key);
            Add(key, value);
        }
    }

    public ICollection<T> Keys => Pairs
        .Select(x => x.Key)
        .Distinct()
        .ToList();

    public ICollection<K> Values => Pairs
        .Select(l => l.Value)
        .ToList();

    public int Count => Statements.Count();

    public bool IsReadOnly => false;

    public void Add(T key, K value) => Add(new KeyValuePair<T, K>(key, value));

    public void Add(KeyValuePair<T, K> item)
    {
        if (ContainsKey(item.Key))
        {
            throw new ArgumentException($"The key [{item.Key}] already exists");
        }

        subject.Graph.Assert(subject, predicate, nodeMapping(item, subject.Graph));
    }

    public void Clear()
    {
        subject.Graph.Retract(Statements);
    }

    public bool Contains(KeyValuePair<T, K> item) => Pairs.Contains(item);

    public bool ContainsKey(T key)
    {
        return Pairs
            .Any(pair => KeyEquals(pair, key));
    }

    public void CopyTo(KeyValuePair<T, K>[] array, int arrayIndex) => Pairs.ToArray().CopyTo(array, arrayIndex);

    public IEnumerator<KeyValuePair<T, K>> GetEnumerator() => Pairs.GetEnumerator();

    public bool Remove(T key) => RemoveWhere(pair => KeyEquals(pair, key));

    public bool Remove(KeyValuePair<T, K> item) => RemoveWhere(pair => pair.Equals(item));

    public bool TryGetValue(T key, out K value)
    {
        var values = Pairs.Where(pair => KeyEquals(pair, key)).Select(pair => pair.Value).ToArray();

        value = values.SingleOrDefault()!;

        return values.Length > 0;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private IEnumerable<Triple> Statements => subject.Graph.GetTriplesWithSubjectPredicate(subject, predicate);

    private IEnumerable<KeyValuePair<T, K>> Pairs => Statements.Select(PairFrom);

    private KeyValuePair<T, K> PairFrom(Triple statement) => valueMapping(statement.Object.In(subject.Graph));

    private static bool KeyEquals(KeyValuePair<T, K> pair, T key) => EqualityComparer<T>.Default.Equals(pair.Key, key);

    private bool RemoveWhere(Func<KeyValuePair<T, K>, bool> matches)
    {
        var statements = Statements.Where(statement => matches(PairFrom(statement))).ToArray();

        subject.Graph.Retract(statements);

        return statements.Length > 0;
    }
}
