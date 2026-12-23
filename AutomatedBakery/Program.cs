using BakeryAutomation;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Bakery bakery = new Bakery();
bakery.Start();

for (int step = 1; step <= 40; step++)
{
    if (step == 25) bakery.Oven.Door.Update(true);   
    if (step == 30) bakery.Oven.Door.Update(false);  
    if (step == 36) bakery.Stop();                    

    bakery.Update();

    if (step % 5 == 0)
    {
        Console.WriteLine($"--- Крок {step} ---");
        bakery.PrintStatus();
        Console.WriteLine();
    }
}

Console.WriteLine();
Console.WriteLine($"Сформовано виробів: {bakery.Former.FormedCount}, запаковано: {bakery.Packer.PackedCount}");
