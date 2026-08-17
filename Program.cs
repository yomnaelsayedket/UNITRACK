using System;
class Students{
        public int id{get;set;}
        public int Pass{get;set;}
         public string name {get;set;}="";
        public double GPA{get;set;}
        public int Semester{get;set;}
        public string credit_hours{get;set;}="";
        public string COURSES{get;set;}="";
}

class Program {
    static void Main(){
        //This is a list that you can store inside it the info of the students inside the <>we write the name of the class 
        List<Students>x= new List<Students>();
        x.Add(new Students{
            id=241007930,
            Semester=5,
            Pass=1234,
            name="yomna",
            GPA=3.1,
            credit_hours="37h",
            COURSES="oop,data structure ,discrete ,digital system"
        });
        x.Add(new Students
        {
            id=2007,
            Semester=5,
            Pass=12345,
            name="mohamed",
            GPA=3.5,
             credit_hours="18h",
             COURSES="math,physics,chemistry",
        });
        x.Add(new Students
        {
            id=2009,
            Semester=3,
            Pass=123,
            name="youssef",
            GPA=3.2,
             credit_hours="32h",
             COURSES="calculus,circuits,c++,vectors",
        });x.Add(new Students
        {
            id=2005,
            Semester=6,
            Pass=123456,
            name="noor",
            GPA=3.8,
             credit_hours="48h",
             COURSES="english,arabic,c++,science",
        });
        Console.WriteLine("WELCOME TO UITRACK");
        bool loggedin=false;
        while(loggedin==false)
        {
            
        Console.WriteLine("Enter your ID");
         int currentid=Convert.ToInt32 (Console.ReadLine());
        Console.WriteLine("Enter your password");
        int currentpass =Convert.ToInt32 (Console.ReadLine());
        
    for(int i = 0; i < x.Count; i++)
        {
            if (x[i].id == currentid 
            
            && x[i].Pass==currentpass){
            loggedin=true;
            Console.WriteLine("WELCOME"+x[i].name);
                Console.WriteLine(" 1.VIEW MY info");
                Console.WriteLine(" 2.VIEW MY COURSES");
            
                Console.WriteLine("0.EXIT");
               
               
        Console.WriteLine("Enter your choice");
               int choice=Convert.ToInt32(Console.ReadLine());
        if (choice == 1)
                {
                    Console.WriteLine("your name is "+ x[i].name);
                    Console.WriteLine("your gpa"  +   x[i].GPA);
                    Console.WriteLine("Semester="+ x[i].Semester);
                    Console.WriteLine("credit hours of the student="+ x[i].credit_hours);}
                else if (choice == 2)
                    {
                        Console.WriteLine("cources are="+x[i].COURSES);
                    }
            else{
                    Console.WriteLine("exit");
                    }
            
            break;
                }
        }
        
                
                if (loggedin == false)
            {Console.WriteLine("wrong pass or id please try again");}
            
            
              
                    
                
    }}}