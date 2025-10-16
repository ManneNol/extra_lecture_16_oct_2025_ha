namespace App;

class EnumExample
{
    static void Run()
    {
        Material material = Material.None;
        
        PrintMaterialName(material);
        
        material = Material.Stone;
        PrintMaterialName(material);
        
        material = Material.Iron;
        PrintMaterialName(material);
        
        material = Material.Wood;
        PrintMaterialName(material);

    }

    static void PrintMaterialName(Material material)
    {
        Console.Write("Material is ");
        switch(material)
        {
            case Material.Wood: Console.Write("Wood"); break;
            case Material.Stone: Console.Write("Stone"); break;
            case Material.Silver: Console.Write("Silver"); break;
            case Material.Iron: Console.Write("Iron"); break;
            case Material.Gold: Console.Write("Gold"); break;
        }
        Console.WriteLine();
    }
}
