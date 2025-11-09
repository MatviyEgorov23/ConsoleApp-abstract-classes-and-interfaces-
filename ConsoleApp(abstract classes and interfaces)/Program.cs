using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_abstract_classes_and_interfaces_
{
    // 1. Створення інтерфейсу IOutput
    public interface IOutput
    {
        /// <summary>
        /// Відображає інформацію.
        /// </summary>
        void Show();

        /// <summary>
        /// Відображає інформацію та додаткове інформаційне повідомлення.
        /// </summary>
        /// <param name="info">Інформаційне повідомлення для відображення.</param>
        void Show(string info);
    }

    // 2. Створення класу MyArray, який імплементує IOutput
    public class MyArray : IOutput
    {
        private int[] _data; // Внутрішній масив

        /// <summary>
        /// Конструктор для ініціалізації масиву випадковими значеннями.
        /// </summary>
        /// <param name="size">Розмір масиву.</param>
        public MyArray(int size)
        {
            if (size <= 0)
            {
                throw new ArgumentException("Розмір масиву має бути додатнім.");
            }

            _data = new int[size];
            InitializeRandomly();
        }

        /// <summary>
        /// Приватний метод для заповнення масиву випадковими числами.
        /// </summary>
        private void InitializeRandomly()
        {
            Random rand = new Random();
            for (int i = 0; i < _data.Length; i++)
            {
                _data[i] = rand.Next(1, 100); // Числа від 1 до 99
            }
        }

        // 3. Імплементація методів інтерфейсу IOutput

        /// <summary>
        /// Реалізація методу Show() інтерфейсу IOutput.
        /// Відображає на екран елементи масиву.
        /// </summary>
        public void Show()
        {
            Console.WriteLine("--- Відображення масиву ---");

            Console.WriteLine($"Елементи масиву: [{string.Join(", ", _data)}]");
            Console.WriteLine("---------------------------");
        }

        /// <summary>
        /// Реалізація методу Show(string info) інтерфейсу IOutput.
        /// Відображає на екрані елементи масиву та інформаційне повідомлення.
        /// </summary>
        /// <param name="info">Інформаційне повідомлення.</param>
        public void Show(string info)
        {
            // Спочатку виводимо інформаційне повідомлення
            Console.WriteLine($"\n*** Інформаційне повідомлення: {info} ***");

            // Потім викликаємо основний метод відображення
            Show();
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Тестування класу MyArray, що імплементує IOutput\n");

            try
            {
                // Створення екземпляра класу MyArray
                int arraySize = 5;
                MyArray myArray = new MyArray(arraySize);

                // Виклик методу Show() без параметрів
                Console.WriteLine("--- Тест 1: Виклик MyArray.Show() ---");
                myArray.Show();

                Console.WriteLine("\n====================================\n");

                // Виклик методу Show(string info) з параметром
                string message = "Тестове повідомлення про масив розміром " + arraySize;
                Console.WriteLine("--- Тест 2: Виклик MyArray.Show(string info) ---");
                myArray.Show(message);

                Console.WriteLine("\n====================================\n");

                // Виклик через змінну типу інтерфейсу IOutput
                IOutput outputObject = myArray;
                string interfaceMessage = "Виклик через змінну типу IOutput демонструє поліморфізм";
                Console.WriteLine("--- Тест 3: Виклик через інтерфейс IOutput.Show(string info) ---");
                outputObject.Show(interfaceMessage);

            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}