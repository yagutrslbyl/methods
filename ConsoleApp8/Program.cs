//verilen ededin cut olub olmadigini yoxlayan pr
//birinci variant

//class program
//{
//    static void Main()
//    {
//        Console.WriteLine("eded daxil edin");
//        int eded = Convert.ToInt32(Console.ReadLine());
//        bool netice = iseven(eded);
//        Console.WriteLine(netice);
//    }

//    static bool iseven(int eded)
//    {
//        if (eded % 2 == 0)
//            return true;
//        else
//            return false;
//    }

//}
//ikinci variant (ededin cut olub olmamasi)
//class program {
//static void Main()
//    {
//        Console.WriteLine("eded daxil et");
//        int eded = Convert.ToInt32(Console.ReadLine());
//        bool netice = IsEven(eded);
//        Console.WriteLine(netice);
//    }
//    static bool IsEven(int eded)
//    {
//        return eded % 2 == 0;
//    }


//}
//task 2
//Fahrenheit ilə verilmiş dəyəri Celsius-a çevirən method yazın. Kəsr ədəd daxil etmək olsun.
//class Program {
//static void Main()
//    {
//        Console.WriteLine("Fahrenheit daxil edin");
//        float fahr = Convert.ToSingle(Console.ReadLine());
//        float result= Converting(fahr);
//        Console.WriteLine(result);
//    }
//    static float Converting(float fahr)
//    {
//        float celcius = (5f / 9f)*(fahr-32);
//        return celcius;
//    }


//}

//Task3
//Verilmiş ədədin bütün bölənlərini array-a yığıb return edən method yazın.
// variant 1

//class Program
//{

//    static void Main()
//    {
//        Console.WriteLine("eded daxil et");
//        int eded = Convert.ToInt32(Console.ReadLine());
//        int[] netice = NumOfDiv(eded);
//        foreach(var item in netice)
//        {
//            Console.WriteLine(item);
//        }


//    }
//    static int[] NumOfDiv(int eded)
//    {
//        int[] numofdiv = new int[0];
//        for(int i = 1; i <= eded; i++)
//        {
//            if (eded % i == 0)
//            {   
//                Array.Resize(ref numofdiv, numofdiv.Length+1);
//                    numofdiv[numofdiv.Length - 1] = i;

//            }
//        }
//        return (numofdiv);
//    }
//}

//variant 2
//class Program
//{

//    static void Main()
//    {
//        Console.WriteLine("eded daxil et");
//        int eded = Convert.ToInt32(Console.ReadLine());
//        int[] netice = NumOfDiv(eded);
//        foreach (var item in netice)
//        {
//            Console.WriteLine(item);
//        }


//    }
//    static int[] NumOfDiv(int eded)
//    {
//        int count = 0;
//        for (int i = 1; i <= eded; i++)
//        {
//            if (eded % i == 0)
//            {
//                count++; ;
//            }
//        }
//        int[] numofdiv = new int[count];
//        int index = 0;
//        for(int i = 1; i <= eded; i++)
//        {
//            if (eded % i == 0)
//            {
//                numofdiv[index] = i;
//                index++;

//            }
//        }
//        return (numofdiv);
//    }
//}




//task4
// verilmis ededin faktorialini hesabla
//class Program {
//static void Main()
//    {
//        Console.WriteLine("eded daxil et");
//        int eded = Convert.ToInt32(Console.ReadLine());
//        int netice = factorial(eded);
//        Console.WriteLine(netice);
//    }
//    static int factorial(int eded)
//    {
//        int fact = 1;
//        for(int i=1; i <= eded; i++)
//        {
//            fact = fact * i;
//        }
//        return (fact);

//    }

//}

//Task5
//Verilmiş ədədin sadə ədəd olub olmadığını yoxlayan method yazın. Return type: bool.
//class Program { 
//static void Main()
//    {
//        Console.WriteLine("eded daxil et");
//        int eded = Convert.ToInt32(Console.ReadLine());
//        bool netice = IsPrime(eded);
//        Console.WriteLine(netice);

//    }
//    static bool IsPrime(int eded)
//    {
//        if (eded <= 1)
//            return false;
//        int count = 0;
//        for(int i = 1; i <= eded; i++)
//        {
//            if (eded % i == 0)
//            {
//                count++;
//            }
//        }
//        if (count == 2)
//        {
//            return true;
//        }
//        else
//            return false;
//    }
//}

//task6
//Verilmiş massivdəki ədədlərin ədədi ortasını ekrana çap edən method yazın.
//class Program
//{
//    static void Main()
//    {
//        int[] array = { 1, 2, 3, 5 };
//        float netice = average(array);
//        Console.WriteLine(netice);
//    }
//    static float average(int [] array)
//    {
//        int sum = 0;
//        for(int i = 0; i < array.Length; i++)
//        {
//            sum = sum + array[i];
//        }
//        float netice = (float) sum / array.Length;
//        return (netice);
//    }

//}
//Task7
//Verilmiş massivdəki sadə ədədləri ekrana çap edən method yazın.
//class Program {
//    static void Main()
//    {
//        int[] array = { 12, 23, 43, 53, 43, 22 };
//        primenum(array);

//    }
//    static void primenum(int[] array)
//    {
//        for(int i = 0; i < array.Length; i++)
//        {
//            int count = 0;
//            for (int j = 1; j <= array[i]; j++)
//            {
//                if (array[i] % j == 0)
//                    count++;
//            }
//            if (count == 2 && array[i]>=1)
//            {
//                Console.WriteLine(array[i]);
//            }

//        }   
//    }

//}

//task8
//Calculator methodu yaradın, 3 parametr qəbul edir: number1,
//number2, operator (+, -, *, /). Operatora uyğun nəticəni qaytarsın.
//using System.ComponentModel.Design;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("birinci ededi daxil et");
//        int a = Convert.ToInt32(Console.ReadLine());
//        Console.WriteLine("ikinci ededi daxil et");
//        int b = Convert.ToInt32(Console.ReadLine());
//        Console.WriteLine("operator daxil et");
//        char op = Convert.ToChar(Console.ReadLine());
//        int netice = calculater(a, b, op);
//        Console.WriteLine(netice);

//    }
//    static int calculater(int a, int b, char op)
//    {
//        if (op == '+')
//        {
//            return (a + b);
//        }
//        else if (op == '-')
//        {
//            return (a - b);
//        }
//        else if (op == '*')
//        {
//            return (a * b);
//        }
//        else if (op == '/')
//        {
//            return (a / b);
//        }
//        else
//        {
//            Console.WriteLine("Wrong operator!");
//            return 0;
//        }
//    }
//}







