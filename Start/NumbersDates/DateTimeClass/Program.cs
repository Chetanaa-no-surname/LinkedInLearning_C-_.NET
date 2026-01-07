// LinkedIn Learning Course .NET Programming with C# by Joe Marini
// Example file for working with Dates and Times

// TODO: Use DateTime.Now property to get the current date and time
DateTime now = DateTime.Now;
Console.WriteLine($"Current date and time: {now}");


// TODO: DateTime.Today gets just the current date with time set to 12:00:00 AM
DateTime today = DateTime.Today;
Console.WriteLine($"Current date: {today}");


// TODO: DateOnly and TimeOnly represent just dates and times
DateOnly dt = DateOnly.FromDateTime(now);
TimeOnly tm = TimeOnly.FromDateTime(now);
Console.WriteLine($"Date only: {dt}");
Console.WriteLine($"Time only: {tm}");


// TODO: Dates have properties that can be inspected
Console.WriteLine(today.DayOfWeek);
Console.WriteLine(today.DayOfYear);


// TODO: Dates also have methods to change their values
now = now.AddMonths(1);
now = now.AddDays(3);
now = now.AddHours(12);
now = now.AddMinutes(10);
Console.WriteLine($"Date after 1 mth, 3 days, 12 hrs, 10 mins: {now}");




// TODO: The TimeSpan class represents a duration of time
DateTime AprilFools = new DateTime(now.Year, 4, 1);
DateTime NewYears = new DateTime(now.Year, 1, 1);
TimeSpan interval = AprilFools - NewYears;
Console.WriteLine($"{interval.TotalDays} days between New Years and April Fools");


// TODO: Dates can be compared using regular operators
Console.WriteLine($"Is April Fools after New Years? {AprilFools > NewYears}");
Console.WriteLine($"Is April Fools before New Years? {AprilFools < NewYears}");