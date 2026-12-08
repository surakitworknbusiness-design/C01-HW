using CSharp01;

Services services = new Services();


//________________________________Q1______________________________________

void Q1()
{
    Console.Write($"Please Enter Your Grade: ");
    var input = Console.ReadLine();
    int? points = int.TryParse(input, out int result) ? result : points = null;
    var Grade = services.Q1CheckGradeByPoints(points);
    Console.WriteLine($"You'r Grade is {Grade}");
}

//________________________________Q2______________________________________

void Q2()
{
    Console.Write($"Please Enter Water Unit: ");
    int units = int.Parse(Console.ReadLine());
    var total = services.Q2WaterUnitCal(units);
    Console.WriteLine($"Water Unit: {units}\n Total: {total}");
}




//________________________________Q3______________________________________
void Q3()
{
    Console.Write($"Please Enter Year of Experience: ");
    int year = int.Parse(Console.ReadLine());
    var salary = services.Q3YearSalary(year);
    Console.WriteLine($"Year: {year}\nSalary: {salary}");
}



//________________________________Q4______________________________________

void Q4()
{
    Console.Write($"Please Enter Principal: ");
    double principal = double.Parse(Console.ReadLine());
    var (net,interest) = services.Q4YearlyInterest(principal);
    Console.WriteLine($"Principal: {principal}\nInterest: {interest}%\nNet: {net}");
}






//________________________________Q5______________________________________


void Q5()
{
    Console.Write($"1.\tADD\n2.\tSUBTRACT\n3.\tEXIT\nPlease Enter Commands: ");
    int commands = int.Parse(Console.ReadLine());
    var selection = services.Q5SwitchSelect(commands);
    Console.WriteLine($"You Have Select: {selection}");
}




//________________________________Q6______________________________________

void Q6()
{
    Console.Write($"Please Enter Number: ");
    int numbers = int.Parse(Console.ReadLine());
    var list = services.Q6ForWhileNumber(numbers);
    while (list.Count() != 0)
    {
        list.ForEach(number => { Console.Write($"{number}{(list.Last()== number ? "\n":"\t")}"); });
        list.Remove(list.First());
    }
    Console.Write($"Display Done!");
}


//________________________________Q7______________________________________
void Q7()
{
    Console.Write($"Enter Start Number: ");
    int start = int.Parse(Console.ReadLine());
    Console.Write($"Enter Start End: ");
    int end = int.Parse(Console.ReadLine());
    Console.Write($"Enter Start AddBy: ");
    int add = int.Parse(Console.ReadLine());
    var loop = services.Q73AddBy2To12OrMore(start,add,end);
    Console.WriteLine($"Start: {start}\tEnd: {end}\tAddBy: {add}\n{loop} " +
        $"Loop until equal or more then {end}");
}

//________________________________Q8______________________________________
void Q8()
{
    Console.Write($"Enter Start Number: ");
    int start = int.Parse(Console.ReadLine());
    Console.Write($"Enter Start End: ");
    int end = int.Parse(Console.ReadLine());
    Console.Write($"Enter Start Divide By: ");
    int divide = int.Parse(Console.ReadLine());
    var loop = services.Q8DivideBy4To3(start, divide, end);
    Console.WriteLine($"Start: {start}\tEnd: {end}\tDivide By: {divide}\n" +
        $"{loop} Loop until equal or less then {end}");
}

//________________________________Q9______________________________________
void Q9()
{
    Console.Write($"Enter Start Fan Number: ");
    int start = int.Parse(Console.ReadLine());
    Console.Write($"Enter End Fan Number: ");
    int end = int.Parse(Console.ReadLine());
    Console.Write($"Enter Start Increate %: ");
    int percect = int.Parse(Console.ReadLine());
    var (endFan,year) = services.Q9ModFanClub(start, percect, end);
    Console.WriteLine($"Start: {start} Fan\tEnd: More then {end}\tIncreate By: {percect}% each year\n" +
        $"{year} years for Mod To have more then {end} with a total of {endFan} Fan");
}

//________________________________Q10______________________________________

void Q10()
{
    Console.Write($"Enter Mutiple Number: ");
    int muti = int.Parse(Console.ReadLine());
    var mutiList = services.Q10MutipleByInput(muti);
    mutiList.ForEach(x => Console.WriteLine(x));
}
//________________________________________________________________________


//___________ use project Q1 - Q10 _______
Q10();

