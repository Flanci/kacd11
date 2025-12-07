using System;
using System.Collections.Generic;
using System.IO;

public class MyVector<T>
{
    private T[] elementData;
    private int elementCount;
    private int capacityIncrement;

    // Конструктор 1
    public MyVector(int initialCapacity, int capacityIncrement)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Начальная емкость не может быть отрицательной");

        if (capacityIncrement < 0)
            throw new ArgumentOutOfRangeException(nameof(capacityIncrement), "Приращение емкости не может быть отрицательным");

        this.elementData = new T[initialCapacity];
        this.capacityIncrement = capacityIncrement;
        this.elementCount = 0;
    }

    //2)для создания пустого вектора с начальной ёмкостью и значением приращения ёмкости по умолчанию
    public MyVector(int initialCapacity) : this(initialCapacity, 0)
    {
    }

    //3)для создания пустого вектора с начальной ёмкостью по умолчанию(10) и значением приращения ёмкости по умолчанию (0)
    public MyVector() : this(10, 0)
    {
    }

    //4) Конструктор  для создания вектора и заполнения его элементами из передаваемого массива a
    public MyVector(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        this.elementCount = a.Length;
        this.elementData = new T[elementCount];
        this.capacityIncrement = 0;
        Array.Copy(a, elementData, elementCount);
    }

    // Метод для вывода вектора в консоль
    public void Print(string message = null)
    {
        if (!string.IsNullOrEmpty(message))
            Console.Write($"{message}: ");

        Console.Write("[");
        for (int i = 0; i < elementCount; i++)
        {
            Console.Write(elementData[i]);
            if (i < elementCount - 1)
                Console.Write(", ");
        }
        Console.WriteLine("]");
    }

    // Метод для получения строкового представления вектора
    public override string ToString()
    {
        var elements = new string[elementCount];
        for (int i = 0; i < elementCount; i++)
        {
            elements[i] = elementData[i]?.ToString() ?? "null";
        }
        return $"[{string.Join(", ", elements)}] (Size: {elementCount}, Capacity: {elementData.Length})";
    }

    // 5) Метод для добавления элемента в конец вектора
    public void Add(T e)
    {
        EnsureCapacity(elementCount + 1);
        elementData[elementCount] = e;
        elementCount++;
    }

    // 6) Метод для добавления элементов из массива.
    public void AddAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        EnsureCapacity(elementCount + a.Length);
        Array.Copy(a, 0, elementData, elementCount, a.Length);
        elementCount += a.Length;
    }

    // 7) Метод для удаления всех элементов из вектора.
    public void Clear()
    {
        for (int i = 0; i < elementCount; i++)
        {
            elementData[i] = default(T);
        }
        elementCount = 0;
    }

    // 8) Метод для проверки, находится ли указанный объект 
    public bool Contains(object o)
    {
        return IndexOf(o) != -1;
    }

    // 9) Метод для проверки, содержатся ли указанные объекты
    public bool ContainsAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (var item in a)
        {
            if (IndexOf(item) == -1)
                return false;
        }
        return true;
    }

    // 10) Метод для проверки пустоты
    public bool IsEmpty()
    {
        return elementCount == 0;
    }

    // 11) Метод для удаления указанного объекта
    public bool Remove(T o)
    {
        int index = IndexOf(o);
        if (index != -1)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }

    // 12) Метод для удаления указанных объектов
    public bool RemoveAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        bool modified = false;
        for (int i = 0; i < a.Length; i++)
        {
            if (Remove(a[i]))
                modified = true;
        }
        return modified;
    }

    // 13) Метод для оставления только указанных объектов
    public bool RetainAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        bool modified = false;
        var retainSet = new HashSet<T>(a);

        for (int i = elementCount - 1; i >= 0; i--)
        {
            if (!retainSet.Contains(elementData[i]))
            {
                RemoveAt(i);
                modified = true;
            }
        }
        return modified;
    }

    // 14) Метод для получения размера
    public int Size()
    {
        return elementCount;
    }

    // 15) Метод для возвращения массива объектов
    public object[] ToArray()
    {
        object[] array = new object[elementCount];
        for (int i = 0; i < elementCount; i++)
        {
            array[i] = elementData[i];
        }
        return array;
    }

    // 16) Метод для возвращения массива объектов
    public T[] ToArray(T[] a)
    {
        if (a == null)
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        if (a.Length < elementCount)
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        Array.Copy(elementData, a, elementCount);
        if (a.Length > elementCount)
            a[elementCount] = default(T);

        return a;
    }

    // 17) Метод для добавления элемента в указанную позицию
    public void Add(int index, T e)
    {
        if (index < 0 || index > elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        EnsureCapacity(elementCount + 1);
        if (index < elementCount)
        {
            Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
        }
        elementData[index] = e;
        elementCount++;
    }

    // 18) Метод для добавления элементов в указанную позицию
    public void AddAll(int index, T[] a)
    {
        if (index < 0 || index > elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        if (a == null)
            throw new ArgumentNullException(nameof(a));

        if (a.Length == 0)
            return;

        EnsureCapacity(elementCount + a.Length);
        if (index < elementCount)
        {
            Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
        }
        Array.Copy(a, 0, elementData, index, a.Length);
        elementCount += a.Length;
    }

    // 19) Метод для возвращения элемента в указанной позиции
    public T Get(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        return elementData[index];
    }
    // 20) Метод для возвращения индекса указанного объекта
    public int IndexOf(object o)
    {
        if (o == null)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (o.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }

    // 21) Метод для нахождения последнего вхождения указанного объекта
    public int LastIndexOf(object o)
    {
        if (o == null)
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (o.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }

    // 22) Метод для удаления и возвращения элемента в указанной позиции
    public T Remove(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T oldValue = elementData[index];
        int numMoved = elementCount - index - 1;
        if (numMoved > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numMoved);
        }
        elementData[--elementCount] = default(T);
        return oldValue;
    }

    // 23) Метод для замены элемента в указанной позиции
    public T Set(int index, T e)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T oldValue = elementData[index];
        elementData[index] = e;
        return oldValue;
    }

    // 24) Метод для возвращения части вектора
    public MyVector<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(fromIndex), "Начальный индекс не может быть отрицательным");

        if (toIndex > elementCount)
            throw new ArgumentOutOfRangeException(nameof(toIndex), "Конечный индекс превышает размер вектора");

        if (fromIndex > toIndex)
            throw new ArgumentException("Начальный индекс не может быть больше конечного");

        MyVector<T> subVector = new MyVector<T>(toIndex - fromIndex);
        for (int i = fromIndex; i < toIndex; i++)
        {
            subVector.Add(elementData[i]);
        }
        return subVector;
    }

    // 25) Метод для обращения к первому элементу вектора
    public T FirstElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");

        return elementData[0];
    }

    // 26) Метод для обращения к последнему элементу
    public T LastElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");

        return elementData[elementCount - 1];
    }

    // 27) Метод для удаления элемента в заданной позиции
    public void RemoveElementAt(int pos)
    {
        Remove(pos);
    }

    // 28) Метод для удаления нескольких подряд идущих элементов
    public void RemoveRange(int begin, int end)
    {
        if (begin < 0 || begin >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(begin), "Начальный индекс вне диапазона");

        if (end < 0 || end > elementCount)
            throw new ArgumentOutOfRangeException(nameof(end), "Конечный индекс вне диапазона");

        if (begin > end)
            throw new ArgumentException("Начальный индекс не может быть больше конечного");

        if (begin == end)
            return;

        int numMoved = elementCount - end;
        Array.Copy(elementData, end, elementData, begin, numMoved);

        int newSize = elementCount - (end - begin);
        for (int i = newSize; i < elementCount; i++)
        {
            elementData[i] = default(T);
        }
        elementCount = newSize;
    }

    // Вспомогательный метод для увеличения емкости
    private void EnsureCapacity(int minCapacity)
    {
        if (minCapacity > elementData.Length)
        {
            int newCapacity;
            if (capacityIncrement > 0)
            {
                newCapacity = elementData.Length + capacityIncrement;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;
            }
            else
            {
                newCapacity = elementData.Length * 2;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;
            }

            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, newArray, elementCount);
            elementData = newArray;
        }
    }

    //метод для удаления по индексу
    private void RemoveAt(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        int numMoved = elementCount - index - 1;
        if (numMoved > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numMoved);
        }
        elementData[--elementCount] = default(T);
    }

    // Свойства для доступа к полям
    public int Capacity => elementData.Length;
    public int ElementCount => elementCount;

    public T this[int index]
    {
        get => Get(index);
        set => Set(index, value);
    }
}

