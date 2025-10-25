using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static string[] Employee_code = new string[20];
        static string[] Employee_name = new string[20];
        static string[] Employee_password = new string[20];
        static string[] Employeee_Type = new string[20];
        static bool[] Employee_Active = new bool[20];

        static string[] Product_code = new string[20];
        static string[] Product_name = new string[20];
        static int[] Product_Qa = new int[20];

        static string[] Sale_code = new string[20];
        static string[] Sale_Employee_Code = new string[20];
        static string[] Sale_Product_Code = new string[20];
        static int[] Sale_Qantities = new int[20];

        static int Employee_number = 0;
        static int Product_number = 0;
        static int Sale_number = 0;

        static void Main(string[] args)
        {
            add_new_admin();
            First_Ui();
        }
        static void First_Ui()
        {
            bool loop = true;
            while (loop)
            {
                Console.Clear();
                Console.WriteLine("Sales System");
                Console.WriteLine("A - Admin");
                Console.WriteLine("B - Employee");
                Console.WriteLine("C - Exit");
                Console.Write("Choice: ");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 1 || choice == 2)
                {
                    Login();
                }
                else if (choice == 3)
                {
                    loop = false;
                }
            }
        }

        static void Login()
        {
            Console.Clear();
            Console.Write("Username: ");
            string UserName = Console.ReadLine();
            Console.Write("Password: ");
            string Password = Console.ReadLine();

            for (int i = 0; i < Employee_number; i++)
            {
                if (Employee_name[i] == UserName && Employee_password[i] == Password)
                {
                    if (Employee_Active[i])
                    {
                        if (Employeee_Type[i] == "A")
                        {
                            AdminUI();
                        }
                        else if (Employeee_Type[i] == "E")
                        {
                            EmployeeUI(Employee_code[i]);
                        }
                    }
                }
            }
        }

        static void AdminUI()
        {
            bool loop = true;
            while (loop)
            {
                Console.WriteLine(" Admin Menu ");
                Console.WriteLine("1 - Show employees ");
                Console.WriteLine("2 - Add employee");
                Console.WriteLine("3 - Activate or Deactivate account");
                Console.WriteLine("4 - Add product");
                Console.WriteLine("5 - Edit quantity");
                Console.WriteLine("6 - Show products ");
                Console.WriteLine("7 - Show sales by id product");
                Console.WriteLine("8 - Show sales by id employee");
                Console.WriteLine("9 - Switch account");
                Console.WriteLine("10 - Exit program");

                string choice = Console.ReadLine().ToLower();

                switch (choice)
                {
                    case "1":
                        Show_Employees();
                        break;
                    case "2":
                        Add_Employee();
                        break;
                    case "3":
                        make_Activate_Deactivate();
                        break;
                    case "4":
                        Add_Product();
                        break;
                    case "5":
                        Modify_Quantity();
                        break;
                    case "6":
                        Show_Products();
                        break;
                    case "7":
                        Show_Sales_by_product();
                        break;
                    case "8":
                        Show_Sales_by_Emp();
                        break;
                    case "9":
                        loop = false;
                        break;
                    case "10":
                        Environment.Exit(0);
                        break;
                }
            }
        }

        static void EmployeeUI(string empCode)
        {
            bool loop = true;
            while (loop)
            {
                Console.Clear();
                Console.WriteLine("Employee Menu");
                Console.WriteLine("1 - Sale ");
                Console.WriteLine("2 - Show emp salf sale ");
                Console.WriteLine("3 - Switch account");
                Console.WriteLine("4 - Exit program");

                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    MakeSale(empCode);
                }
                else if (choice == "2")
                {
                    ShowMySales(empCode);
                }
                else if (choice == "3")
                {
                    loop = false;
                }
                else if (choice == "4")
                {
                    Environment.Exit(0);
                }
            }
        }

        static void Show_Employees()
        {
            for (int i = 0; i < Employee_number; i++)
            {
                Console.WriteLine("emp code : " + Employee_code[i]);
                Console.WriteLine("emp name : " + Employee_name[i]);
                Console.WriteLine("emp password : " + Employee_password[i]);
                Console.WriteLine("emp type : " + Employeee_Type[i]);
                Console.WriteLine("emp active : " + Employee_Active[i]);
            }
        }
        static void Add_Employee()
        {
            Console.WriteLine("Add Employee ");

            Console.Write("Employee code: ");
            string code = Console.ReadLine();
            Employee_code[Employee_number] = code;


            Console.Write("Employee name (one word): ");
            string name = Console.ReadLine();

            if (name.Contains(" "))
            {
                Console.WriteLine("Employee name must be one word!");
                return;
            }
            Employee_name[Employee_number] = name;

            Console.Write("Password at least 6 characters, starts with letter: ");
            string password = Console.ReadLine();

            if (password.Length < 6 || char.IsNumber(password[0]))
            {
                Console.WriteLine("Password must be at least 6 characters long and start with a letter!");
                return;
            }

            Employee_password[Employee_number] = password;


            Console.Write("Type A- Admin E- Employee : ");
            string Type = Console.ReadLine();
            if (Type == "A")
            {
                Employeee_Type[Employee_number] = "A";
            }
            else if (Type == "E")
            {
                Employeee_Type[Employee_number] = "E";
            }

            Employee_Active[Employee_number] = true;
            Employee_number++;

            Console.WriteLine(" add done");
        }

        static void make_Activate_Deactivate()
        {
            Console.Write("Employee code: ");
            string code = Console.ReadLine();
            Console.WriteLine("A - Activate   D - Deactivate ");
            string choies = Console.ReadLine();
            for (int i = 0; i < Employee_number; i++)
            {
                if (code == Employee_code[i])
                {
                    if (choies == "A")
                    {
                        Employee_Active[i] = true;
                    }
                    else if (choies == "D")
                    {
                        Employee_Active[i] = false;
                    }
                }
            }
        }
        static void Add_Product()
        {
            Console.Write("Product code: ");
            string code = Console.ReadLine();
            Console.Write("Code: ");
            Product_code[Product_number] = code;
            Console.Write("Name: ");
            Product_name[Product_number] = Console.ReadLine();
            Console.Write("Quantity: ");
            Product_Qa[Product_number] = int.Parse(Console.ReadLine());
            Product_number++;
            Console.WriteLine("add done ");
        }

        static void Modify_Quantity()
        {
            Console.Write("Product code : ");
            string code = Console.ReadLine();

            for (int i = 0; i < Product_number; i++)
            {
                if (Product_code[i] == code)
                {
                    Console.Write("New quantity: ");
                    int new_value = int.Parse(Console.ReadLine());

                    int total = 0;
                    for (int j = 0; j < Sale_number; j++)
                    {
                        if (Sale_Product_Code[j] == code)
                        {
                            total += Sale_Qantities[j];
                        }
                    }

                    if (new_value >= total)
                    {
                        Product_Qa[i] = new_value;
                        Console.WriteLine(" modified Done");
                    }
                    else
                    {
                        Console.WriteLine("New quantity must be greater than or equal to total sales");
                    }
                }
            }
        }

        static void Show_Products()
        {
            for (int i = 0; i < Product_number; i++)
            {
                Console.WriteLine("Product Code : " + Product_code[i]);
                Console.WriteLine("Product name : " + Product_name[i]);
                Console.WriteLine("Product Quantities : " + Product_Qa[i]);
            }
        }
        static void Show_Sales_by_product()
        {
            Console.Write("Enter product code: ");
            string code = Console.ReadLine();

            for (int i = 0; i < Sale_number; i++)
            {
                if (Sale_Product_Code[i] == code)
                {
                    Console.WriteLine("Sale Code : " + Sale_code[i]);
                    Console.WriteLine("Emp Code : " + Sale_Employee_Code[i]);
                    Console.WriteLine("Product Code : " + Sale_Product_Code[i]);
                    Console.WriteLine("Sale Quantities : " + Sale_Qantities[i]);
                }
            }
        }

        static void Show_Sales_by_Emp()
        {
            Console.Write("Enter employee code: ");
            string code = Console.ReadLine();
            for (int i = 0; i < Sale_number; i++)
            {
                if (Sale_Employee_Code[i] == code)
                {
                    Console.WriteLine("Sale Code : " + Sale_code[i]);
                    Console.WriteLine("Emp Code : " + Sale_Employee_Code[i]);
                    Console.WriteLine("Product Code : " + Sale_Product_Code[i]);
                    Console.WriteLine("Sale Quantities : " + Sale_Qantities[i]);
                }
            }
        }

        static void MakeSale(string employeeCode)
        {
            Console.Write("Product code: ");
            string productCode = Console.ReadLine();

            int productIndex = -1;
            for (int i = 0; i < Product_number; i++)
            {
                if (Product_code[i] == productCode)
                {
                    productIndex = i;
                    break;
                }
            }

            Console.Write("Quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            if (quantity > Product_Qa[productIndex])
            {
                Console.WriteLine("Quantity not available!");
                return;
            }

            Console.Write("Sale code: ");
            string saleCode = Console.ReadLine();

            Sale_code[Sale_number] = saleCode;
            Sale_Employee_Code[Sale_number] = employeeCode;
            Sale_Product_Code[Sale_number] = productCode;
            Sale_Qantities[Sale_number] = quantity;
            Sale_number++;

            Product_Qa[productIndex] = Product_Qa[productIndex] - quantity;
            Console.WriteLine("Sale Done");
        }

        static void ShowMySales(string empCode)
        {
            for (int i = 0; i < Sale_number; i++)
            {
                if (Sale_Employee_Code[i] == empCode)
                {
                    Console.WriteLine("Sale Code : " + Sale_code[i]);
                    Console.WriteLine("Emp Code : " + Sale_Employee_Code[i]);
                    Console.WriteLine("Product Code : " + Sale_Product_Code[i]);
                    Console.WriteLine("Sale Quantities : " + Sale_Qantities[i]);
                }
            }
        }
        static void add_new_admin()
        {
            Employee_code[Employee_number] = "001";
            Employee_name[Employee_number] = "admin";
            Employee_password[Employee_number] = "admin";
            Employeee_Type[Employee_number] = "A";
            Employee_Active[Employee_number] = true;
            Employee_number++;

        }
    }
}