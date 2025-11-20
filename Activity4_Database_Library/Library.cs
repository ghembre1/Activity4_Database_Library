using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity4_Database_Library
{
    public class Book
    {
        private string author;
        private string name;
        private string genre;
        private int pages;
        private int number;
        private bool ischeckedOut;

        public Book()
        {
            author = "unknown";
            name = "unknown";
            genre = "unknown";
            pages = 0;
            number = 0;
        }
        public Book(string author, string name, string genre, int pages, int number)
        {
            this.author = author;
            this.name = name;
            this.genre = genre;
            this.pages = pages;
            this.number = number;
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Genre
        {
            get { return genre; }
            set { genre = value; }
        }
        public int Pages
        {
            get { return pages; }
            set { pages = value; }
        }
        public int Number
        {
            get { return number; }
            set { number = value; }
        }

        public void checkout()
        {
            if (!ischeckedOut)
            {
                ischeckedOut = true;
                Console.WriteLine("Book 'name' has been checked out");
            }
            else
            {
                Console.WriteLine("Book 'name' is already checked out");
            }
        }

        public void returnbook()
        {
            if (!ischeckedOut)
            {
                ischeckedOut = false;
                Console.WriteLine("Book 'name' has been returned");
            }
            else
            {
                Console.WriteLine("Book 'name' has not been returned");
            }
        }

        public void displaybook()
        {
            Console.WriteLine("Book Information");
            Console.WriteLine(Author);
            Console.WriteLine(Name);
            Console.WriteLine(Genre);
            Console.WriteLine(Pages);
            Console.WriteLine(Number);
        }
    }

    public class restrictedBook : Book
    {
        private bool restricted;
        public restrictedBook(string author, string name, string genre, int pages, int number, bool restricted) : base(author, name, genre, pages, number)
        {
            this.restricted = restricted;
        }

        public void checkRestricted()
        {
            if (restricted)
            {
                Console.WriteLine("This book is restricted and can not be checkedout");
            }
            else
            {
                checkout();
            }
        }
    }

    public class multiAuthorBook : Book
    {
        private string author2;

        public multiAuthorBook(string author, string author2, string name, string genre, int pages, int number) : base(author, name, genre, pages, number)
        {
            this.author2 = author2;
        }

        public void showAuthors()
        {
            Console.WriteLine("1st Author: " + Author);
            Console.WriteLine("2nd Author: " + author2);
        }
    }

    public class materialType : Book
    {
        private string type;

        public materialType(string author, string name, string genre, int pages, int number, string type) : base(author, name, genre, pages, number)
        {
            this.type = type;
        }

        public void showType()
        {
            Console.WriteLine("The material type is: " + type);
        }
    }
}