class Program
{
    static void Main()
    {
        MyVector<string> lines = ReadLinesFromFile("input.txt");

        MyVector<string> validIPs = FindValidIPs(lines);

        WriteIPsToFile(validIPs, "output.txt");

        Console.WriteLine("Найдено IP-адресов: " + validIPs.Size());
    }

    static MyVector<string> ReadLinesFromFile(string filePath)
    {
        MyVector<string> lines = new MyVector<string>();

        try
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Файл {filePath} не найден.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
        }

        return lines;
    }

    // Метод для поиска корректных IP-адресов
    static MyVector<string> FindValidIPs(MyVector<string> lines)
    {
        MyVector<string> validIPs = new MyVector<string>();

        for (int i = 0; i < lines.Size(); i++)
        {
            string line = lines.Get(i);
            FindIPsInLine(line, validIPs);
        }

        return validIPs;
    }

    // Метод для поиска IP-адресов в одной строке
    static void FindIPsInLine(string line, MyVector<string> validIPs)
    {
        if (string.IsNullOrEmpty(line))
            return;

        for (int start = 0; start < line.Length; start++)
        {
            for (int length = 7; length <= 15 && start + length <= line.Length; length++)
            {
                string substring = line.Substring(start, length);

                if (IsValidIPv4(substring, line, start))
                {
                    // Проверяем, что IP-адрес не пересекается с числами
                    if (!IslappingWithNumbers(line, start, length))
                    {
                        validIPs.Add(substring);
                        start += length - 1;
                        break;
                    }
                }
            }
        }
    }

    // Метод для проверки, является ли строка корректным  адресом
    static bool IsValidIPv4(string ip, string fullLine, int startIndex)
    {
        // Проверка формата
        string[] parts = ip.Split('.');
        if (parts.Length != 4)
            return false;

        foreach (string part in parts)
        {
            if (string.IsNullOrEmpty(part))
                return false;

            //  должен содержать только цифры
            foreach (char c in part)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            // Проверка на ведущие нули (кроме "0")
            if (part.Length > 1 && part[0] == '0')
                return false;

            // Проверка диапазона 0-255
            if (!int.TryParse(part, out int number))
                return false;

            if (number < 0 || number > 255)
                return false;
        }

        return true;
    }

    // Метод для проверки пересечения IP-адреса с числами
    static bool IslappingWithNumbers(string line, int start, int length)
    {
        int end = start + length - 1;

        // Проверка символа перед IP-адресом
        if (start > 0)
        {
            char prevChar = line[start - 1];
            if (char.IsDigit(prevChar) || prevChar == '.')
                return true;
        }

        // Проверка символа после IP-адреса
        if (end < line.Length - 1)
        {
            char nextChar = line[end + 1];
            if (char.IsDigit(nextChar) || nextChar == '.')
                return true;
        }

        if (end < line.Length - 1 && line[end] == '.')
        {
            if (char.IsDigit(line[end + 1]))
                return true;
        }

        return false;
    }

    static void WriteIPsToFile(MyVector<string> ips, string filePath)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                for (int i = 0; i < ips.Size(); i++)
                {
                    writer.WriteLine(ips.Get(i));
                }
            }

            Console.WriteLine($"Результат записан в файл {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при записи в файл: {ex.Message}");
        }
    }
}