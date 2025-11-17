using System.Threading.Tasks;

namespace ClassTaskStringMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*//Task1
            string task1 = "Salam Remzi Muellim";
            int strLength = task1.Length;
            Console.WriteLine(strLength);*/

            /*//Task2
            string task2 = "Ay xanim yeri get";
            Console.WriteLine(task2.ToUpper());*/

            /*//Task3
            string task3 = "Ay xanim yeri get deyirem";
            Console.WriteLine(task3.ToLower());*/

            /*//Task4
            string task4 = "Bu qeder asandirmi cixib getmek?";
            string task4Word = "asan";
            bool task4Bool = task4.Contains(task4Word);
            Console.WriteLine(task4Bool);*/

            /*//Task5
            string task5 = "Bu qeder asandirmi cixib getmek?";
            string task5Word = "asan";

            if (task5.Contains(task5Word))
            {
                Console.WriteLine(task5.IndexOf(task5Word));
            }
            else { Console.WriteLine("-1");}*/

            /*//Task6
            string task6 = "        Diyarbekir yoluna        ";

            Console.WriteLine(task6.Trim());*/

            /*//Task7
            string task7 = "Diyarbekir yoluna";

            Console.WriteLine(task7.Substring(0, 10));*/

            /*//Task8
            string task8 = "El bilir ki sen menimsen";

            Console.WriteLine(task8.Replace(" ","-"));*/

            /*//Task9
            string task9 = "Salam,Dostum, Necesen?";
            string[] task9Words = task9.Split(",");
            
            foreach (string word in task9Words)
            {
                Console.WriteLine(word);

            }*/

            /*//Task10
            string task10 = "elektriklesdirilmislerdensinizmi?";
            string result = task10.Substring(0,1).ToUpper();
            string result2 = task10.Substring(1);
            Console.WriteLine(result + result2);*/
        }
    }
}
