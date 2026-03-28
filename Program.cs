using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace task23
{
    public class MyHashMap<K, V> : IEnumerable<KeyValuePair<K, V>>
    {
        private class Entry
        {
            public K Key { get; set; }
            public V Value { get; set; }
            public Entry Next { get; set; }

            public Entry(K key, V value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private Entry[] table;
        private int size;
        private float loadFactor;
        private static readonly int DEFAULT_CAPACITY = 16;
        private static readonly float DEFAULT_LOAD_FACTOR = 0.75f;

        public MyHashMap() : this(DEFAULT_CAPACITY, DEFAULT_LOAD_FACTOR) { }
        public MyHashMap(int initialCapacity) : this(initialCapacity, DEFAULT_LOAD_FACTOR) { }

        public MyHashMap(int initialCapacity, float loadFactor)
        {
            if (initialCapacity <= 0)
                throw new ArgumentException("Начальная ёмкость должна быть положительной");
            if (loadFactor <= 0 || float.IsNaN(loadFactor))
                throw new ArgumentException("Коэффициент загрузки должен быть положительным");

            table = new Entry[initialCapacity];
            this.loadFactor = loadFactor;
            size = 0;
        }

        private int GetIndex(object key)
        {
            if (key == null)
                return 0;
            int hash = key.GetHashCode();
            return Math.Abs(hash) % table.Length;
        }

        public void Clear()
        {
            table = new Entry[table.Length];
            size = 0;
        }

        public bool ContainsKey(object key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            int index = GetIndex(key);
            Entry current = table[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                    return true;
                current = current.Next;
            }
            return false;
        }

        public V Get(object key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            int index = GetIndex(key);
            Entry current = table[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                    return current.Value;
                current = current.Next;
            }
            return default(V);
        }

        public bool IsEmpty()
        {
            return size == 0;
        }

        public HashSet<K> KeySet()
        {
            var set = new HashSet<K>();
            foreach (var entry in table)
            {
                Entry current = entry;
                while (current != null)
                {
                    set.Add(current.Key);
                    current = current.Next;
                }
            }
            return set;
        }

        public void Put(K key, V value)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            if (size >= table.Length * loadFactor)
                Resize();

            int index = GetIndex(key);
            Entry current = table[index];

            if (current == null)
            {
                table[index] = new Entry(key, value);
                size++;
                return;
            }

            while (true)
            {
                if (current.Key.Equals(key))
                {
                    return;
                }
                if (current.Next == null)
                    break;
                current = current.Next;
            }

            current.Next = new Entry(key, value);
            size++;
        }

        private void Resize()
        {
            int newCapacity = table.Length * 2;
            Entry[] newTable = new Entry[newCapacity];

            foreach (var entry in table)
            {
                Entry current = entry;
                while (current != null)
                {
                    Entry next = current.Next;
                    int newIndex = Math.Abs(current.Key.GetHashCode()) % newCapacity;
                    current.Next = newTable[newIndex];
                    newTable[newIndex] = current;
                    current = next;
                }
            }

            table = newTable;
        }

        public bool Remove(object key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            int index = GetIndex(key);
            Entry current = table[index];
            Entry prev = null;

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    if (prev == null)
                        table[index] = current.Next;
                    else
                        prev.Next = current.Next;
                    size--;
                    return true;
                }
                prev = current;
                current = current.Next;
            }
            return false;
        }

        public int Size()
        {
            return size;
        }

        public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
        {
            foreach (var entry in table)
            {
                Entry current = entry;
                while (current != null)
                {
                    yield return new KeyValuePair<K, V>(current.Key, current.Value);
                    current = current.Next;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public enum VariableType
    {
        Int,
        Float,
        Double,
        Unknown
    }

    public class VariableInfo
    {
        public VariableType Type { get; set; }
        public string Value { get; set; }

        public VariableInfo(VariableType type, string value)
        {
            Type = type;
            Value = value;
        }
    }

    class Program
    {
        static void Main()
        {
            string inputFile = "C:\\Users\\lazar\\Desktop\\inputt23.txt";
            string outputFile = "C:\\Users\\lazar\\Desktop\\outputt23.txt";

            if (!File.Exists(inputFile))
            {
                Console.WriteLine($"Файл {inputFile} не найден!");
                Console.ReadKey();
                return;
            }

            string fileContent = File.ReadAllText(inputFile);
            MyHashMap<string, VariableInfo> variables = new MyHashMap<string, VariableInfo>();

            string pattern = @"\b(int|float|double)\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(\d+)\s*;";
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Multiline);
            List<string> invalidDefinitions = new List<string>();
            List<string> redefinitions = new List<string>();

            Console.WriteLine("Обработка определений переменных\n");
            MatchCollection matches = regex.Matches(fileContent);

            foreach (Match match in matches)
            {
                string typeStr = match.Groups[1].Value.ToLower();
                string varName = match.Groups[2].Value;
                string value = match.Groups[3].Value;
                VariableType type;
                switch (typeStr)
                {
                    case "int":
                        type = VariableType.Int;
                        break;
                    case "float":
                        type = VariableType.Float;
                        break;
                    case "double":
                        type = VariableType.Double;
                        break;
                    default:
                        type = VariableType.Unknown;
                        break;
                }

                Console.WriteLine($"Найдено определение: {typeStr} {varName} = {value};");

                if (variables.ContainsKey(varName))
                {
                    redefinitions.Add($"Переменная '{varName}' уже определена ранее. Текущее определение игнорируется: {typeStr} {varName} = {value};");
                    Console.WriteLine($"ПРЕДУПРЕЖДЕНИЕ: Переопределение переменной '{varName}' (игнорируется)");
                }
                else
                {
                    variables.Put(varName, new VariableInfo(type, value));
                    Console.WriteLine($"Добавлена переменная: {typeStr} {varName} = {value}");
                }
                Console.WriteLine();
            }

            string allDefinitionsPattern = @"\b([A-Za-z_][A-Za-z0-9_]*)\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*([^;]+)\s*;";
            Regex allDefinitionsRegex = new Regex(allDefinitionsPattern, RegexOptions.Multiline);
            MatchCollection allMatches = allDefinitionsRegex.Matches(fileContent);

            foreach (Match match in allMatches)
            {
                string typeStr = match.Groups[1].Value;
                string varName = match.Groups[2].Value;
                string value = match.Groups[3].Value;

                if (typeStr.ToLower() != "int" && typeStr.ToLower() != "float" && typeStr.ToLower() != "double")
                {
                    string definition = $"{typeStr} {varName} = {value};";
                    if (!invalidDefinitions.Contains(definition))
                    {
                        invalidDefinitions.Add(definition);
                    }
                }

                if (!Regex.IsMatch(value.Trim(), @"^\d+$"))
                {
                    string definition = $"{typeStr} {varName} = {value};";
                    if (!invalidDefinitions.Contains(definition))
                    {
                        invalidDefinitions.Add(definition);
                    }
                }
            }

            if (invalidDefinitions.Count > 0)
            {
                Console.WriteLine("\nНекорректные определения \n");
                foreach (string invalid in invalidDefinitions)
                {
                    Console.WriteLine($"{invalid}");
                }
                Console.WriteLine();
            }

            if (redefinitions.Count > 0)
            {
                Console.WriteLine("\nПереопределения переменных \n");
                foreach (string redef in redefinitions)
                {
                    Console.WriteLine($"{redef}");
                }
                Console.WriteLine();
            }

            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                writer.WriteLine("Результат обработки \n");

                if (variables.IsEmpty())
                {
                    writer.WriteLine("Корректные определения не найдены.");
                }
                else
                {
                    writer.WriteLine("название типа => имя_переменной(значение)");
                    var keys = new List<string>(variables.KeySet());
                    keys.Sort();

                    foreach (string varName in keys)
                    {
                        VariableInfo info = variables.Get(varName);
                        string typeStr = "";

                        switch (info.Type)
                        {
                            case VariableType.Int:
                                typeStr = "int";
                                break;
                            case VariableType.Float:
                                typeStr = "float";
                                break;
                            case VariableType.Double:
                                typeStr = "double";
                                break;
                        }

                        writer.WriteLine($"{typeStr} => {varName}({info.Value})");
                    }
                }

                if (invalidDefinitions.Count > 0)
                {
                    writer.WriteLine("\nНекорректные определения ");
                    foreach (string invalid in invalidDefinitions)
                    {
                        writer.WriteLine(invalid);
                    }
                }

                if (redefinitions.Count > 0)
                {
                    writer.WriteLine("\nПереопределения переменных ");
                    foreach (string redef in redefinitions)
                    {
                        writer.WriteLine(redef);
                    }
                }
            }

            Console.WriteLine("\nРезультат обработки \n");
            Console.WriteLine($"Всего корректных переменных: {variables.Size()}\n");

            if (variables.IsEmpty())
            {
                Console.WriteLine("Корректные определения не найдены.");
            }
            else
            {
                Console.WriteLine("название типа => имя_переменной(значение)");

                var keys = new List<string>(variables.KeySet());
                keys.Sort();

                foreach (string varName in keys)
                {
                    VariableInfo info = variables.Get(varName);
                    string typeStr = "";

                    switch (info.Type)
                    {
                        case VariableType.Int:
                            typeStr = "int";
                            break;
                        case VariableType.Float:
                            typeStr = "float";
                            break;
                        case VariableType.Double:
                            typeStr = "double";
                            break;
                    }

                    Console.WriteLine($"{typeStr} => {varName}({info.Value})");
                }
            }

            Console.WriteLine($"\nРезультат сохранён в файл: {outputFile}");
            Console.ReadKey();
        }
    }
}
