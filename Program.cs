using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise;

class Program
{
    static void Main(string[] args)
    {
        ex01();
        ex02();
        ex03();
        ex04();
        ex05();
        ex06();
        ex07();
        ex08();
        ex09();
        ex10();

        

    }
    static void ex01()
    {
        double x, y;
        Console.WriteLine("NHAP GIA TRI CUA x");
        x = double.Parse(Console.ReadLine());
        Console.WriteLine("NHAP GIA TRI CUA y");
        y = double.Parse(Console.ReadLine());

        double z1 = x + y;
        Console.WriteLine("{0}+{1}={2}", x, y, z1);
        Console.ReadLine();



    }

    static void ex02()
    {
        double a;
        double b;
        Console.WriteLine("nhap vao gia tri cua a:");
        a = double.Parse(Console.ReadLine());
        Console.WriteLine("Nhap vao gia tri cua b:");
        b = double.Parse(Console.ReadLine());

        double tamThoi = a;
        a = b;
        b = tamThoi;

        Console.WriteLine("sau khi hoan doi thi a = {0} và b = {1}", a, b);
        Console.ReadLine();


    }

    static void ex03()
    {
        double x;
        double y;
        Console.WriteLine("Nhap so x");
        x = double.Parse(Console.ReadLine());
        Console.WriteLine("Nhap so y");
        y = double.Parse(Console.ReadLine());
        double z = x * y;

        Console.WriteLine("tich cua {0} và {1} là: {2}", x, y, z);
        Console.ReadLine();




    }
    static void ex04()
    {
        double feet;
        double meter;
        Console.WriteLine("Nhap chieu dai (feet):");
        feet = double.Parse(Console.ReadLine());
        meter = feet * 0.3048;
        Console.WriteLine("Vay doi sang meter la {0}*0,3048={1}", feet, meter);
        Console.ReadLine();



    }
    static void ex05()
    {
        Console.WriteLine("Lua chon cua ban");
        Console.WriteLine("1. do C -> do F");
        Console.WriteLine("2.do F -> do C");
        Console.Write("Nhap lua chon (1 hoac 2):");
        int luaChon = int.Parse(Console.ReadLine());
        double doC, doF;

        if (luaChon == 1)
        {
            Console.Write("Nhap nhiet do C: ");
            doC = double.Parse(Console.ReadLine());
            doF = (doC * 9 / 5) + 32;
            Console.WriteLine("Nhiet do F la: {0}", doF);

        }
        else if (luaChon == 2)
        {
            Console.Write("Nhap nhiet do F: ");
            doF = double.Parse(Console.ReadLine());
            doC = (doF - 32) * 5 / 9;
            Console.WriteLine("Nhiet do C la: {0}", doC);

        }
        else
        {
            Console.WriteLine("Lua chon cua ban khong hop le");
        }
        Console.ReadLine();


    }
    static void ex06()
    {
        Console.WriteLine("Kich thuoc cua cac du lieu trong C# (tinh bang byte):");
        Console.WriteLine($"byte    : {sizeof(byte)}");
        Console.WriteLine($"sbyte   : {sizeof(sbyte)}");
        Console.WriteLine($"short   : {sizeof(short)}");
        Console.WriteLine($"ushort  : {sizeof(ushort)}");
        Console.WriteLine($"int     : {sizeof(int)}");
        Console.WriteLine($"uint    : {sizeof(uint)}");
        Console.WriteLine($"long    : {sizeof(long)}");
        Console.WriteLine($"ulong   : {sizeof(ulong)}");
        Console.WriteLine($"float   : {sizeof(float)}");
        Console.WriteLine($"double  : {sizeof(double)}");
        Console.WriteLine($"decimal : {sizeof(decimal)}");
        Console.WriteLine($"char    : {sizeof(char)}");
        Console.WriteLine($"bool    : {sizeof(bool)}");

        Console.ReadLine();
    }

    static void ex07()
    {
        Console.Write("Nhap mot ky tu: ");
        char ch = Console.ReadLine()[0];

        int ascii = (int)ch;
        Console.WriteLine("Ký tự '{0}' có mã ASCII là: {1} ",ch, ascii);
        Console.ReadLine();

    }


    static void ex08()
    {
        double r;
        const double PI = 3.14;

        Console.WriteLine("MOI BAN NHAP BAN KINH r:");
        r = double.Parse(Console.ReadLine());
        Console.WriteLine("dien tich hinh tron la {0}", r * r * PI);
        Console.ReadLine();


    }

    static void ex09()
    {
        double a;
        Console.WriteLine("MOI BAN NHAP CANH HINH VUONG:");
        a = double.Parse(Console.ReadLine());


        Console.WriteLine("chu vi hinh vuong la {0}", a * 4);
        Console.ReadLine();

    }
    static void ex10()
    {
        Console.Write("Nhap tong so ngay: ");
        int soNgay = int.Parse(Console.ReadLine());

        int Nam = soNgay / 365;
        int Tuan = (soNgay % 365) / 7;
        int Ngay = (soNgay % 365)% 7;

        Console.WriteLine("Ket qua la: {0} Nam, {1} tuan, {2} ngay", Nam, Tuan, Ngay);
        Console.ReadLine();



    }




}

