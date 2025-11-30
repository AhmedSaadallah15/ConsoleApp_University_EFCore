using ConsoleApp_University_EFCore.Models;

namespace ConsoleApp_University_EFCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (UniversityDbContext CompanyDbContext = new UniversityDbContext())
            {

                //context.Database.Migrate();



                var s1 = new Student
                {
                    FirstName = "Ahmed",
                    LastName = "Mohamed",
                    Age = 30,
                    Address = "Alex",

                };

                var s2 = new Student
                {
                    FirstName = "Sarah",
                    LastName = "Ali",
                    Age = 30,
                    Address = "Cairo",

                };

                //update 
                s1.City = "NY";
                s2.City = "Chi";

                CompanyDbContext.SaveChanges();

                CompanyDbContext.Student.AddRange(s1, s2);

                CompanyDbContext.SaveChanges();

                //all student 
                var allStudent = CompanyDbContext.Student.ToList();

                foreach (var student in allStudent)
                {
                    Console.WriteLine(student.FirstName);
                }


                // by id 

                var findById = CompanyDbContext.Student.Find(s1.Id);
                Console.WriteLine(findById);



                // delete 

                CompanyDbContext.Student.Remove(s2);

                CompanyDbContext.SaveChanges();


            }


            #region Explain 

            /*
               •	Students must explain what each generated migration file 

              up method and down method 
              up => create the tables  with update database command 
              down => remove migtation drop tables 

           */


            /* 
              we add a coulmn in student => city in a migtaion 
              has add coulmn up method and drop column in down method 
             so we can go back to the previous migartion if we dont need this coulmn 

             */
            #endregion


            #region Dapper (Database-First) vs EF Core (Code-First) 
            /*
           
            dapper =>  depend on database first - no tracking - write sql query 
            EFCore => create database with migrations - tracking and state (added- deleted - modifiyed)
            use linq 



            */
            #endregion




        }
    }
}
