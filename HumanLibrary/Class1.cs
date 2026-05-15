using System;

namespace HumanLibrary
{
    public class Person
    {
        public int Age { get; set; }
        public string Gender { get; set; }
        public double Height { get; set; } 
        public double Weight { get; set; } //
        public string Nationality { get; set; }
        public string Religion { get; set; }
        public string Profession { get; set; }
        public string PassportData { get; set; }

        public Person(int age, string gender, double height, double weight,
                      string nationality, string religion, string profession, string passportData)
        {
            Age = age;
            Gender = gender;
            Height = height;
            Weight = weight;
            Nationality = nationality;
            Religion = religion;
            Profession = profession;
            PassportData = passportData;
        }

        public double CalculateBMI()
        {
            if (Height <= 0) return 0;
            return Weight / (Height * Height);
        }

        public virtual string GetInfo()
        {
            return $"Людина: {Profession}, Вік: {Age}, Стать: {Gender}, BMI: {CalculateBMI():F2}";
        }
    }

    public class Student : Person
    {
        public string StudentIdCard { get; set; }
        public string Group { get; set; }

        public Student(int age, string gender, double height, double weight,
                       string nationality, string religion, string profession, string passportData,
                       string studentIdCard, string group)
            : base(age, gender, height, weight, nationality, religion, profession, passportData)
        {
            StudentIdCard = studentIdCard;
            Group = group;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Студент групи: {Group}, Квиток: {StudentIdCard}";
        }
    }

    public class Employee : Person
    {
        public string DepartmentName { get; set; }
        public string Position { get; set; }

        public Employee(int age, string gender, double height, double weight,
                        string nationality, string religion, string profession, string passportData,
                        string departmentName, string position)
            : base(age, gender, height, weight, nationality, religion, profession, passportData)
        {
            DepartmentName = departmentName;
            Position = position;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Відділ: {DepartmentName}, Посада: {Position}";
        }
    }
}