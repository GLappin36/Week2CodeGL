// See https://aka.ms/new-console-template for more information
using System;

Console.WriteLine("Hello, World!");

Console.WriteLine("First Number");
int firstNumber = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Second Number");
int secondNumber = Convert.ToInt32(Console.ReadLine());
int result  =firstNumber + secondNumber;

Console.WriteLine("the addition of both is {0}", result);