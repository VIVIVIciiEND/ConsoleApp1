// See https://aka.ms/new-console-template for more information
//int[] numbers;
//int[] nums = new int[4];
//int[] nums2 = new int[4] {1,2,3,5};
//int[] nums3 = new int[] {1,2,3,5};
//int[] nums4 = new[] {1,2,3,5};
//int[] nums5 = {1,2,3,5};
//int[] nums6 = [1,2,3,5];
//int[] numbers = [1,2,3,5];
//Console.WriteLine(numbers[3]);
//var n = numbers[1];
//Console.WriteLine(n);
//numbers[1] = 505;
//Console.WriteLine(numbers[1]);
//Console.WriteLine(numbers.Length);
//Console.WriteLine(numbers[numbers.Length - 1]);
//Console.WriteLine(numbers[numbers.Length - 2]);
//Console.WriteLine(numbers[numbers.Length - 3]);
//Console.WriteLine(numbers[^1]);
//Console.WriteLine(numbers[^2]);
//Console.WriteLine(numbers[^3]);
//foreach (int i in numbers)
//{
//    Console.WriteLine(i);
//}
//for (int i = 0; i < numbers.Length; i++)
//{
//    Console.WriteLine(numbers[i]);
//}
//for (int i = 0; i < numbers.Length; i++)
//{
//    numbers[i]=numbers[i]*2;
//    Console.WriteLine(numbers[i]);
//}
//int i =0;
//while (i<numbers.Length)
//{
//   Console.WriteLine(numbers[i]);
//   i++;
//}
//int[] nums1 = [0, 1, 2, 3, 4, 5];
//int[,] nums2 = {{0,1,2},{3,4,5}};//двухмаерный массив
//object[] student = ["иван", "игорь", 4, 4.6, "c"];
//student[4] = 4;
//dynamic[] student2 = ["иван", "игорь", 4, 4.6, "c"];
//student2[4] = 4;
//Console.WriteLine(student[4].GetType());
//Console.WriteLine(student2[4].GetType());
//int[] numbers = [-1, -2, -3, 4,5 , -6 , 0 , 43 , 56, -34, 12, 45,-102,76,-45,96,-4,-3,5,76,-6,-8,2,0,5,-9];
//int result = 0;
//foreach (int number in numbers)
//{
//    if (number > 0)
//        result++;
//    Console.WriteLine($"Число элементов  больше нуля : {result}");
//}
//Console.WriteLine("--------------------------------");
//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] > 0)
//{
//        Console.WriteLine($"Число элементов  больше нуля : {numbers[i]}");
//    }
//}
//Console.WriteLine("--------------------------------");
//int n = 0;
//while (n < numbers.Length)
//{
//    if (numbers[n] > 0)
//    {
//        Console.WriteLine($"Число элементов больше нуля: {numbers[n]}");
//}
//    n++; 
//}
// int [] numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
// int n = numbers.Length;
// int k = n / 2;
// int temp;
// for (int i = 0; i < k; i++)
// {
//     temp = numbers[i];
//     numbers[i] = numbers[n-i-1];
//     numbers[n-i-1] = temp;
// }
//
// foreach (int i in numbers)
// {
//     Console.WriteLine($"{i}\t");
// }
// int[] nums = [45, 54, 2, 5, 6, 1, -3, 6];
// int temp;
// for (int i = 0; i < nums.Length; i++)
// {
//     for (int j = i + 1; j < nums.Length; j++)
//     {
//         if (nums[i] > nums[j])
//         {
//             temp = nums[i];
//             nums[i] = nums[j];
//             nums[j] = temp;
//         }
//     }
// }
//
// Console.WriteLine("вывод отсортированного массива");
// for (int i = 0; i < nums.Length; i++)
// {
//     Console.WriteLine(nums[i]);
// }
// List<string> people = new List<string>();
// List<string> people = [];
// List<string> student = new List<string>() { "Иван", "Игорь", "Александр" }; 
// List<string> student = ["Иван", "Игорь", "Александр"];
// var yourStudent = new List<string>(student);
// List<string> student = new List<string>(10);
// List<string> student = new(10);
// List<string> student = ["биллли", "игорь", "степан"];
// string firstStudent = student[0];
// Console.WriteLine(firstStudent);
// student[0] = "богдан";
// Console.WriteLine(student[0]);
// List<string> student = ["биллли", "игорь", "степан"];
// // Console.WriteLine(student.Count);
// foreach (var person in student)
// {
//     Console.WriteLine(person);
// }
// student.Add("van");
// student.AddRange(["АНТОН","ДЕН"]);
// student.Insert(1,"кирилл");
// student.InsertRange(1,["мики","катя"]);
// foreach (var person in student)
// {
//     Console.WriteLine(person);
// }
// var people = new List<string>() { "eue", "tom", "bob", "kate" };
// people.RemoveAt(1);
// people.Remove("tom");
// people.RemoveRange(1,2);
// people.Clear();