using EFCoreStudentDept.Context;
using EFCoreStudentDept.Models;

namespace EFCoreStudentDept
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new MyContext())
            {
                bool exit = false;

                while (!exit)
                {
                    Console.WriteLine("\n===== Company Menu =====");
                    Console.WriteLine("1. Add Department");
                    Console.WriteLine("2. Add Project");
                    Console.WriteLine("3. Add Employee");
                    Console.WriteLine("4. Display Departments");
                    Console.WriteLine("5. Display Projects");
                    Console.WriteLine("6. Display Employees");
                    Console.WriteLine("0. Exit");
                    Console.Write("Choose option: ");

                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.WriteLine("Invalid input. Please enter a number.");
                        continue;
                    }

                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter Department Name: ");
                            string deptName = Console.ReadLine();
                            db.Departments.Add(new Department { DeptName = deptName });
                            db.SaveChanges();
                            Console.WriteLine("✅ Department Added!");
                            break;

                        case 2:
                            Console.Write("Enter Project Name: ");
                            string projName = Console.ReadLine();
                            db.Project.Add(new Project { ProjectName = projName });
                            db.SaveChanges();
                            Console.WriteLine("✅ Project Added!");
                            break;

                        case 3:
                            Console.Write("Enter Employee Name: ");
                            string empName = Console.ReadLine();

                            Console.Write("Enter DeptId: ");
                            if (!int.TryParse(Console.ReadLine(), out int deptId))
                            {
                                Console.WriteLine("❌ Invalid Department ID.");
                                break;
                            }

                            Console.Write("Enter ProjectId: ");
                            if (!int.TryParse(Console.ReadLine(), out int projId))
                            {
                                Console.WriteLine("❌ Invalid Project ID.");
                                break;
                            }

                            var department = db.Departments.Find(deptId);
                            var project = db.Project.Find(projId);

                            if (department == null || project == null)
                            {
                                Console.WriteLine("❌ Invalid Department or Project ID.");
                                break;
                            }

                            db.Employees.Add(new Employee
                            {
                                EmpName = empName,
                                DeptId = deptId,
                                ProjectId = projId
                            });
                            db.SaveChanges();
                            Console.WriteLine("✅ Employee Added!");
                            break;

                        case 4:
                            Console.WriteLine("\n--- Departments ---");
                            foreach (var d in db.Departments)
                                Console.WriteLine($"{d.DeptId} - {d.DeptName}");
                            break;

                        case 5:
                            Console.WriteLine("\n--- Projects ---");
                            foreach (var p in db.Project) 
                                Console.WriteLine($"{p.ProjectId} - {p.ProjectName}");
                            break;

                        case 6:
                            Console.WriteLine("---- Employees ----");
                            foreach (var e in db.Employees)
                                Console.WriteLine($"{e.EmpId} - {e.EmpName} - Dept:{e.DeptId} - Project:{e.ProjectId}");
                            break;


                        case 0:
                            exit = true;
                            Console.WriteLine("👋 Exiting...");
                            break;

                        default:
                            Console.WriteLine("❌ Invalid choice!");
                            break;
                    }
                }
            }


        }
    }
}
