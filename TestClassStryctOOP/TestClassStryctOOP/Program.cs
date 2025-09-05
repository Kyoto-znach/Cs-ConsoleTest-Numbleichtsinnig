
using System.Security.Cryptography.X509Certificates;

namespace MyConsoleApp
{
    public class Numb
    {
        public int nmin;
        public int nmax;
        public int lnum;

        public Numb(int min, int max, int len)
        {
            nmin = min;
            nmax = max;
            lnum = len;
        }
    }

    class AppFx
    {
        static Random rnd = new Random(); // создаём один генератор на весь класс

        static public int Grnr(int min, int max)
        {
            return rnd.Next(min, max + 1);
            // rnd.Next(min, max) возвращает число в диапазоне [min, max), 
            // поэтому ставим max+1
        }
    }
    class AppBase
    {

        static Numb N = new Numb(1, 10, 100);
        public static void GetStatistic(int[] mas)
        {
            for (int i = 0; i < N.nmax; i++)
            {
                int cout = 0;

                for (int j = 0; mas.Length > j; j++)
                {
                    if (i == mas[j])
                    {
                        cout += 1;
                    }
                    
                }
                Console.WriteLine($"Число {i} повторяется {cout} раз");
            }
        }
        public static void GetMed(int[] arr)
        {
            int sum = 0;
            int ssum = 0;

            Console.WriteLine("Элементы массива:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }

            Console.WriteLine();

            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            ssum = sum / arr.Length ;
            Console.WriteLine($"Сумма: {sum}");
            Console.WriteLine($"Среднее: {ssum}");

        }

        public static int Main()
        {
            // Numb N = new Numb(мин, макс, ширина массива);
            ;

            int[] nums = new int[N.lnum];
            Console.WriteLine("Hello World");
            
            for (int i = 0; i < nums.Length ; i++)
            {
                nums[i] = AppFx.Grnr(N.nmin, N.nmax);
                Console.WriteLine("Все числа: " + nums[i]);
            }

            GetMed(nums);
            GetStatistic(nums);

            return 0;
        }

 
    }
}