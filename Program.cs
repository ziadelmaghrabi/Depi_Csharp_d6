using System;
using System.Data.SqlTypes;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

// public struct Point
//{
//    public int x;
//    public int y;


//    public Point(int X, int Y)
//    {
//        x = X;
//        y = Y;
//    }

//    public override string ToString()
//    {
//        return $"({x},{y})";

//    }
//}

public class TypeA
{
    private string F;
    internal string G;
    public string H;

    public TypeA(string g,string h,string f)
    {
        F =f  ;
        G =g ;
        H = h ;
    }

    public  void printF()

    {
        Console.Write($"{F}"); 
    }
} //2

public struct Employee
{
    private int EmpId;
    private string Name;
    private decimal Salary;
    public Employee(int id, string name, decimal salary)
    {
        EmpId = id;
        Name = name;
        Salary = salary;
    }

    public string showName()
    {
        return ($"{Name}");
    }
    public void setName(string newName)
    {
        if (!string.IsNullOrEmpty(newName))
            Name = newName;
        else
            Console.WriteLine("Name is not empty");
    }

    public decimal EmpSalary {


         get {return Salary; }
        set {
            if (value >= 0)
                Salary = value;
            else
                Console.WriteLine("error");
                     } 
   
    
    }

} //3


public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x)
    {
        X = x;
        Y = 0;
    }
    public Point(int x,int y)
    {
        X = x;
        Y=y;    
    }
    public override string ToString()
    {
        return ($"({X},{Y})");
    }

} //4


public struct Point3
{
    public int X{ get; set; }
    public int Y{ get; set; }

    public Point3(int x ,int y)
    {
        X=x; Y=y;   
    }

    public override string ToString()
    {
        return $"point= X= {X}, Y= {Y}";
    }
}


public class Emp
{
    public string   Name { get; set; }
    public decimal Salary { get; set; }

    public Emp(string name,decimal salary)
    {
        Name= name;
        Salary = salary;
    }

}


public struct Point0
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point0(int a,int z)
    {
        X = a;
        Y=z;
    }
}

 
namespace Csharp06
{
    internal class Program
    {
        //-------------------------------------------------------------------------
        //-------------------------------------------------------------------------
        //-------------------------------------------------------------------------
        static void changeemp(Emp e1)
        {
            e1.Name = "zeyad";
            e1.Salary = 20030;
                Console.WriteLine($"New name:{e1.Name},New salary={e1.Salary}"); ;
        }

        static void changePoint(Point0 P01)
        {
            P01.X = 50;
            P01.Y= 20;
            Console.WriteLine($"New pointX:{P01.X},New pointY={P01.Y = 20}"); ;
        }
        //-------------------------------------------------------------------------
        //-------------------------------------------------------------------------
        //-------------------------------------------------------------------------
        static void Main(string[] args)
        {

            //   Point p= new Point(4,9);
            //    Console.WriteLine(p.ToString()); //(4,9) 
            //----------------------------------------------------------------------
            //Question: Why can't a struct inherit from another struct or class in C#?

            //Structs are value types, not reference types (like classes).
            // Inheriting would make copying them complicated and memory layout messy.
            //Structs are designed to be lightweight and fast, so inheritance is disallowed.

            //--------2-----------------------------------------------------------------------

            //TypeA t = new TypeA("ze", "ya", "d");
            //Console.Write (t.G);
            //Console.Write(t.H);
            //t.printF();

            //-----------------------------------------------------------------------------------
            // Question: How do access modifiers impact the scope and visibility of a class member?

            //private  -> Accessible only within the same class (most restricted).
            // internal -> Accessible anywhere within the same assembly/project.
            // public   -> Accessible from anywhere, including other projects (least restricted)

            //------3------------------------------------------------------------------------------

            //Employee emp = new Employee(3,"zeyad",20000);

            //Console.WriteLine(emp.showName()); //zeyad
            // emp.setName("Ayman");
            //Console.WriteLine(emp.showName()); //ayman
            //Console.WriteLine(emp.EmpSalary); // 20000


            //emp.EmpSalary = 33000;
            //Console.WriteLine(emp.EmpSalary); //33000

            //-------------------------------------------------------------------------------------------
            //Question: Why is encapsulation critical in software design? 

            //Protects data from direct access or modification from outside the class.
            //Increases flexibility and reusability – hides complexity behind a simple interface.
            //Encapsulation = Data protection + controlled access + safer, maintainable code.

            //--------4---------------------------------------------------------------------------------
            //Point p=new Point(4);
            //Console.WriteLine(p); //(4,0)

            //Point p2 = new Point(5,9);
            //Console.WriteLine(p2); //(5,9)

            //---------------------------------------------------------------------------------------------
            //Question: what is constructors in structs?

            // Structs have a built -in default constructor.
            // Custom parameterless constructors are not allowed.
            // Parameterized constructors must initialize all fields.

            //---------------------------------------------------------------------------------------------

            //Point3 p1=new Point3(4,9);
            
            //Console.WriteLine(p1); // x=4,y=9

            //Point3 p2= new Point3(3,6);

            //Console.WriteLine(p2); //x=3,y=6

            //-------------------------------------------------------------------------------------------------
            //Question: How does overriding methods like ToString() improve code readability? 

            // Overriding methods like ToString() improves code readability
            // by providing meaningful output instead of the default class name.

            // It supports cleaner code by removing the need to manually format objects each time.
            //---------------------------------------------------------------------------------------------------

            Emp e1 = new Emp("ahmed", 98000);
            Console.WriteLine($" name is {e1.Name}  + salary= {e1.Salary}"); //ahmed 98000
            Console.WriteLine();
            changeemp(e1); //zeyad 20030
            Console.WriteLine();
            Console.WriteLine($" after change : name is {e1.Name}  + salary= {e1.Salary}"); //zeyad 20030

            Console.WriteLine();
            Console.WriteLine();

            Point0 p=new Point0(7,9);
            Console.WriteLine($"point x={p.X}+point y={p.Y}"); //7,9
            Console.WriteLine();
            changePoint(p); //50,20
            Console.WriteLine();
            Console.WriteLine($"New point x={p.X}+New point y={p.Y}"); //50,20

            //------------------------------------------------------------------------

            //How does memory allocation differ for structs and classes in C#?

            // Struct = value type (يتم نسخ البيانات عند التمرير، التخزين عادة على Stack)
            // Class = reference type (يتم تمرير المرجع للكائن، التخزين على Heap، التعديلات تؤثر على الكائن الأصلي)




            Console.ReadLine();
        }
    }
}
