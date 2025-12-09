using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MY_ARRAY_LIST
{
    public class MyArrayList<T> : IEnumerable<T>
    {
        private T[] elementData;
        private int size;

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < size; i++)
            {
                yield return elementData[i];
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        //1
        public MyArrayList()
        {
            elementData = new T[10];
            size = 0;
        }

        //2
        public MyArrayList(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException("Массив не может быть пустым");

            size = a.Length;
            elementData = new T[size];
            Array.Copy(a, elementData, size);
        }

        //3
        public MyArrayList(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException("Ёмкость не может быть отрицательной");

            elementData = capacity == 0 ? Array.Empty<T>() : new T[capacity];
            size = 0;
        }

        //4
        public void Add(T element)
        {
            EnsureCapacity(size + 1);
            elementData[size] = element;
            size++;
        }

        //5
        public void AddAll(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть пустым");

            if (array.Length == 0)
                return;

            EnsureCapacity(size + array.Length);
            Array.Copy(array, 0, elementData, size, array.Length);
            size += array.Length;
        }

        //6
        public void Clear()
        {
            for (int i = 0; i < size; i++)
            {
                elementData[i] = default(T);
            }
            size = 0;
        }

        //7
        public bool Contains(object obj)
        {
            if (obj == null)
            {
                for (int i = 0; i < size; i++)
                {
                    if (elementData[i] == null)
                        return true;
                }
            }
            else if (obj is T)
            {
                T item = (T)obj;
                EqualityComparer<T> comparer = EqualityComparer<T>.Default;
                for (int i = 0; i < size; i++)
                {
                    if (comparer.Equals(elementData[i], item))
                        return true;
                }
            }
            return false;
        }

        //8
        public bool ContainsAll(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть пустым");

            foreach (T item in array)
            {
                if (!Contains(item))
                    return false;
            }
            return true;
        }

        //9
        public bool IsEmpty() => size == 0;

        //10
        public bool Remove(object obj)
        {
            int index = IndexOf(obj);
            if (index >= 0)
            {
                Remove(index);
                return true;
            }
            return false;
        }

        //11
        public bool RemoveAll(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть пустым");

            bool modified = false;
            for (int i = size - 1; i >= 0; i--)
            {
                if (Array.IndexOf(array, elementData[i]) != -1)
                {
                    Remove(i);
                    modified = true;
                }
            }
            return modified;
        }

        //12
        public bool RetainAll(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть пустым");

            bool modified = false;
            for (int i = size - 1; i >= 0; i--)
            {
                if (Array.IndexOf(array, elementData[i]) == -1)
                {
                    Remove(i);
                    modified = true;
                }
            }
            return modified;
        }

        //13
        public int Size() => size;

        //14
        public T[] ToArray()
        {
            T[] result = new T[size];
            Array.Copy(elementData, 0, result, 0, size);
            return result;
        }

        //15
        public T[] ToArray(T[] array)
        {
            if (array == null)
                return ToArray();

            if (array.Length < size)
            {
                return ToArray();
            }

            Array.Copy(elementData, 0, array, 0, size);

            if (array.Length > size)
            {
                array[size] = default(T);
            }

            return array;
        }

        //16
        public void Add(int index, T element)
        {
            CheckIndexForAdd(index);
            EnsureCapacity(size + 1);

            if (index < size)
            {
                Array.Copy(elementData, index, elementData, index + 1, size - index);
            }

            elementData[index] = element;
            size++;
        }

        //17
        public void AddAll(int index, T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть пустым");

            CheckIndexForAdd(index);

            if (array.Length == 0)
                return;

            EnsureCapacity(size + array.Length);

            if (index < size)
            {
                Array.Copy(elementData, index, elementData, index + array.Length, size - index);
            }

            Array.Copy(array, 0, elementData, index, array.Length);
            size += array.Length;
        }

        //18
        public T Get(int index)
        {
            CheckIndex(index);
            return elementData[index];
        }

        //19
        public int IndexOf(object obj)
        {
            if (obj == null)
            {
                for (int i = 0; i < size; i++)
                {
                    if (elementData[i] == null)
                        return i;
                }
            }
            else if (obj is T)
            {
                T item = (T)obj;
                EqualityComparer<T> comparer = EqualityComparer<T>.Default;
                for (int i = 0; i < size; i++)
                {
                    if (comparer.Equals(elementData[i], item))
                        return i;
                }
            }
            return -1;
        }

        //20
        public int LastIndexOf(object obj)
        {
            if (obj == null)
            {
                for (int i = size - 1; i >= 0; i--)
                {
                    if (elementData[i] == null)
                        return i;
                }
            }
            else if (obj is T)
            {
                T item = (T)obj;
                EqualityComparer<T> comparer = EqualityComparer<T>.Default;
                for (int i = size - 1; i >= 0; i--)
                {
                    if (comparer.Equals(elementData[i], item))
                        return i;
                }
            }
            return -1;
        }

        //21
        public T Remove(int index)
        {
            CheckIndex(index);
            T oldValue = elementData[index];

            int numMoved = size - index - 1;
            if (numMoved > 0)
            {
                Array.Copy(elementData, index + 1, elementData, index, numMoved);
            }

            elementData[--size] = default(T);
            return oldValue;
        }

        //22
        public T Set(int index, T element)
        {
            CheckIndex(index);
            T oldValue = elementData[index];
            elementData[index] = element;
            return oldValue;
        }

        //23
        public MyArrayList<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > size || fromIndex > toIndex)
                throw new ArgumentOutOfRangeException("Недопустимый диапазон индексов");

            MyArrayList<T> subList = new MyArrayList<T>(toIndex - fromIndex);
            for (int i = fromIndex; i < toIndex; i++)
            {
                subList.Add(elementData[i]);
            }
            return subList;
        }

        //-----------------------------------------------------------------------------
        private void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementData.Length)
            {
                int newCapacity = elementData.Length == 0 ? 4 : elementData.Length + (elementData.Length >> 1) + 1;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;

                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, 0, newArray, 0, size);
                elementData = newArray;
            }
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(
                    $"Индекс {index} выходит за границы массива. Размер массива: {size}");
        }

        private void CheckIndexForAdd(int index)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(
                    $"Индекс {index} выходит за границы массива. Размер массива: {size}");
        }

        public override string ToString()
        {
            var items = new string[size];
            for (int i = 0; i < size; i++)
            {
                items[i] = elementData[i]?.ToString() ?? "null";
            }
            return $"[{string.Join(", ", items)}]";
        }

    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("                                     ПРОВЕРКА РЕАЛИЗАЦИИ MY_ARRAY_LIST");

            MyArrayList<int> list1 = new MyArrayList<int>();
            Console.WriteLine($"\nПустой конструктор: {list1}, размер: {list1.Size()}");

            int[] array = { 1, 2, 3, 4, 5 };
            MyArrayList<int> list2 = new MyArrayList<int>(array);
            Console.WriteLine($"Конструктор из массива: {list2}");

            MyArrayList<int> list3 = new MyArrayList<int>(20);
            list3.Add(100);
            list3.Add(200);
            Console.WriteLine($"Конструктор с ёмкостью 20: {list3}");

            int[] resultArray = list2.ToArray();
            Console.WriteLine($"\nПечать массива из list2: [{string.Join(", ", resultArray)}]");
            Console.WriteLine($"Длина массива из list2: {resultArray.Length}");

            Console.WriteLine($"\nList2 содержит 2? {list2.Contains(2)}");
            Console.WriteLine($"List2 содержит 123456? {list2.Contains(123456)}");

            Console.WriteLine($"\nList1 пуст? {list1.IsEmpty()}");
            Console.WriteLine($"List3 пуст? {list2.IsEmpty()}");

            MyArrayList<int> subList = list2.SubList(0, 3);
            Console.WriteLine($"\nSubList(0, 3): {subList}");
            try
            {
                list2.SubList(100, 10);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"SubList(100, 10): {ex.Message}");
            }

            Console.Read();
        }   
    }
}
