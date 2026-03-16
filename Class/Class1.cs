using System;

class SmartPhone
{
    public string Brand;
    public string Model;
    public int BatteryLevel;
    public int StorageCapacity;
    public int UsedStorage;
    public bool IsLocked;

    public SmartPhone(string brand, string model, int storageCapacity)
    {
        this.Brand = brand;
        this.Model = model;
        this.StorageCapacity = storageCapacity;
        this.BatteryLevel = 100;
        this.UsedStorage = 0;
        this.IsLocked = true;
    }

    public void UnlockPhone()
    {
        if (IsLocked)
        {
            IsLocked = false;
            Console.WriteLine("Telefon kiliddən çıxarıldı.");
        }
        else
        {
            Console.WriteLine("Telefon onsuz da açıqdır.");
        }
    }

    public void InstallApp(int size)
    {
        if (UsedStorage + size <= StorageCapacity)
        {
            UsedStorage += size;
            Console.WriteLine($"Tətbiq quraşdırıldı. İstifadə olunan yaddaş: {UsedStorage}GB");
        }
        else
        {
            Console.WriteLine("Xəta: Yaddaşda yer yoxdur!");
        }
    }

    public void ChargeBattery(int amount)
    {
        if (BatteryLevel + amount > 100)
        {
            BatteryLevel = 100;
        }
        else
        {
            BatteryLevel += amount;
        }
        Console.WriteLine($"Şarj edildi. Cari batareya: {BatteryLevel}%");
    }

    public void PhoneInfo()
    {
        string lockedStatus = IsLocked ? "Yes" : "No";
        Console.WriteLine($"Brand: {Brand}\nModel: {Model}\nBattery: {BatteryLevel}%\nStorage: {StorageCapacity}GB (Used: {UsedStorage}GB)\nLocked: {lockedStatus}");
    }
}