using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace сильная_библиотека
{
    internal class Program
    {


        static void Main(string[] args)
        {
List<Book> books = new List<Book>();
      
            while (true)
            {
            Console.Clear();
            Console.WriteLine("МЕНЮ");
            Console.WriteLine("1. добавить книгу");
            Console.WriteLine("2. показать все книги");
            Console.WriteLine("3. поиск книги по названию");
            Console.WriteLine("4. удалить книгу по названию");
            Console.WriteLine("5. сохранить билиотеку");
            Console.WriteLine("6. загрузить библиотеку");
            Console.WriteLine("7. изменить информацию о книге");
            Console.WriteLine("8. сортировать книги по критерию");
            Console.WriteLine("9. отобразить книги одного автора");
            Console.WriteLine("10. посчитать количество книг");
            Console.WriteLine("11. вывод книг находящихся в 1 месте");
            Console.WriteLine("12. вывести книги в указанном временом диапозоне");
            Console.WriteLine("13. выход(НЕ ЗАБУДЬТЕ СОХРАНИТЬ)");
            Console.Write("выберите опцию: ");

            

            
                string option = Console.ReadLine();
                try
                {


                    switch (option)
                    {
                        case "1":

                            Console.Clear();
                            Console.Write("введите название книги: ");
                            string titleOfBook = Console.ReadLine();
                            Console.Write("укажите автора книги: ");
                            string authorName = Console.ReadLine();
                            Console.Write("год написания книги: ");
                            int date = 0;
                        pidor:
                            try
                            {
                                date = Convert.ToInt32(Console.ReadLine());
                            }
                            catch
                            {
                                Console.WriteLine("возникла ошибка, некоректный ввод данных");
                                Console.ReadKey();
                                goto pidor;
                            }

                            Console.Write("место хранения книги: ");
                            string place = Console.ReadLine();
                            books.Add(new Book(titleOfBook, authorName, date, place));
                            break;

                        case "2":
                            Console.Clear();
                            foreach (var item in books)
                            {
                                Console.WriteLine($"{item.BookName}, {item.AuthorName}, {item.Date}, {item.PlacingInUrHome}");
                            }
                            Console.ReadKey();
                            break;

                        case "3":
                            Console.Clear();
                            Console.Write("Введите название книги: ");
                            string name = Console.ReadLine();
                            int counter = 0;
                            foreach (var item in books)
                            {
                                if (item.BookName == name)
                                {
                                    Console.WriteLine($"{item.BookName}, {item.AuthorName}, {item.Date}, {item.PlacingInUrHome}");
                                    counter++;
                                }

                            }
                            if (counter == 0)
                                Console.WriteLine("книг не найдено");
                            Console.ReadKey();
                            break;

                        case "4":
                            Console.Clear();
                            Console.Write("Введите название книги: ");
                            name = Console.ReadLine();
                            counter = 0;
                            List<int> id = new List<int>();
                            foreach (var item in books)
                            {
                                if (item.BookName == name)
                                {
                                    id.Add(counter);
                                }
                                counter++;
                            }
                            switch (id.Count)
                            {
                                case 0:
                                    Console.WriteLine("не найдено обьектов");
                                    Console.ReadKey();
                                    break;
                                case 1:
                                    books.RemoveAt(id[0]);
                                    Console.WriteLine("обьект удален");
                                    Console.ReadKey();
                                    break;

                                default:
                                    Console.WriteLine("найдено более 1 книги");
                                    Console.WriteLine($"введите опции по сортировке\n1. автор\n2. год\nопция: ");
                                    name = Console.ReadLine();
                                    Console.Write("данные опции: ");
                                    string name1 = Console.ReadLine();

                                    counter = 0;
                                    id = new List<int>();
                                    switch (name)
                                    {
                                        case "1":
                                            foreach (var item in books)
                                            {
                                                if (item.AuthorName == name1)
                                                {
                                                    id.Add(counter);
                                                }
                                                counter++;
                                            }
                                            break;
                                        case "2":
                                            foreach (var item in books)
                                            {
                                                if (Convert.ToString(item.Date) == name1)
                                                {
                                                    id.Add(counter);
                                                }
                                                counter++;
                                            }
                                            break;
                                    }

                                    books.RemoveAt(id[0]);
                                    Console.WriteLine("обьект удален");
                                    Console.ReadKey();

                                    break;


                            }
                            break;

                        case "5":
                            List<string> good = new List<string>();
                            foreach (var item in books)
                            {
                                good.Add(item.BookName);
                                good.Add(item.AuthorName);
                                good.Add(Convert.ToString(item.Date));
                                good.Add(item.PlacingInUrHome);
                            }
                            string[] goodsi = good.ToArray();
                            Console.Clear();
                            Console.WriteLine("введите путь для сохранения:");
                            string path = Console.ReadLine();

                            try
                            {
                                StreamWriter stream = File.CreateText(path);
                                for (global::System.Int32 i = 0; i < goodsi.Length - 1; i++)
                                {
                                    stream.WriteLine(goodsi[i]);
                                }
                                stream.Write(goodsi[goodsi.Length - 1]);
                                stream.Close();
                                Console.WriteLine("сохранено");
                            }
                            catch
                            {
                                Console.WriteLine("возникла проблема");
                            }

                            Console.ReadKey();
                            break;



                        case "6":
                            books = new List<Book>();
                            Console.Clear();
                            Console.WriteLine("введите путь к файлу:");
                            string reallyPath = Console.ReadLine();

                            try
                            {
                                string[] textIn = File.ReadAllLines(reallyPath);
                                for (global::System.Int32 i = 0; i < textIn.Length / 4; i++)
                                {
                                    books.Add(new Book(textIn[4 * i], textIn[4 * i + 1], Convert.ToInt32(textIn[4 * i + 2]), textIn[4 * i + 3]));
                                }
                                Console.WriteLine("загружено");
                            }
                            catch {
                                Console.WriteLine("ошибка");
                            }
                            Console.ReadKey();
                            break;

                        case "7":
                            Console.Clear();
                            Console.Write("введите название книги: ");
                            string renamer = Console.ReadLine();
                            List<Book> books1 = new List<Book>();
                            foreach (var book in books)
                            {
                                if (book.BookName == renamer)
                                    books1.Add(book);

                            }
                            if (books1.Count == 1)
                            {
                                for (global::System.Int32 i = 0; i < books.Count; i++)
                                {
                                    if (books[i].BookName == renamer)
                                        books1.RemoveAt(i);
                                }
                                goto skip;
                            }

                            Book sexy;
                            foreach (var item in books1)
                            {
                                Console.WriteLine($"ваша книга автора {item.AuthorName}, {item.Date}, находящаяся в {item.PlacingInUrHome}?");
                                if (Console.ReadLine() == "да")
                                {
                                    sexy = item;
                                    books.Remove(item);

                                    break;
                                }

                            }
                        skip:
                            Console.Write("новый автор: ");
                            authorName = Console.ReadLine();
                            Console.Write("год написания книги: ");

                            date = Convert.ToInt32(Console.ReadLine());
                            Console.Write("место расположения: ");
                            place = Console.ReadLine();
                            books.Add(new Book(renamer, authorName, date, place));
                            break;

                        case "8":
                            Console.Clear();
                            Console.WriteLine("введите тип сортировки (1 для сортировки по названию, 2 для сортировки по автору, \n3 для сортировки по дате, 4 для сортировке по расположению в доме):");
                            string type = Console.ReadLine();
                            Console.WriteLine("введите как сортировать, 1 для возрастания 2 для убывания:");
                            string typeDescOrAsc = Console.ReadLine();
                            switch (type)
                            {
                                case "1":
                                    List<string> names = new List<string>();
                                    foreach (var book in books)
                                    {
                                        names.Add(book.BookName);
                                    }
                                    if (typeDescOrAsc == "1")
                                        names.Sort();
                                    else
                                    {
                                        names.Sort();
                                        names.Reverse();
                                    }
                                    List<Book> books2 = new List<Book>();
                                    foreach (var item in names)
                                    {
                                        foreach (var item1 in books)
                                        {
                                            if (item == item1.BookName)
                                                books2.Add(item1);
                                        }
                                    }
                                    for (global::System.Int32 i = 0; i < books.Count; i++)
                                    {
                                        books[i] = books2[i];
                                    }
                                    break;

                                case "2":
                                    List<string> Authornames = new List<string>();
                                    foreach (var book in books)
                                    {
                                        Authornames.Add(book.AuthorName);
                                    }
                                    if (typeDescOrAsc == "1")
                                        Authornames.Sort();
                                    else
                                    {
                                        Authornames.Sort();
                                        Authornames.Reverse();
                                    }
                                    books2 = new List<Book>();
                                    foreach (var item in Authornames)
                                    {
                                        foreach (var item1 in books)
                                        {
                                            if (item == item1.AuthorName)
                                                books2.Add(item1);
                                        }
                                    }
                                    for (global::System.Int32 i = 0; i < books.Count; i++)
                                    {
                                        books[i] = books2[i];
                                    }
                                    break;

                                case "3":
                                    List<int> data = new List<int>();
                                    foreach (var book in books)
                                    {
                                        data.Add(book.Date);
                                    }
                                    if (typeDescOrAsc == "1")
                                        data.Sort();
                                    else
                                    {
                                        data.Sort();
                                        data.Reverse();
                                    }
                                    books2 = new List<Book>();
                                    foreach (var item in data)
                                    {
                                        foreach (var item1 in books)
                                        {
                                            if (item == item1.Date)
                                                books2.Add(item1);
                                        }
                                    }
                                    for (global::System.Int32 i = 0; i < books.Count; i++)
                                    {
                                        books[i] = books2[i];
                                    }
                                    break;

                                case "4":
                                    List<string> placing = new List<string>();
                                    foreach (var book in books)
                                    {
                                        placing.Add(book.PlacingInUrHome);
                                    }
                                    if (typeDescOrAsc == "1")
                                        placing.Sort();
                                    else
                                    {
                                        placing.Sort();
                                        placing.Reverse();
                                    }
                                    books2 = new List<Book>();
                                    foreach (var item in placing)
                                    {
                                        foreach (var item1 in books)
                                        {
                                            if (item == item1.PlacingInUrHome)
                                                books2.Add(item1);
                                        }
                                    }
                                    for (global::System.Int32 i = 0; i < books.Count; i++)
                                    {
                                        books[i] = books2[i];
                                    }
                                    break;

                            }
                            Console.WriteLine("сортировка завершена");
                            Console.ReadKey();
                            break;

                        case "9":
                            Console.WriteLine("введите имя автора");
                            string inputAuthorName = Console.ReadLine();
                            foreach (var item in books)
                            {
                                if (item.AuthorName == inputAuthorName)
                                {
                                    Console.WriteLine($"{item.BookName}, {item.AuthorName}, {item.Date}, {item.PlacingInUrHome}");
                                }
                            }
                            Console.ReadKey();
                            break;

                        case "10":
                            Console.WriteLine($"сейчас хранится {books.Count} книг");
                            Console.ReadKey();
                            break;

                        case "11":
                            Console.WriteLine("введите расположение книг");
                            string location = Console.ReadLine();
                            foreach (var item in books)
                            {
                                if (item.PlacingInUrHome == location)
                                {
                                    Console.WriteLine($"{item.BookName}, {item.AuthorName}, {item.Date}, {item.PlacingInUrHome}");
                                }
                            }
                            Console.ReadKey();
                            break;

                        case "12":
                            Console.WriteLine("введите диапазон");
                            Console.Write("от ");
                            int underDate = Convert.ToInt32(Console.ReadLine());
                            Console.Write("до ");
                            int upperDate = Convert.ToInt32(Console.ReadLine());

                            foreach (var item in books)
                            {
                                if ((item.Date <= upperDate) && (item.Date >= underDate))
                                {
                                    Console.WriteLine($"{item.BookName}, {item.AuthorName}, {item.Date}, {item.PlacingInUrHome}");
                                }

                            }
                            Console.ReadKey();
                            break;

                        case "13":
                            goto skipToTheEnd;

                    }
                    

                }

                catch
                {
                    Console.WriteLine("Возникла неизвестная ошибка");
                }



            }

            skipToTheEnd:
            Console.WriteLine();

        }
           
            
    }







        
    

    public class Book
    {
        public string BookName;
        public string AuthorName;
        public int Date;
        public string PlacingInUrHome;

        public Book(string bookName, string authorName, int date, string placingInUrHome)
        {
            BookName = bookName;
            AuthorName = authorName;
            Date = date;
            PlacingInUrHome = placingInUrHome;
        }

        
        
    }
}
