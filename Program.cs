//string value1 = " a";
//string value2 = "A ";
//Console.WriteLine(value1.Trim().ToLower() == value2.Trim().ToLower());
/*
Console.WriteLine("a" != "a");
Console.WriteLine("a" != "A");
Console.WriteLine(1 != 2);

string myValue = "a";
Console.WriteLine(myValue != "a");
*/
/*
string pangram = "The quick brown fox jumps over the lazy dog.";
Console.WriteLine(pangram.Contains("fox"));
Console.WriteLine(pangram.Contains("cow"));
*/

/*
int saleAmount = 1001;
// int discount = saleAmount > 1000 ? 100 : 50;

Console.WriteLine($"Discount: {(saleAmount > 1000 ? 100 : 50)}");

*/


// The following code is going to be a heads or tails generator

Random flip = new Random ();
int coin = flip.Next (1, 3);
Console.WriteLine((coin == 1) ? "Heads" : "Tails");


string permission = "Admin|Manager";
int level = 55;

if (permission.Contains("Admin"))
{
    if (level > 55)
    {
    Console.WriteLine ("Welcome Super Admin.");
    }
    else
    {
        Console.WriteLine ("Welcome Admin user.");
    }
}
else if (permission.Contains("Manager"))
{
    if (level >= 20)
    {
        Console.WriteLine("Contact an Admin for Access.");
    }
    else
    {
        Console.WriteLine ("You don't have sufficient privileges");
    }
}
    else
    {
        Console.WriteLine ("Youd don't have sufficient privileges");
    }