

using System;




// This is the public class job which is responsible for holding the individual's information like start date, job title, and the company. 
// The behavior is to display the information in a specific format
public class Job
{
    public string _company; 
    public string _jobTitle;

    public int _startYear;
    public int _endYear;

    public void Display()
    {
  Console.WriteLine($"{_jobTitle} ({_company}) {_startYear}-{_endYear}");
    }

    

}