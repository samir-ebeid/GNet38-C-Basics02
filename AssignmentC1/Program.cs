using System.Text;
#region Q1
//Q1 . Declare string title = "clean code";. Call title.ToUpper() and store it in a new variable upperTitle. Print both title and upperTitle to show that title did not change.
Console.WriteLine("====== Q1 ======");
string title = "clean code";
string upperTitle = title.ToUpper();
Console.WriteLine(title);
Console.WriteLine(upperTitle);
#endregion

#region Q2
//Q2 . Declare two separate string variables, both set to the literal "Clean Code". Use ReferenceEquals() to check if they point to the same object in memory.
Console.WriteLine("====== Q2 ======");
string book1= "Clean Code";
string book2= "Clean Code";
Console.WriteLine(object.ReferenceEquals(book1, book2));
#endregion

#region Q3
//Q3 . Create a StringBuilder, Append() the text "Book List", then Append() " - Updated" onto the same object.Print the final result.
Console.WriteLine("====== Q3 ======");
StringBuilder sb = new StringBuilder();
sb.Append("Book List");
sb.Append(" - Updated");
Console.WriteLine(sb.ToString());
#endregion

#region Q4
//Q4 . Using the StringBuilder from the question above, use Replace() to change "Book List" into "Library". Print the result.
Console.WriteLine("====== Q4 ======");
StringBuilder sb1 = new StringBuilder();
sb1.Append("Book List");
sb1.Append(" - Updated");
sb1.Replace("Book List", "Library");
Console.WriteLine(sb1.ToString());

#endregion

#region Q5
//Q5 . Given string title = "Clean Code"; and int pages = 464;, build the sentence "Book: Clean Code, Pages: 464" using the + operator.
Console.WriteLine("====== Q5 ======");
String title1 = "Clean Code";
int pages = 464;
string result = "Book: " + title1 + ", Pages: " + pages;
Console.WriteLine(result);
#endregion

#region Q6
//Q6 . Build the same sentence as above, but using string interpolation ($"...").
Console.WriteLine("====== Q6 ======");
string title2 = "Clean Code";
int pages2 = 464;
string result2 = $"Book: {title2}, Pages: {pages2}";
Console.WriteLine(result2);

#endregion

#region Q7
//Q7 . Build the same sentence again, but using string.Format().
Console.WriteLine("====== Q7 ======");
string title3 = "Clean Code";
int pages3 = 464;
string result3 = string.Format("Book: {0}, Pages: {1}", title3, pages3);
Console.WriteLine(result3);
#endregion

#region Q8
//Q8 . Given int pages = 464;, write an if / else statement that prints "Long Book" if pages is greater than 300, otherwise prints "Short Book".
Console.WriteLine("====== Q8 ======");
int pages4 = 464;
if (pages4 > 300)
{
    Console.WriteLine("Long Book");
}
else 
{
    Console.WriteLine("Short Book");
}
#endregion

#region Q9
//Q9 . Given int pages = 464; and bool isAvailable = true;, print "You can borrow this book" only if pages is greater than 300 and isAvailable is true. Use the && operator.
Console.WriteLine("====== Q9 ======");
int pages5 = 464;
bool isAvailable = true;
if (pages5 > 300 && isAvailable)
{
    Console.WriteLine("You can borrow this book.");
}
#endregion

#region Q10
//Q10 . Given string title = "Refactoring";, write a switch statement that prints "Great choice!" if the title is "Clean Code", "Nice pick!" if it's "Refactoring", and "Never heard of it" for anything else.
Console.WriteLine("====== Q10 ======");
string title4 = "Refactoring";
switch (title4)
{
    case "Clean Code":
        Console.WriteLine("Great choice!");
        break;
    case "Refactoring":
        Console.WriteLine("Nice pick!");
        break;
    default:
        Console.WriteLine("Never heard of it");
        break;
}
#endregion

#region Q11
//Q11 . Given int pages = 464;, use the ternary operator to store "Long Book" or "Short Book" into a variable sizeLabel(same rule as question 8: long if pages > 300).
Console.WriteLine("====== Q11 ======");
int pages6 = 464;
string sizeLabel = pages6 > 300 ? "Long Book" : "Short Book";
Console.WriteLine(sizeLabel);
#endregion

#region Q12
//Q12 . Given string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };, use a for loop to print each book with its position number, like 1.Clean Code.
Console.WriteLine("====== Q12 ======");
string[] books = {"Clean Code" , "The Pragmatic Programmer", "Refactoring"};
for (int i = 0; i < books.Length; i++)
{
    Console.WriteLine($"{i + 1}. {books[i]}");
}
#endregion

#region Q13
//Q13 . Using the same books array, use a while loop to print every book title.
Console.WriteLine("====== Q13 ======");

int i1 = 0;

while (i1 < books.Length)
{
    Console.WriteLine(books[i1]);
    i1++;
}

#endregion

#region Q14
//Q14 . Write a do-while loop that prints "Checking book..." exactly 3 times.
Console.WriteLine("====== Q14 ======");
int count = 0;
do
{
    Console.WriteLine("Checking book...");
    count++;
}
while (count < 3);
#endregion

#region Q15
//Q15 . Using the same books array, use a foreach loop to print every book title.
Console.WriteLine("====== Q15 ======");
foreach (string book in books)
{
    Console.WriteLine(book);
}
#endregion

#region Q16
//Q16 . Using the same books array, loop through it and print each title, but stop completely (break) once you reach "Refactoring".
Console.WriteLine("====== Q16 ======");
foreach (string book in books)
{
    if (book == "Refactoring")
    {
        break;
    }
    Console.WriteLine(book);
}
#endregion

#region Q17
//Q17 . Using the same books array, print every title except "The Pragmatic Programmer" (skip it with continue, don't stop the loop).
Console.WriteLine("====== Q17 ======");
for (int i = 0; i < books.Length; i++)
{
    if (books[i] == "The Pragmatic Programmer")
    {
        continue;
    }
    Console.WriteLine(books[i]);
}
#endregion

#region Q18
//Q18 . Write a method PrintFirstBook() that prints the first book in the books array. If the array is empty, use return to exit the method early instead of printing anything.
Console.WriteLine("====== Q18 ======");
static void PrintFirstBook(string[] books)
{
    if (books.Length == 0)
    {
        
        return;
    }
    else
    {
        Console.WriteLine(books[0]);
    }
}

PrintFirstBook(books);
#endregion
