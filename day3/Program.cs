
using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace day3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            //int n = 256;
            //byte b;

            //n = b;
            //b = n; byte is less in size than integer 

            //checked  //project properties
            //{

            //    b = (byte)n;//typecasting  overflow underflow cases 
            //    Console.WriteLine(b);

            //}
            //unchecked
            //{

            //    b = (byte)n;//typecasting  overflow underflow cases 
            //    Console.WriteLine(b);

            //}


            //Int32.TryParse(Value, out number){

            //}

            //int result;//even primitive types are used as oblecys 

            //structure and classes 
            //data   methods
            //value type when variable is declared (stack)
            //refernce type not when declared (heap)

            //C currency D decimal  E scientific   F fixed-point  G general  N number 

            //String.Format


            //int[] arr = new int[5] { 1, 2, 3, 4, 5 };
            //arr is refernce to integers stored in arr

            //mutidimensional rectangular(same no of columns in each row)     jagged (every row can have diff no of columns)
            //Sample[] s;
            //s=new Sample[5];

            //int[,] grid = new int[3, 4];

            //int[,] grid = {
            //    {1,2,3,4,5,6,7},
            //    {5,6,7,8,9,10,11},
            //    {7,8,9,10,12,13,14}
            //};

            //grid[0, 0] = 99;
            //int x = grid[2, 3];

            //int rows = grid.GetLength(0);
            //int cols = grid.GetLength(1);

            //for(int row = 0; row < rows; row++)
            //{
            //    for(int c = 0; c < cols; c++)
            //    {
            //        Console.WriteLine(grid[row, c]+" ");
            //    }
            //    Console.WriteLine();
            //}



            //int[,] a= new int[2,3];
            //for (int i = 0; i < a.GetLength(0); i++)
            //    for (int j = 0; j < a.GetLength(1); j++)
            //        a[i, j] = (i + 1) * 10 + (j + i);


            //int[][] jagged = new int[3][];

            //jagged[0] = new int[2];
            //jagged[1] = new int[4];
            //jagged[2] = new int[1];

            //int[][] jagged =
            //{
            //    new int[]{1,2},
            //    new int[]{3,4,5,6},
            //    new int[]{7}
            //};

            //int  val = jagged[1][2];
            //jagged[0][1] = 99;

            //for(int i=0;i<jagged.Length; i++)
            //{
            //    for(int j=0;j<jagged[i].Length; j++)
            //    {
            //        Console.Write(jagged[i][j] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //int n = 5;
            //int[][] tri= new int[n][];

            //for(int i = 0; i < n; i++)
            //{
            //    tri[i]=new int[i+1];    
            //    for(int j=0; j<=i;j++)
            //        tri[i][j] = j;  
            //}

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j <=i; j++)
            //    {
            //        Console.Write(tri[i][j] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //string s = string.Format("Hello {0}", "Nanda");

            //Console.WriteLine(s);


            //string s = string.Format("{0} scored {1} marks","Nanda",95);

            //Console.WriteLine(s);


            //string s = string.Format("{0} likes {0}'s progress","Nanda");

            //Console.WriteLine(s);


            //string s = string.Format("X={1}, Y={0}", 10, 20);
            //Console.WriteLine(s);


            //string s = string.Format("|{0,10}|{1,-10}|","Hi","Hello");

            //Console.WriteLine(s);

            //double pi = 3.14159;
            //string s = string.Format("Pi = {0:0.00}", pi);

            //double money = 1234567.891;
            //string s = string.Format("Amount: {0:N2}", money);
            //string s = string.Format("Amount: {0:F2}", money);
            //Console.WriteLine(s);

            //decimal price = 499.5m;
            //string s = string.Format("Price: {0:C}", price);

            double ratio = 0.873456;
            //string s = string.Format("Accuracy: {0:P2}", ratio);
            //Console.WriteLine(s);

            //string s = string.Format("Accuracy: {0:P}", ratio);
            //Console.WriteLine(s);

            //int id = 42;
            //string s = string.Format("ID: {0:D5}", id);
            //Console.WriteLine(s);

            //int n = 255;
            //string s1 = string.Format("Hex: {0:X}", n);   // FF
            //string s2 = string.Format("Hex: {0:x}", n);   // ff

            //Console.WriteLine(s1,s2);


            DateTime dt = new DateTime(2026, 2, 2, 14, 30, 0);

            string a = string.Format("Date: {0:dd-MM-yyyy}", dt); // 02-02-2026
            string b = string.Format("Time: {0:hh:mm tt}", dt);   // 02:30 PM
            string c = string.Format("Full: {0:dddd, MM dd}", dt); // Monday, Feb 02
















            //int[][] arr1 = new arr1;

            //int[] numbers= {1,2,3,4,5};
            ////numbers.Distinct


            //Array.Reverse(numbers);
            //foreach(var num in numbers)
            //{
            //    Console.Write(num+'\t');
            //}

            //Console.WriteLine();
            //Console.WriteLine("India");

            //Array is abstract class we cant create a instance

            //arr1.CopyTo(arr2,0)
            //Array.Copy(arr1, 2, arr2, 6, 2); it's a static method 
            //var x = "hello"; //type inference 
            ////var degrads code quality 

            //string s = "ram" + "kumar"; //degrading performance total 4 objects ... 2n objects
            //StringBuilder sd = new StringBuilder();
            //sd.Append("Hello world!");




            //TryToParse(null);
            //TryToParse("160519");

            //int r1 = sum(3, 5);

            //value
            //refernce
            //out 
            //params

            //int q=100, r;
            //Div(17, 6, out q, out r);
            //Console.WriteLine($"q={q},r={r}");

            //Console.WriteLine(Sum(1,2,3));
            //Console.WriteLine(Sum(1, 2));
            //Console.WriteLine(Sum());





        }

        public static int Add(int a, int b) {
            return a + b;
        }

        //public static int 



        //execute program with debugining
        //ctrl+f5 start without debugging

        //break points
        //tracing(step by step execution)
        //step in to step over 
        //step into  F11
        //step over  F10

        //shift+F5 stop debugging

        //watches


        //step out 


        static int Sum(params int[] numbers)
        {
            int s = 0;
            foreach (int n in numbers) s += n;
            return s;
        }
        static void Div(int a,int b,out int qu,out int re)
        {
//⚠️ But the method must assign it before returning.
            qu = a/b;
            re = a%b;
        }

        //public static  int sum(int a,int b)
        //{
        //    return a + b;
        //}



        private static void TryToParse(object value)
        {
            //throw new NotImplementedException();

        }
    }
}
