using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp01
{
    public interface InterfaceServices
    {
        public string Q1CheckGradeByPoints(int? points); //Q1
        public double Q2WaterUnitCal(int units);//Q2
        public double Q3YearSalary(int year);//Q3
        public (double, double) Q4YearlyInterest(double principal);//Q4
        public string Q5SwitchSelect(int select);//Q5
        public List<int> Q6ForWhileNumber(int numbers);//Q5
        public int Q73AddBy2To12OrMore(int start, int add,int end);//Q7
        public int Q8DivideBy4To3(int start, int divide, int end);//Q7
        public (int,int) Q9ModFanClub(int start, int fan, int end);//Q7
        public List<string> Q10MutipleByInput(int muti);//Q7







    }
}
