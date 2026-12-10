namespace route_basic
{
    using System;

    class Program
    {
        static void Main()
        {
            #region Q1: One-Dimensional Array
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);                 
            #endregion

            #region Q2: Multidimensional Array
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);         
            #endregion

            #region Q3: PrintWelcomeMessage
            PrintWelcomeMessage();
            #endregion

            #region Q4: PrintBookTitle
            PrintBookTitle("Clean Code");
            #endregion

            #region Q5: Pass by Value (int)
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);                     
            #endregion

            #region Q6: Pass Array (Reference Type)
            double[] discountPrices = { 25.5, 40.0 };
            ApplyDiscount(discountPrices);
            Console.WriteLine(discountPrices[0]);         
            #endregion

            #region Q7: ref int
            int pages2 = 400;
            AddBonusPagesByRef(ref pages2);
            Console.WriteLine(pages2);                    
            #endregion

            #region Q8: ref Array
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);             
            #endregion

            #region Q9: out Parameter
            if (TryGetPrice("Clean Code", out double price))
            {
                Console.WriteLine(price);                 
            }
            #endregion

            #region Q10: Optional Parameter
            PrintBookInfo("Clean Code");
            PrintBookInfo("Clean Code", 464);
            #endregion

            #region Q11: Named Arguments
            PrintBookInfo(pages: 464, title: "Clean Code");
            #endregion

            #region Q12: params
            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
            #endregion
        }

        #region Methods

        #region Q3 Method
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        #endregion

        #region Q4 Method
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        #endregion

        #region Q5 Method
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }
        #endregion

        #region Q6 Method
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        #endregion

        #region Q7 Method
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }
        #endregion

        #region Q8 Method
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        #endregion

        #region Q9 Method
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            price = 0;
            return false;
        }
        #endregion

        #region Q10 & Q11 Method
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine(title + " - " + pages + " pages");
        }
        #endregion

        #region Q12 Method
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string t in titles)
            {
                Console.WriteLine(t);
            }
        }
        #endregion

        #endregion
    }
}
