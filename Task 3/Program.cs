double parcelWeight = double.Parse(Console.ReadLine());
string serviceType = Console.ReadLine();
double distanceInKm = double.Parse(Console.ReadLine());

double PriceperKm = 0;
double pricePerKg = 0;

if (parcelWeight < 1)
{
    PriceperKm = 0.03;
    if (serviceType == "express")
    {
        pricePerKg = 0.8 * PriceperKm * parcelWeight;
    }
}
else if (parcelWeight >= 1 && parcelWeight < 10)
{
    PriceperKm = 0.05;
    if (serviceType == "express")
    {
        pricePerKg = 0.4 * PriceperKm * parcelWeight;
    }
}
else if (parcelWeight >= 10 && parcelWeight < 40)
{
    PriceperKm = 0.10;
    if (serviceType == "express")
    {
        pricePerKg =0.05 * PriceperKm * parcelWeight;
    }
}
else if (parcelWeight >= 40 && parcelWeight < 90)
{
    PriceperKm = 0.15;
    if (serviceType == "express")
    {
        pricePerKg =0.02 * PriceperKm * parcelWeight;
    }
}
else if (parcelWeight >= 90 && parcelWeight < 150)
{
    PriceperKm = 0.20;
    if (serviceType == "express")
    {
        pricePerKg = PriceperKm * 0.01 * parcelWeight;
    }
}
double transportMoney = distanceInKm * (PriceperKm + pricePerKg);
if (serviceType == "standard")
    Console.WriteLine($"The delivery of your shipment with weight of {parcelWeight:f3} kg. would cost {transportMoney:f2} lv.");

else if (serviceType == "express")
{
    Console.WriteLine($"The delivery of your shipment with weight of {parcelWeight:f3} kg. would cost {transportMoney:f2} lv.");
}