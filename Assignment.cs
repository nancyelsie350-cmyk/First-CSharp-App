// Console.Write("Enter first number: ");
// double a = double.Parse(Console.ReadLine());
// Console.Write("Enter second number: ");
// double b = double.Parse(Console.ReadLine());

// Console.WriteLine($"Sum: {a + b}");
// Console.WriteLine($"Difference: {a - b}");
// Console.WriteLine($"Product: {a * b}");

// if (b == 0)
//     Console.WriteLine("Quotient: Cannot divide by zero");
// else
//     Console.WriteLine($"Quotient: {a / b}");



// Console.Write("Enter number: ");
// int n = Convert.ToInt32(Console.ReadLine());

// if (n % 2 == 0)
//     Console.WriteLine($"{n} is even");
// else
//     Console.WriteLine($"{n} is odd");



// Console.Write("Enter number: ");
// int n = Convert.ToInt32(Console.ReadLine());

// for (int i = 1; i <= 12; i++)
// {
//     Console.WriteLine($"{n} x {i} = {n * i}");
// }



// Console.Write("Enter the student's score: ");
// int score = Convert.ToInt32(Console.ReadLine());

// if (score >= 70 && score <= 100)
// {
//     Console.WriteLine("Grade: A");
// }
// else if (score >= 60)
// {
//     Console.WriteLine("Grade: B");
// }
// else if (score >= 50)
// {
//     Console.WriteLine("Grade: C");
// }
// else if (score >= 40)
// {
//     Console.WriteLine("Grade: D");
// }
// else if (score >= 0)
// {
//     Console.WriteLine("Grade: F");
// }
// else
// {
//     Console.WriteLine("Invalid score.");
// }



// int[] nums = new int[5];

// for (int i = 0; i < nums.Length; i++)
// {
//     Console.Write($"Enter number {i + 1}: ");
//     nums[i] = Convert.ToInt32(Console.ReadLine());
// }

// int largest = nums[1];
// int smallest = nums[0];

// foreach (int num in nums)
// {
//     if (num > largest) largest = num;
//     if (num < smallest) smallest = num;
// }

// Console.WriteLine($"Largest: {largest}");
// Console.WriteLine($"Smallest: {smallest}");




// Console.Write("Enter number: ");
// int n = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine($"{n}! = {Factorial(n)}");

// static long Factorial(int n)
// {
//     if (n <= 1) return 1;
//     return n * Factorial(n - 1);
// }



// Console.Write(" Enter your name: ");
// string name = Console.ReadLine() ?? "Guest";
// Console.Write("Enter your age: ");
// double age = Convert.ToDouble(Console.ReadLine());

// Console.WriteLine($"Hello {name}. You are the {age} years old.");