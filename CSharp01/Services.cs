using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharp01
{
    public class Services : InterfaceServices
    {
        public Services()
        {
        }

        //________________________________Q1______________________________________
        public string Q1CheckGradeByPoints(int? points)
        {
            return points switch
            {
                null => "E",
                > 79 => "A",
                > 69 => "B",
                > 59 => "C",
                > 49 => "D",
                _ => "F",
            };
        }
        //________________________________________________________________________



        //________________________________Q2______________________________________
        public double Q2WaterUnitCal(int units)
        {
            double total = 0;
            if (units != 0)
            {
                int loop = 0;
                while (loop != units)
                {
                    loop++;
                    double cost = loop switch
                    {
                        > 30 => cost = 20,
                        > 20 => cost = 15,
                        > 10 => cost = 12,
                        _ => cost = 10,
                    };
                    total += cost;
                    Console.WriteLine($"Cost: {cost} Loop:{loop}");
                }
            }
            return total;
        }
        //________________________________________________________________________



        //________________________________Q3______________________________________
        public double Q3YearSalary(int year)
        {
            return year switch
            {
                > 5 => 20000,
                > 2 => 15000,
                _ => 12000,
            };
        }
        //________________________________________________________________________


        //________________________________Q4______________________________________
        public (double, double) Q4YearlyInterest(double principal)
        {
            double net = 0;
            double interest = 0.01;
            interest = principal switch
            {
                > 99999 => 0.03,
                > 49999 => 0.02,
                _ => 0.01
            };
            net = principal + (interest * principal);
            Console.WriteLine(net);
            return (net, interest * 100);
        }
        //________________________________________________________________________


        //________________________________Q5______________________________________
        public string Q5SwitchSelect(int select)
        {
            return select switch
            {
                1 => "ADD",
                2 => "SUBTRACT",
                3 => "EXIT",
                _ => "EXIT"
            };
        }
        //________________________________________________________________________

        //________________________________Q6______________________________________
        public List<int> Q6ForWhileNumber(int numbers)
        {
            List<int> ListNumbers = new List<int>();
            for (int i = 1; i <= numbers; i++)
            {
                ListNumbers.Add(i);
            }
            return ListNumbers;
        }
        //________________________________________________________________________


        //________________________________Q7______________________________________
        public int Q73AddBy2To12OrMore(int start, int add, int end)
        {
            int loop = 0;
            while (start <= end)
            {
                start += add;
                loop++;
            }
            return loop;
        }
        //________________________________________________________________________

        //________________________________Q8______________________________________
        public int Q8DivideBy4To3(int start, int divide, int end)
        {
            int loop = 0;
            while (start >= end)
            {
                start /= divide;
                loop++;
            }
            return loop;
        }
        //________________________________________________________________________

        //________________________________Q9______________________________________
        public (int, int) Q9ModFanClub(int start, int fan, int end)
        {
            int year = 0;
            double tempStart = start;
            while (tempStart <= end)
            {
                double percent = Convert.ToDouble(fan) / 100;
                tempStart += tempStart * percent;
                year++;
            }
            int endResult = Convert.ToUInt16(tempStart);
            return (endResult, year);
        }
        //________________________________________________________________________

        //________________________________Q10______________________________________
        public List<string> Q10MutipleByInput(int muti)
        {
            var mutiList = new List<string>();
            for (int i = 0; i <= 12; i++)
            {
                mutiList.Add($"{muti} x {i} = {muti * i}");
            }
            return mutiList;
        }
        //________________________________________________________________________

    }
}
