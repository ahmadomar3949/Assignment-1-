Console.WriteLine("Enter your full name");
var Name = Console.ReadLine();
Console.WriteLine("Enter your Age");
int Age= Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter your Month salry");
int MonthSalry = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter your Daily working hours");
double DailyWorkingHours = Convert.ToDouble(Console.ReadLine());
double salryOfYear = MonthSalry * 12;
double MounthlyWorkingHours = DailyWorkingHours * 26;
double YearlyWorkingHours = MounthlyWorkingHours*12;
double AvgDailySalary = MonthSalry / 26;
Console.WriteLine("How many years would add to your age ");
int AddAeg = Convert.ToInt32(Console.ReadLine());
int AegInFuture = Age + AddAeg;
Console.WriteLine($"Full name:{Name}");
Console.WriteLine($"Age:{Age}");
Console.WriteLine($"Month salry:{MonthSalry}");
Console.WriteLine($"Daily working hours:{DailyWorkingHours}");
Console.WriteLine($"salry Of Year:{salryOfYear}");
Console.WriteLine($"Mounthly Working Hours:{MounthlyWorkingHours}");
Console.WriteLine($"Yearly Working Hours:{YearlyWorkingHours}");
Console.WriteLine($"Avg Daily Salary:{AvgDailySalary}");
Console.WriteLine($"Aeg In Future:{AegInFuture}");







