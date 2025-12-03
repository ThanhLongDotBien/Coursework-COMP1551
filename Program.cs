using System;
using System.Collections.Generic;

namespace DesktopInformationSystem
{
    // Abstract base class representing a generic person.
    // This class holds all attributes that are common for Students, Teachers and Administration Staff.
    public abstract class Person
    {
        // Encapsulated properties 
        public int Id { get; set; }
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Role { get; protected set; } // Student, Teacher, AdminStaff

        // Returns a formatted summary of the common data.
        public virtual string GetCommonSummary()
        {
            return $"ID: {Id} | Name: {Name} | Tel: {Telephone} | Email: {Email} | Role: {Role}";
        }

        // Abstract method that each subclass must implement to provide its role-specific details. This is where polymorphism is used.
        public abstract string GetSpecificSummary();
    }

// Teacher class – derives from Person and adds salary and two subjects.
    public class Teacher : Person
    {
        public decimal Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }

        public Teacher()
        {
            Role = "Teacher";
        }

        // Provide role-specific summary that will be called polymorphically.
        public override string GetSpecificSummary()
        {
            return $"Salary: {Salary} | Subjects: {Subject1}, {Subject2}";
        }
    }

    // AdminStaff class – derives from Person and adds salary,full-time/partime work and weekly working hours.
    public class AdminStaff : Person
    {
        public decimal Salary { get; set; }
        public bool IsFullTime { get; set; }
        public int WorkingHours { get; set; }

        public AdminStaff()
        {
            Role = "AdminStaff";
        }

        public override string GetSpecificSummary()
        {
            string type = IsFullTime ? "Full-time" : "Part-time";
            return $"Salary: {Salary} | Type: {type} | Weekly hours: {WorkingHours}";
        }
    }

    // Student class – derives from Person and adds three subjects studied by the student.
    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }

        public Student()
        {
            Role = "Student";
        }

        public override string GetSpecificSummary()
        {
            return $"Subjects: {Subject1}, {Subject2}, {Subject3}";
        }
    }

    // SystemUser class – represents the (single) Administrator who operates the system. This class contains the list of Person objects and implements all record-management.
    //  -  Add new data
    //  -  View all existing data
    //  -  View data by user group
    //  -  Edit existing data
    //  -  Delete existing data
    public class SystemUser
    {
        // Collection that stores all records (Students, Teachers, AdminStaff).
        private readonly List<Person> records = new List<Person>();

        // Auto-increment ID used when new records are created.
        private int nextId = 1;

        // Public entry point used by Program.Main()
        // Runs the main menu loop until the user chooses to exit.
        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                ShowMainMenu();
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddRecord();
                        break;
                    case "2":
                        ViewAll();
                        break;
                    case "3":
                        ViewByGroup();
                        break;
                    case "4":
                        EditRecord();
                        break;
                    case "5":
                        DeleteRecord();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option, please try again.\n");
                        break;
                }
            }

            Console.WriteLine("Application closed. Press any key to exit.");
            Console.ReadKey();
        }

        // Displays the main menu.
        private void ShowMainMenu()
        {
            Console.WriteLine("=== Desktop Information System ===");
            Console.WriteLine("1. Add new record");
            Console.WriteLine("2. View all records");
            Console.WriteLine("3. View records by user group");
            Console.WriteLine("4. Edit existing record");
            Console.WriteLine("5. Delete existing record");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
        }

        // ADD NEW RECORD function
        // Creates a new object of the selected type and collects all necessary attribute values from the SystemUser.
        private void AddRecord()
        {
            Console.WriteLine("Select the type of record to add:");
            Console.WriteLine("1. Teacher");
            Console.WriteLine("2. Administration Staff");
            Console.WriteLine("3. Student");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            Person person;

            switch (choice)
            {
                case "1":
                    person = new Teacher();
                    break;
                case "2":
                    person = new AdminStaff();
                    break;
                case "3":
                    person = new Student();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Returning to main menu.\n");
                    return;
            }

            // Set auto-generated ID
            person.Id = nextId++;
            // Collect common details (name, phone, email)
            FillCommonData(person);
            // Collect specific details per type
            FillSpecificData(person);

            records.Add(person);
            Console.WriteLine("Record added successfully.\n");
        }

        // Collects the common attributes that every Person must have.
        private void FillCommonData(Person person)
        {
            // Name (letters and spaces only)
            person.Name = ReadValidInput(
                "Enter name: ",
                IsValidName,
                "Name must contain only letters and spaces."
            );

            // Telephone (digits, 10–11 characters)
            person.Telephone = ReadValidInput(
                "Enter telephone (digits only, max 11): ",
                IsValidTelephone,
                "Telephone must contain only digits and be 10–11 characters long."
            );

            // Email (must contain '@' not at the start or end)
            person.Email = ReadValidInput(
                "Enter email: ",
                IsValidEmail,
                "Email must contain '@' and cannot start or end with '@'."
            );
        }

        // Collects the role-specific data depending on the runtime type.
        private void FillSpecificData(Person person)
        {
            if (person is Teacher teacher)
            {
                teacher.Salary = ReadValidDecimal(
                    "Enter salary (minimum 10000): ",
                    IsValidSalary,
                    "Salary must be a number equal to or greater than 10000."
                );

                teacher.Subject1 = ReadValidInput(
                    "Enter first subject: ",
                    IsValidSubject,
                    "Subject must contain at least one letter."
                );

                teacher.Subject2 = ReadValidInput(
                    "Enter second subject: ",
                    IsValidSubject,
                    "Subject must contain at least one letter."
                );
            }
            else if (person is AdminStaff admin)
            {
                admin.Salary = ReadValidDecimal(
                    "Enter salary (minimum 10000): ",
                    IsValidSalary,
                    "Salary must be a number equal to or greater than 10000."
                );

                Console.Write("Is this staff member full-time? (Y/N): ");
                string answer = Console.ReadLine();
                admin.IsFullTime = answer.Equals("Y", StringComparison.OrdinalIgnoreCase);

                admin.WorkingHours = ReadValidInt(
                    "Enter weekly working hours (1–60): ",
                    IsValidWorkingHours,
                    "Working hours must be an integer between 1 and 60."
                );
            }
            else if (person is Student student)
            {
                //three subjects
                student.Subject1 = ReadValidInput(
                    "Enter first subject: ",
                    IsValidSubject,
                    "Subject must contain at least one letter."
                );

                student.Subject2 = ReadValidInput(
                    "Enter second subject: ",
                    IsValidSubject,
                    "Subject must contain at least one letter."
                );

                student.Subject3 = ReadValidInput(
                    "Enter third subject: ",
                    IsValidSubject,
                    "Subject must contain at least one letter."
                );
            }
        }

        // VIEW ALL RECORDS function
        // Lists every record stored in the system together with common and role-specific details.
        private void ViewAll()
        {
            if (records.Count == 0)
            {
                Console.WriteLine("There are no records in the system.\n");
                return;
            }

            Console.WriteLine("=== All Records ===");
            foreach (Person person in records)
            {
                PrintPerson(person);
            }
            Console.WriteLine();
        }

        // VIEW BY GROUP function
        // Filters records by user group (Teacher / AdminStaff / Student).
        private void ViewByGroup()
        {
            Console.WriteLine("View records for:");
            Console.WriteLine("1. Teachers");
            Console.WriteLine("2. Administration Staff");
            Console.WriteLine("3. Students");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            string roleFilter;

            switch (choice)
            {
                case "1":
                    roleFilter = "Teacher";
                    break;
                case "2":
                    roleFilter = "AdminStaff";
                    break;
                case "3":
                    roleFilter = "Student";
                    break;
                default:
                    Console.WriteLine("Invalid choice.\n");
                    return;
            }

            List<Person> filtered = records.FindAll(p => p.Role == roleFilter);

            if (filtered.Count == 0)
            {
                Console.WriteLine($"No records found for group: {roleFilter}.\n");
                return;
            }

            Console.WriteLine($"=== Records for {roleFilter} ===");
            foreach (Person person in filtered)
            {
                PrintPerson(person);
            }
            Console.WriteLine();
        }

        // Helper used to print one Person using polymorphism.
        private void PrintPerson(Person person)
        {
            Console.WriteLine(person.GetCommonSummary());
            Console.WriteLine(person.GetSpecificSummary());
            Console.WriteLine("----------------------------------------");
        }

        // EDIT EXISTING RECORD function
        // Allows the SystemUser to choose a record by ID and modify both common and role-specific information.
        private void EditRecord()
        {
            if (records.Count == 0)
            {
                Console.WriteLine("There are no records to edit.\n");
                return;
            }

            // Show a compact list of records (ID + name + role)
            Console.WriteLine("=== Existing Records ===");
            foreach (Person p in records)
            {
                Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Role: {p.Role}");
            }

            int id = ReadValidInt(
                "Enter the ID of the record to edit: ",
                value => value > 0,
                "ID must be a positive integer."
            );

            Person record = records.Find(p => p.Id == id);

            if (record == null)
            {
                Console.WriteLine("No record found with the given ID.\n");
                return;
            }

            Console.WriteLine("Editing record:");
            PrintPerson(record);

            // Re-enter common data (user may keep old value by pressing Enter)
            EditCommonData(record);
            // Re-enter specific data
            EditSpecificData(record);

            Console.WriteLine("Record updated successfully.\n");
        }

        // Allows editing of common data fields with the option to keep the existing value by pressing Enter.
        private void EditCommonData(Person person)
        {
            Console.Write($"Name ({person.Name}): ");
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && IsValidName(input))
                person.Name = input;

            Console.Write($"Telephone ({person.Telephone}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && IsValidTelephone(input))
                person.Telephone = input;

            Console.Write($"Email ({person.Email}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && IsValidEmail(input))
                person.Email = input;
        }

        // Edits role-specific data depending on runtime type.
        private void EditSpecificData(Person person)
        {
            if (person is Teacher teacher)
            {
                Console.Write($"Salary ({teacher.Salary}): ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) &&
                    decimal.TryParse(input, out decimal s) &&
                    IsValidSalary(s))
                {
                    teacher.Salary = s;
                }

                Console.Write($"Subject1 ({teacher.Subject1}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && IsValidSubject(input))
                    teacher.Subject1 = input;

                Console.Write($"Subject2 ({teacher.Subject2}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && IsValidSubject(input))
                    teacher.Subject2 = input;
            }
            else if (person is AdminStaff admin)
            {
                Console.Write($"Salary ({admin.Salary}): ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) &&
                    decimal.TryParse(input, out decimal s) &&
                    IsValidSalary(s))
                {
                    admin.Salary = s;
                }

                Console.Write($"Is full-time (Y/N, currently {(admin.IsFullTime ? "Y" : "N")}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    admin.IsFullTime = input.Equals("Y", StringComparison.OrdinalIgnoreCase);
                }

                Console.Write($"Working hours ({admin.WorkingHours}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) &&
                    int.TryParse(input, out int h) &&
                    IsValidWorkingHours(h))
                {
                    admin.WorkingHours = h;
                }
            }
            else if (person is Student student)
            {
                Console.Write($"Subject1 ({student.Subject1}): ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && IsValidSubject(input))
                    student.Subject1 = input;

                Console.Write($"Subject2 ({student.Subject2}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && IsValidSubject(input))
                    student.Subject2 = input;

                Console.Write($"Subject3 ({student.Subject3}): ");
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && IsValidSubject(input))
                    student.Subject3 = input;
            }
        }

        // DELETE EXISTING RECORD
        // Allows the SystemUser to select a record by ID and remove it after a confirmation.
        private void DeleteRecord()
        {
            if (records.Count == 0)
            {
                Console.WriteLine("There are no records to delete.\n");
                return;
            }

            Console.WriteLine("=== Existing Records ===");
            foreach (Person p in records)
            {
                Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Role: {p.Role}");
            }

            int id = ReadValidInt(
                "Enter the ID of the record to delete: ",
                value => value > 0,
                "ID must be a positive integer."
            );

            Person record = records.Find(p => p.Id == id);

            if (record == null)
            {
                Console.WriteLine("No record found with the given ID.\n");
                return;
            }

            Console.Write("Are you sure you want to delete this record? (Y/N): ");
            string confirm = Console.ReadLine();

            if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                records.Remove(record);
                Console.WriteLine("Record deleted successfully.\n");
            }
            else
            {
                Console.WriteLine("Delete operation cancelled.\n");
            }
        }

        // The following methods implement the input validation
        //  - name has no digits
        //  - telephone digits only, length 10–11
        //  - email contains '@'
        //  - salary >= 10000
        //  - working hours 1–60
        //  - subject contains at least one letter
        private bool IsValidName(string name)
        {
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                {
                    return false;
                }
            }
            return !string.IsNullOrWhiteSpace(name);
        }

        private bool IsValidTelephone(string tel)
        {
            if (string.IsNullOrWhiteSpace(tel)) return false;
            if (tel.Length < 10 || tel.Length > 11) return false;

            foreach (char c in tel)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            int atIndex = email.IndexOf('@');

            // must contain '@' and it cannot be first or last character
            return atIndex > 0 && atIndex < email.Length - 1;
        }

        private bool IsValidSalary(decimal salary)
        {
            return salary >= 10000m;
        }

        private bool IsValidWorkingHours(int hours)
        {
            return hours >= 1 && hours <= 60;
        }

        private bool IsValidSubject(string subject)
        {
            if (string.IsNullOrWhiteSpace(subject)) return false;

            bool hasLetter = false;
            foreach (char c in subject)
            {
                if (char.IsLetter(c))
                {
                    hasLetter = true;
                    break;
                }
            }

            // must contain at least one letter (can still include numbers)
            return hasLetter;
        }

        // Generic input helpers – re-used across the SystemUser methods to keep main logic readable and centralise validation and error messages.
        private string ReadValidInput(string prompt, Func<string, bool> validator, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (validator(input))
                {
                    return input;
                }

                Console.WriteLine(errorMessage);
            }
        }

        private decimal ReadValidDecimal(string prompt, Func<decimal, bool> validator, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (decimal.TryParse(input, out decimal value) && validator(value))
                {
                    return value;
                }

                Console.WriteLine(errorMessage);
            }
        }

        private int ReadValidInt(string prompt, Func<int, bool> validator, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value) && validator(value))
                {
                    return value;
                }

                Console.WriteLine(errorMessage);
            }
        }
    }
    // Program class – contains the Main method which is the entry point for the application. It simply creates one SystemUser (administrator) and starts the menu loop.
  
    internal class Program
    {
        private static void Main(string[] args)
        {
            SystemUser admin = new SystemUser();
            admin.Run();
        }
    }
}
