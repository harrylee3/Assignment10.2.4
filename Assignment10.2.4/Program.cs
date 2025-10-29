// Write a program in C# Sharp to create a list
// of numbers and display numbers greater than 80

List <int> numbers = new List <int> { 55, 200, 740, 76, 230, 482, 95 };

var numberResults = from number in numbers
                    where number > 80
                    select number;

Console.WriteLine($"The numbers greater than 80 are:");
foreach (var number in numberResults)
{
    Console.WriteLine(number);
}