Console.Clear();
Console.WriteLine("month: ");
var month = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("day: ");
var day = Convert.ToInt32(Console.ReadLine());
var roz = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"day ={1}) and month = {1} == wednesday");
Console.WriteLine($"day={day} and month={month} == roz={roz}");
if (roz == 1)
    Console.WriteLine("saturday");
else if (roz == 2)
    Console.WriteLine("sunday");
else if (roz == 3)
    Console.WriteLine("monday");
else if (roz == 4)
    Console.WriteLine("tuesday");
else if (roz == 5)
    Console.WriteLine("wednesday");
else if (roz == 6)
    Console.WriteLine("thursday");
else if (roz == 7)
    Console.WriteLine("friday");
else
    Console.WriteLine("Error");
Console.WriteLine("number of days");
if (1 <= month && month >= 3)
    Console.Write(@"1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,
21,22,23,24,25,26,27,28,29,30,31");
else if (7 <= month && month <= 11)
    Console.Write(@"1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,
21,22,23,24,25,26,27,28,29,30");
else if (month == 12)
    Console.Write(@"1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,
21,22,23,24,25,26,27,28,29");
else
    Console.WriteLine("Error");
