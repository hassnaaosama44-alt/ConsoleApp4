//q1
double[] prices = { 25.5, 40.0, 33.75 };

Console.WriteLine(prices[1]);
//q2
int[,] shelfCopies =
{
    { 3, 5 },
    { 1, 4 }
};

Console.WriteLine(shelfCopies[1, 0]);
//q3
static void PrintWelcomeMessage()
{
    Console.WriteLine("Welcome to the Library!");
}
PrintWelcomeMessage();
//q4
static void PrintBookTitle(string title)
{
    Console.WriteLine("Book title: " + title);
}
PrintBookTitle("Clean Code");
//q5
static void AddBonusPages(int pages)
{
    pages = pages + 50;
}
int pages = 400;

AddBonusPages(pages);
Console.WriteLine(pages);
//q6
static void ApplyDiscount(double[] prices)
{
    prices[0] = prices[0] - 5;
}
double[] discountPrices = { 25.5, 40.0 };

ApplyDiscount(discountPrices);

Console.WriteLine(discountPrices[0]);
//q7
static void AddBonusPagesByRef(ref int pages)
{
    pages = pages + 50;
}
int refPages = 400;

AddBonusPagesByRef(ref refPages);

Console.WriteLine(refPages);
//q8
static void ReplaceArray(ref double[] prices)
{
    prices = new double[] { 10.0, 12.5, 15.0 };
}
ReplaceArray(ref discountPrices);

Console.WriteLine(discountPrices.Length);
//q9
static void PrintBookInfo(string title, int pages = 300)
{
    Console.WriteLine("Book title: " + title);
 
  //q10
    Console.WriteLine("Pages: " + pages);
}
PrintBookInfo("Clean Code");

PrintBookInfo("C# Basics", 250);

PrintBookInfo(pages: 200, title: "Programming");