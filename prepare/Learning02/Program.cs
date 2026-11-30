using System;

class Program
{
    static void Main(string[] args)
    {
        Job job1 = new Job();
        job1._jobTitle = "Software Engineer";
        job1._company = "Pinterest";
        job1._startYear = 2019;
        job1._endYear = 2023;

        Job job2 = new Job();
        job2._jobTitle = "Manager";
        job2._company = "Vogue";
        job2._startYear = 2023;
        job2._endYear = 2026;
    

    job1.Display();
    job2.Display();

    Resume resume1 = new Resume();
    resume1._name = "Jane";
    resume1._jobs.Add(job1);
    resume1._jobs.Add(job2); 
    
    resume1.Display();
    }
}