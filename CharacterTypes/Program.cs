using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharacterTypes
{
    /*
     * Character types are used to print a single character.
     * char is the data type name.
     * It is represented in single quotes.
     * Type casting:
     *  Converting one type to another type is called as type casting.
     *  there are two types of type casting.
     *  1)Implicit type casting:
     *  means there is no need of programmer intervention so it automatically converts 
     *  from one type to another type.
     *  Converting from a smaller to a larger type here no data is lost.
     *  ex:int to float 
     *  
     *  2)Explicit type casting:
     *  when converting from larger to smaller type(ed double to int) we must
     *  cast manually. programmer should explicitly convert it.
     *  
     *  Convert class:
     *  Safer and more flexible than direct casting.
     *  
     *  Parse and try parse(for strings)
     *  Used to convert strings to numeric types.
     *  
     *  as Keyword(for reference types)
     *  Returns numm of cast fails.
     *  ex:
     *  object obj="Hello";
     *  string str=obj as string;
     *  //str="Hello"
     *  
     *  is keyword(type checking)
     *  checks if an object is of a specific type.
     *  
     *  if(obj is string)
     *  {
     *  Console.WriteLine("it is string");
     *  }
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            string s = "123";
            int num=Convert.ToInt32(s);
            int result;
            bool sucess=int.TryParse(s, out result);
          //  int a = 100;
          //  float f = a;
          //  Console.WriteLine("value after implicit converting {0}",f);
          //  Console.WriteLine("value of a is {0}",a);
          //  char s= 'A';
          //  int i = s;
           
          //Console.WriteLine("value of s is  {0}",s);
          //  Console.WriteLine("ASCII value of A is {0}", i);

            Console.WriteLine("Enter a number");
            int a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("value of a is {0}",a);

            double d = 9.78;
            int i=(int)d;
            Console.WriteLine("value of d is {0}",d);
            Console.WriteLine("value of i is {0}",i);
        }
    }
}
