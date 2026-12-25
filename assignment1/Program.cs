namespace assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Employee em = new Employee();
            em.Name = "Tukaram";

            Console.WriteLine(em.Name);


            em.EmpNo = 1;

            Console.WriteLine(em.EmpNo);


            em.Basic = 5555;
            Console.WriteLine(em.Basic);


            em.DeptNo = 5;
            Console.WriteLine(em.DeptNo);


            System.Console.WriteLine("Enter the salary");
            decimal salary = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Enter overtime");
           decimal overtime = decimal.Parse(Console.ReadLine());

            decimal totalSalary = em.GetNetSalary(salary, overtime);


            System.Console.WriteLine("Total salary" + totalSalary);
        }
    }
}
