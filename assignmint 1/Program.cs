Console.WriteLine("Please enter the price : ");

int price = Convert.ToInt32(Console.ReadLine());

if (price < 0)
{
    Console.WriteLine("Invalid price value ");
}
else if (price >= 500)
{
    Console.WriteLine("Congratulation you have 20% discount . your price : ");
    Console.WriteLine(price * 0.8);
}
else if (price <= 499 && price >= 300)
{
    Console.WriteLine("Congratulation you have 10% discount . your price : ");
    Console.WriteLine(price * 0.9);
}
else
{
    Console.WriteLine("Sorry you don't have any discount . your price ");
    Console.WriteLine(price);
}