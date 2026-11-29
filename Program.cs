using C__Basics_Session05;

namespace Basics_Session05;
   class program
   {
       static void Main(string[] args)
       {
        //#region part 1
        //Book book = new Book();
        //Console.WriteLine($"{book.password}");
        ////an error occurs, because password is private and canot be access outside it 's class
        //#endregion#region

        //#region part 2
        //Book book = new Book();
        //Console.WriteLine($"Number of copies of the book in the stock: {book.copiesInStock}");
        ////it works , because copiesInStock is accessable in the project that it 's class in
        //#endregion

        //#region part 3
        //Book book = new Book();
        //book.Title = "Clean Code";
        //Console.WriteLine($"Title: {book.Title}");
        //#endregion

        #region part 4
        Book book = new Book();
        bool Valid = Enum.TryParse<Genre>("Science", out Genre genere);
        book.Genere = Valid == true ? genere : Genre.Other;
        Console.WriteLine($"Genere: {book.Genere}");
        #endregion

        //#region part 5
        //Console.WriteLine($"Genre.Fiction: {(int)Genre.Fiction}");
        //Console.WriteLine($"Genre.NonFiction: {(int)Genre.NonFiction}");
        //Console.WriteLine($"Genre.Science: {(int)Genre.Science}");
        //#endregion

        //#region part 6
        //int genreNumber = 1;
        //bool Valid = Enum.TryParse<Genre>("Science", out Genre genere);
        //if(Valid) Console.WriteLine($"Genere: {genere}");
        //else Console.WriteLine("Invalid");
        //#endregion

        //#region part 7
        //Genre genre = Genre.Fiction;
        //string result = genre.ToString();
        //Console.WriteLine($"Resulr: {result}");
        //#endregion

        //#region part 8
        //string genreText = "Science";
        //Genre result = Enum.Parse<Genre>(genreText);
        //Console.WriteLine($"Result: {result}");
        //#endregion

        //#region part 9
        //string genreText = "Mystery";
        //bool valid = Enum.TryParse<Genre>(genreText, out Genre genere);
        //Genre result = valid == true ? genere : Genre.Other;
        //Console.WriteLine($"Result: {result}");
        //#endregion
    }
}