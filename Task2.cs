using System;

class Task2Exercises
{
    static void Run()
    {
        #region Q1
        double d = 9.99;
        int x = (int)d;
        Console.WriteLine(x);
        #endregion

        #region Q2
        int n = 5;
        double d2 = n / 2.0;
        Console.WriteLine(d2);
        #endregion

        #region Q3
        string? input = Console.ReadLine();
        int age = int.TryParse(input, out int parsedAge) ? parsedAge : 0; // تجنب الخطأ عند null أو إدخال غير صالح
        #endregion

        #region Q4
        string s = "12a";
        _ = s; // للتوضيح فقط - int.Parse(s) سيرمي استثناء
        // int x2 = int.Parse(s);
        #endregion

        #region Q5
        string s2 = "12a";
        if (int.TryParse(s2, out int result))
            Console.WriteLine(result);
        else
            Console.WriteLine("Invalid");
        #endregion

        #region Q6
        object o1 = 10;
        int a = (int)o1;
        Console.WriteLine(a + 1);
        #endregion

        #region Q7
        object o2 = 10;
        long x2 = Convert.ToInt64(o2);
        Console.WriteLine(x2);
        #endregion

        #region Q8
        object o3 = 10;
        long x3 = o3 is int i ? i : -1;
        Console.WriteLine(x3);
        #endregion

        #region Q9
        string? name = null;
        Console.WriteLine(name?.Length);
        #endregion

        #region Q10
        string? name2 = null;
        int length = name2?.Length ?? 0;
        Console.WriteLine(length);
        #endregion

        #region Q11
        string? s3 = null;
        int.TryParse(s3, out int x4);
        Console.WriteLine(x4);
        #endregion

        #region Q12
        string? s4 = null;
        Console.WriteLine(s4?.Length ?? 0);
        #endregion

        #region Q13
        string? s5 = null;
        int x5 = Convert.ToInt32(s5);
        Console.WriteLine(x5);
        #endregion

        #region Q14
        string? s6 = null;
        int b6 = Convert.ToInt32(s6);
        Console.WriteLine(b6);
        #endregion

        #region Q15
        string? user = null;
        Console.WriteLine(user?.ToUpper() ?? "Guest");
        #endregion
    }
}
