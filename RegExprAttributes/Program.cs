using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Reflection.Metadata;



namespace Prog
{
  
    public class Test
    {
        [Required]
        [RegularExpression(@"\d{3}$", ErrorMessage = "ErrorMessage: Name is not valid")]
        public string Name { get; set; }

        [Required]
        [StringLength(5), MinLength(3,ErrorMessage = "Any: MinLength 3 symb")]
        public string Any {  get; set; }

        [Range(1, 1225.5)]
        public double Sum { get; set; }


        [Required]
        public string Average { get; set; }

       
    }




    class Prog
    {
        public static bool IsValidName(Test obj)
        {
            ValidationContext context = new ValidationContext(obj);

          //  context.MemberName = nameof(obj.Name);

            context.MemberName = "Name";
            List<ValidationResult> res = new List<ValidationResult>();
            bool isval=Validator.TryValidateProperty(obj.Name, context, res);
            foreach (var r in res)
            {
                Console.WriteLine(r.ErrorMessage);
            }
            return isval;
        }

        public static bool IsValidClass(Test obj)
        {
            ValidationContext context = new ValidationContext(obj);

            
            List<ValidationResult> res = new List<ValidationResult>();
            bool isval = Validator.TryValidateObject(obj, context, res,true);
            foreach (var r in res)
            {
                Console.WriteLine(r.ErrorMessage);
            }
            return isval;

        }
        public static void Main(string[] args)
        {

            Test obj= new Test();
            obj.Name= "hjkhk";
           // obj.Any = "kl";
            Console.WriteLine(obj.Name);

           //Console.WriteLine("Validator.TryValidateProperty  Test.Name: ");
           //Console.WriteLine("Is valid: {0}",IsValidName(obj));
           // Console.WriteLine();



            Console.WriteLine("Validator.TryValidateObjec Test: ");
            Console.WriteLine("Is valid: {0}", IsValidClass(obj));
            Console.WriteLine();
        }
    }







}