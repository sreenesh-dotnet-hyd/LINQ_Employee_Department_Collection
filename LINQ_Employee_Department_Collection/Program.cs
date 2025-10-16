using LINQ_Employee_Department_Collection.Models;

namespace LINQ_Employee_Department_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee{Id=1,Name="John",Department="IT",Salary=60000,DepartmentId=1},
                new Employee{Id=2,Name="Sarah",Department="IT",Salary=50000,DepartmentId=2},
                new Employee{Id=3,Name="Steve",Department="IT",Salary=70000,DepartmentId=1},
                new Employee{Id=4,Name="Anna",Department="IT",Salary=80000,DepartmentId=3},
                new Employee{Id=5,Name="Mike",Department="IT",Salary=65000,DepartmentId=3},
                new Employee{Id=6,Name="John",Department="IT",Salary=60000,DepartmentId=1},
            };

            List<Department> departments = new List<Department>
            {
                new Department{DepartmentId=1,DepartmentName="IT"},
                new Department{DepartmentId=2, DepartmentName="HR"},
                new Department{DepartmentId=3, DepartmentName="Finance" }
            };


            //Filtering Data using Where
            Console.WriteLine("1.Filtering Employees Data using Where salary > 60000");
            var filterResult = employees.Where(emp => emp.Salary > 60000);
            foreach(var emp in filterResult)
            {
                Console.WriteLine("ID:" + emp.Id + ",Name:" + emp.Name + ",Department:" + emp.Department + ",Salary:" + emp.Salary + ",DepartmentId:" + emp.DepartmentId);
            }
            Console.WriteLine("");
            Console.WriteLine("2.Display only employee names and salaries (annonymous type output)");
            var projectResult = employees.Select(emp => (emp.Name, emp.Salary));
            foreach (var emp in projectResult)
            {
                Console.WriteLine(emp.Name + ",Salary:" + emp.Salary);
            }
            Console.WriteLine("");
            Console.WriteLine("3.Sorting (OrderBy, OrderByDescending)");
            var sortingNameResult = employees.OrderBy(emp => emp.Name);
            var sortingSalaryResult = employees.OrderByDescending(emp=>emp.Salary);
            Console.WriteLine("");
            Console.WriteLine("4.Grouping(GroupBy)");
            var groupByDepartmentResult = employees.GroupBy(emp => emp.DepartmentId).Select(group=>
            new {
                DepartmentId=group.Key,
                EmployeeNames = group.Select(emp => emp.Name).ToList()
            }
            );


            foreach (var group in groupByDepartmentResult)
            {
                Console.WriteLine(group.DepartmentId);
               foreach(var emp in group.EmployeeNames)
                {
                    Console.Write(emp+",");
                }

                
                Console.WriteLine();
            }

            Console.WriteLine("");
            Console.WriteLine("5.Joining Collections (Join,GroupJoin)");

            var innerJoinResult = employees.Join(departments, emp => emp.DepartmentId, dept => dept.DepartmentId, (emp,dept)=>new {empName=emp.Name, deptName=dept.DepartmentName });
            foreach(var row in innerJoinResult)
            {
                Console.WriteLine(row.empName + "," + row.deptName);
            }

            Console.WriteLine("");
            Console.WriteLine("6.Distinct Elements");
            var distinctSelectResult = employees.Select(emp => emp.Name).Distinct();
            foreach(var row in distinctSelectResult)
            {
                Console.WriteLine(row);
            }

            Console.WriteLine("");
            Console.WriteLine("7.Pagination (Skip Take) - Names");
            var secondPageResults = distinctSelectResult.Skip(2).Take(2);
            foreach(var row in secondPageResults)
            {
                Console.WriteLine(row);
            }

        }
    }
}
