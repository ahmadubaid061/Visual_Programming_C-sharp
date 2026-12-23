// Create a console program that uses: (a) an enum named ResultStatus with Pass and Fail; (b) an
// anonymous type to hold a student's name and marks; (c) a lambda expression that decides whether marks
// are at least 50; and (d) a delegate to reference and invoke that lambda. Display the student's details and
// result status

using System;
namespace StudentResultUsingDelegates
{
    enum ResultStatus
    {
        Pass,
        Fail
    }
    
    

     public delegate bool StudentResultDel(int val);
    class StudentResult
    {
        
         static void Main()
        {
            var student= new {Name= "Ubaid", marks=45};
            StudentResultDel result= (marks) => marks>=50;  // using lambda expression to check the marks
            ResultStatus status=(result?.Invoke(student.marks)??false)?ResultStatus.Pass:ResultStatus.Fail;
            Console.WriteLine(status);
            Console.WriteLine("Student Name: "+student.Name + " -  Marks: "+ student.marks + " -  Result Status: "+ status);    
        }
    }

   
   
}