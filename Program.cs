Console.Write("PlZ Enter The Price Of Your Product : ");
double Price_Product =Convert.ToDouble(Console.ReadLine());
Console.Write("How Many Items You Bought : ");
int Items =Convert.ToInt32(Console.ReadLine());
Console.Write("The Customer type is : ");
string Cus_Type= Console.ReadLine();

if (Cus_Type=="VIP")
{
    double discount = Items * 0.20;
    Console.WriteLine($"VIP Congratulations You Have A {discount} Discount for Your Products");
}
else if(Cus_Type=="Regular" && Items > 5)
{
    double discount = Items * 0.10;
    Console.WriteLine($"Regular Congratulations You Have A {discount} Discount For Your Products ");
}

double TotalPrice = Price_Product * Items;
Console.WriteLine($"The Total Price is : {TotalPrice}");
