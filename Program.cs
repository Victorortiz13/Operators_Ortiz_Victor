namespace Operators_Ortiz_Victor
{
    internal class Program
    {
        static void Main(string[] args) // side note: i hope it was okay to name the variables myself (i like calling them nums)
        {
            int num1 = 777;                                                 // Declares a numbe.
            int num2 = 4;                                                   // Declares a number
            int addNums = num1 + num2;                                      // Adds the variables num1 and num2
            int subNums = num1 - num2;                                      // Subtracts the variables num1 and num2
            int multiNums = num1 * num2;                                    // Multiply's the variables num1 and num 2
            int diviNums = num1 / num2;                                     // Divide's the variables num1 and num 2
            int remNums = num1 % num2;                                      // Shows the Remainder of num1 and num2 
            bool isNum1Greater = (num1 > num2);                             // Compares num1 and num2 and tells if num1 is greater or not

            Console.WriteLine("Number 1: " + num1);                         // Prints the variables and words to the assaignment
            Console.WriteLine("Number 2: " + num2);                         // Prints the variables and words to the assaignment
            Console.WriteLine("Addition: " + addNums);                      // Prints the variables and words to the assaignment
            Console.WriteLine("Subtraction: " + subNums);                   // Prints the variables and words to the assaignment
            Console.WriteLine("Division: " + diviNums);                     // Prints the variables and words to the assaignment
            Console.WriteLine("Remainder: " + remNums);                     // Prints the variables and words to the assaignment
            Console.WriteLine("Is 777 greater than 4? " + isNum1Greater);   // Prints the variables and words to the assaignment
        }
    }
}
