using System;


class Program
{
    static void Main()
    {
        
        SmartPhone myPhone = new SmartPhone("Apple", "iPhone 14", 256);

        myPhone.PhoneInfo();

        Console.WriteLine("\n--- Əməliyyatlar ---");
        myPhone.UnlockPhone();
        myPhone.InstallApp(50);
        myPhone.ChargeBattery(20);

        Console.WriteLine("\n--- Son vəziyyət ---");
        myPhone.PhoneInfo();
    }
}