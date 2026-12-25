using System;
using System.Collections.Generic;
using System.Text;

namespace assignment1
{
    internal class Employee
    {

        private String name;
        private int empNo;
        private decimal basic;

        private short deptNo;

        public decimal overTime;

        public String Name
        {
            set
            {
                if (value == null)
                {
                    Console.WriteLine("Name is not empty");
                }
                else
                {
                    name = value;
                }
            }
            get
            {
                return name;
            }
        }

        public int EmpNo
        {

            set
            {
                if(value < 0)
                {
                    Console.WriteLine("Employee number must be greater than 0");
                }
                else
                {
                    empNo= value;
                }
            }

            get
            {
                return empNo;
            }

        }

        public decimal Basic
        {
           
            set
            {
                if (value > 1000 && value < 99999)
                {
                    basic = value;
                }
                else Console.WriteLine("basic is out Off Range");

          
            }
            get
            {
                return basic;
            }
        }

        public short DeptNo
        {
            

            set
            {
                if (value > 0)
                {
                    deptNo = value;
                }
                else Console.WriteLine("dept is invalid");


            }
            get
            {
                return deptNo;
            }
        }



        public decimal GetNetSalary(decimal basic, decimal overTime)
        {
            return basic+overTime;
        }
    }
}
