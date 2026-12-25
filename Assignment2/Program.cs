namespace Assignment2
{
    internal class Program
    {
        static void Main2(string[] args)
        {
            Employee o1 = new Employee("Amol", 123456, 10);
            Console.WriteLine("Name :" + o1.Name + " Emp No : " + o1.EmpNo + "Dept No :" + o1.DeptNo);
            Employee o2 = new Employee("Amol", 123456);
            Employee o3 = new Employee("Amol");
            Employee o4 = new Employee();

            Console.WriteLine(o1); 
            Console.WriteLine(o2); 
            Console.WriteLine(o3); 
            Console.WriteLine(o4);
           
            
            Console.ReadLine();
        }
    }

   public class Employee
    {
        private String name;
        private int empNo;
        private decimal basic;
        private short deptNo;
        public decimal overTime;

        public Employee(String name =" dummy", int empNo=1, short deptNo=1,decimal overTime = 1000,decimal salary = 1000)
        {
            this.name = name;
            this.empNo = empNo;
            this.deptNo = deptNo;
            this.overTime = overTime;
            this.basic = basic;

        }


       // public Employee(String name, int empNo, short deptNo)
       // {
       //     this.name = name;
       //     this.empNo = empNo;
       //     this.basic = deptNo;
       // }
       // public Employee(String name, int empNo)
       // {
       //     this.name = name;
       //     this.empNo = empNo;
       
       // }
       //public  Employee(String name)
       // {
       //     this.name = name;
            
       // }
       // public Employee()
       // {
       // }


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
                if (value < 0)
                {
                    Console.WriteLine("Employee number must be greater than 0");
                }
                else
                {
                    empNo = value;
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
            return basic + overTime;
        }

        

    }
}
