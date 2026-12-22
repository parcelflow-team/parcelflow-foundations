using System.Collections.Generic;

List<string> names = ["ahmed", "noor", "hothifa"];
Console.WriteLine();
names.Add("Maria");
names.Add("Sara");
names.Add("Ali");
names.Insert(1, "salma");
names.Remove("ahmed");
Console.WriteLine(names.Count);
Console.WriteLine(names.IndexOf("noor"));
Console.WriteLine($"my name is {names[2]}");
Console.WriteLine($"ihave added names like {names[3]}, and {names[4]} !");

var index = names.IndexOf("salma");
if(index == 1)
{
    Console.WriteLine($"this name is not in the list, indexOf return {index}");
}
else
{
    Console.WriteLine($"his name {names[index]} is in the {index}");
}

index = names.IndexOf("not found");
if (index == -1)
{
    Console.WriteLine($"this name is not in the list , indexof return {index}");
}
else
{
    Console.WriteLine($"his name is {names[index]}, is in the index {index}");
}
names.Sort();
foreach (string name in names)
{
    Console.WriteLine($"Hello {name.ToUpper()}!");
}