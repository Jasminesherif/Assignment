using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    
    
    class Program
    {
        public class BasicApp
        {
            enum UserRole
            {
                Admin,
                Manager,
                Employee
            };
            static void Main(string[] args)
            {
                Console.WriteLine("Enter your name, age and favourite programming language respectively");
                string name = Console.ReadLine();
                int age = Convert.ToInt32(Console.ReadLine());
                string language = Console.ReadLine();
                Console.WriteLine($"Hello, {name}! You're {age} and love {language}!\n");


                bool flag;
                do
                {
                    flag = false;
                    Console.WriteLine("Enter a number  from 0 to 2 based on your role");
                    bool valid = int.TryParse(Console.ReadLine(), out int userrole);
                    if (valid && Enum.IsDefined(typeof(UserRole), userrole)) //If the user entered a number and that number is one of the defined roles (0, 1, 2), then continue
                    {
                        UserRole role = (UserRole)userrole;
                        switch (role)
                        {
                            case UserRole.Admin:
                                Console.WriteLine($"{role.ToString()}: You have full access");
                                break;
                            case UserRole.Manager:
                                Console.WriteLine(role.ToString() + ": You manage teams");
                                break;
                            case UserRole.Employee:
                                Console.WriteLine($"{role.ToString()}: You have limited access");
                                break;
                            default:
                                Console.WriteLine("Invalid choice, try again");
                                flag = true;
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice, try again");
                        flag = true;
                    }
                } while (flag);


                int hours = 0, totalhours = 0;
                double avghours = 0;
                Console.WriteLine("Enter how many working hours you have worked this week for each day");
                for (int i = 0; i < 7; i++)
                {
                    hours = Convert.ToInt32(Console.ReadLine());
                    while (hours < 0)
                    {
                        Console.WriteLine("Invalid entery, please re-enter your working hours for today");
                        hours = Convert.ToInt32(Console.ReadLine());
                    }
                    totalhours += hours;
                }
                avghours = totalhours / 7.0;
                Console.WriteLine("Total hours worked this week: " + totalhours);
                Console.WriteLine("Average hours/day: " + avghours);

                string[] process = new[] { "Check-In", "Meeting", "Coding", "Break", "Submit Report" };
                Console.WriteLine("\nDaily Workflow: ");
                for (int i = 0; i < 5; i++)
                {
                    Thread.Sleep((500));
                    Console.WriteLine(process[i]);
                }
            }
        }
    }
}
