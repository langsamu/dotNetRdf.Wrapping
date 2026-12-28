using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace VDS.RDF.Wrapping;

public class WrappingDictionary<T, K>(GraphWrapperNode subject, INode predicate, NodeMapping<KeyValuePair<T, K>> nodeMapping, ValueMapping<KeyValuePair<T, K>> valueMapping) : IDictionary<T, K>
{
    public K this[T key]
    {
        get => Pairs
            .Where(k => EqualityComparer<T>.Default.Equals(k.Key, key))
            .Select(x => x.Value)
            .Single();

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

    public bool IsReadOnly => throw new NotImplementedException();

    public void Add(T key, K value) => Add(new KeyValuePair<T, K>(key, value));

    public void Add(KeyValuePair<T, K> item) => subject.Graph.Assert(subject, predicate, nodeMapping(item, subject.Graph));

    public void Clear()
    {
        subject.Graph.Retract(Statements);
    }

    public bool Contains(KeyValuePair<T, K> item)
    {
        throw new NotImplementedException();
    }

    public bool ContainsKey(T key)
    {
        return Pairs
            .Select(v => v.Key)
            .Any(k => EqualityComparer<T>.Default.Equals(k, key));
    }

    public void CopyTo(KeyValuePair<T, K>[] array, int arrayIndex)
    {
        throw new NotImplementedException();
    }

    public IEnumerator<KeyValuePair<T, K>> GetEnumerator()
    {
        throw new NotImplementedException();
    }

    public bool Remove(T key)
    {
        var contains = ContainsKey(key);

        var t = Statements
            .Where(t => EqualityComparer<T>.Default.Equals(PairFrom(t).Key, key));
        subject.Graph.Retract(t);

        return contains;
    }

    public bool Remove(KeyValuePair<T, K> item)
    {
        throw new NotImplementedException();
    }

    public bool TryGetValue(T key, out K value)
    {
        throw new NotImplementedException();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private IEnumerable<Triple> Statements => subject.Graph.GetTriplesWithSubjectPredicate(subject, predicate);

    private IEnumerable<KeyValuePair<T, K>> Pairs => Statements.Select(PairFrom);

    private KeyValuePair<T, K> PairFrom(Triple statement) => valueMapping(statement.Object.In(subject.Graph));
}
