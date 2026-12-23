using System;
using System.Collections.Generic;

namespace assignments01_advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q2: Container
            Container<int> container = new Container<int>();
            container.Add(10);
            Console.WriteLine("Container: " + container.Get());

            // Q4: Swap
            int a = 5;
            int b = 10;
            Swap(ref a, ref b);
            Console.WriteLine("Swap: " + a + ", " + b);

            // Q5: FindMax
            Console.WriteLine("Max: " + FindMax(10, 20));

            // Q14: SafeList
            SafeList<int> list = new SafeList<int>();
            list.Add(10);
            list.Add(20);
            Console.WriteLine("SafeList: " + list.Get(0));
            Console.WriteLine("Invalid Index: " + list.Get(5));

            // Q18: Static Members
            Counter<int>.Count = 5;
            Counter<string>.Count = 10;
            Console.WriteLine("Int Count: " + Counter<int>.Count);
            Console.WriteLine("String Count: " + Counter<string>.Count);

            // Q20: Cache
            Cache<int, string> cache = new Cache<int, string>();

            cache.Add(1, "Osama", 60);

            Console.WriteLine("Cache Get: " + cache.Get(1));
            Console.WriteLine("Contains: " + cache.Contains(1));

            cache.Remove(1);
            Console.WriteLine("After Remove: " + cache.Contains(1));

            Console.ReadKey();
        }
        #region Q1
        // Q1: A Generic Class is a class that works with different data types using a type parameter such as T.
        // Generics provide code reusability, type safety, and reduce code duplication.

        // Q3: Multiple Type Parameters allow a generic class to work with more than one data type.

        // Q4: A Generic Method is a method that works with different data types using a type parameter.
        #endregion
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        // Q5: FindMax returns the maximum value between two values.

        static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            if (a.CompareTo(b) > 0)
                return a;

            return b;
        }
        #region Q7
        // Q7: The struct constraint restricts T to Value Types.
        // Example: class Test<T> where T : struct { }
        #endregion
        #region Q8
        // Q8: The class constraint restricts T to Reference Types.
        // Example: class Test<T> where T : class { }
        #endregion
        #region Q9
        // Q9: The new() constraint requires a public parameterless constructor.
        // Example: class Test<T> where T : new() { }
        #endregion
        #region Q10
        // Q10: The interface constraint requires T to implement a specific interface.
        // Example: class Test<T> where T : IDisposable { }
        #endregion
        #region Q11
        // Q11: The base class constraint requires T to inherit from a specific class.
        // Example: class Test<T> where T : Animal { }
        #endregion
        #region Q12
        // Q12: Multiple constraints can be applied using commas.
        // Example: class Test<T> where T : Animal, IDisposable, new() { }

        #endregion
        #region Q13
        // Q13: default(T) returns the default value of the specified type.
        // int = 0, bool = false, Reference Type = null.

        #endregion
        #region Q15
        // Q15: Covariance uses out and allows a derived type to be used as a base type.
        // Example: interface IProducer<out T> { T Get(); }

        #endregion
        #region Q16
        // Q16: Contravariance uses in and allows a base type to be used as a derived type.
        // Example: interface IConsumer<in T> { void Print(T item); }
        #endregion
        #region Q17
        // Q17: Covariance uses out and returns values.
        // Contravariance uses in and accepts values.

        #endregion
        #region Q18
        // Q18: Each constructed generic type has its own separate static members.

        #endregion
        #region Q19
        // Q19: A class can inherit from a generic class by specifying its type.
        // Example: class IntContainer : Container<int> { }
        #endregion

    }

    // Q2: Generic Container Class
    class Container<T>
    {
        private T item;

        public void Add(T value)
        {
            item = value;
        }

        public T Get()
        {
            return item;
        }
    }

    // Q3: Pair with Multiple Type Parameters
    class Pair<TKey, TValue>
    {
        public TKey Key;
        public TValue Value;

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    // Q6: Generic Interface
    interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        void Delete(int id);
    }

    // Q10: Interface Constraint Example
    interface IPrintable
    {
        void Print();
    }

    // Q11: Base Class Constraint Example
    class Animal
    {
    }

    // Q14: SafeList
    class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
                return default(T);

            return items[index];
        }
    }

    // Q18: Static Members in Generic Types
    class Counter<T>
    {
        public static int Count = 0;
    }

    // Q20: Generic Cache with Expiration Support
    class Cache<TKey, TValue>
    {
        private Dictionary<TKey, (TValue Value, DateTime Expiry)> data
            = new Dictionary<TKey, (TValue, DateTime)>();

        public void Add(TKey key, TValue value, int seconds)
        {
            data[key] = (value, DateTime.Now.AddSeconds(seconds));
        }

        public TValue Get(TKey key)
        {
            if (Contains(key))
                return data[key].Value;

            return default(TValue);
        }

        public bool Contains(TKey key)
        {
            if (!data.ContainsKey(key))
                return false;

            if (DateTime.Now > data[key].Expiry)
            {
                data.Remove(key);
                return false;
            }

            return true;
        }

        public bool Remove(TKey key)
        {
            return data.Remove(key);
        }
    }
}