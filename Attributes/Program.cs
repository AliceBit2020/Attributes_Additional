using System;
using System.Reflection;


namespace Prog
{



    [Obsolete("ThisClass is obsolete. Use ThisClass2 instead.")]
    [Serializable] 
    public class ThisClass
    {
        public string Name { get; set; }
        public ThisClass(string name) => Name = name;
    }


    public class ThisClass2
    {
        public string Name { get; init; } 
        public ThisClass2(string name) => Name = name;
    }


    class Prog
    {
        public static void Main(string[] args)
        {

            ThisClass obj = new ThisClass("kk");
            obj.Name = "test";
            Console.WriteLine(obj.Name);


            TypeInfo typeInfo = typeof(ThisClass).GetTypeInfo();
            Console.WriteLine(typeInfo.AssemblyQualifiedName);
            Console.WriteLine(typeInfo.Attributes);

            var attrs = typeInfo.GetCustomAttributes();
            foreach (var attr in attrs)
                Console.WriteLine("Attribute on MyClass: " + attr.GetType().Name);



        }
    }







}