using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_03
{
    class Program
    {
        static List<Student> students = new List<Student>();
        static List<Teacher> teachers = new List<Teacher>();

        static void Main()
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ============================
            //  TỰ ĐỘNG THÊM DỮ LIỆU TEST
            // ============================

            students.Add(new Student { ID = "201", FullName = "An", Faculty = "CNTT", AverageScore = 9.2f });
            students.Add(new Student { ID = "202", FullName = "Bình", Faculty = "QTKD", AverageScore = 6.3f });
            students.Add(new Student { ID = "203", FullName = "Chi", Faculty = "CNTT", AverageScore = 7.5f });
            students.Add(new Student { ID = "204", FullName = "Dũng", Faculty = "CNTT", AverageScore = 4.8f });

            teachers.Add(new Teacher { ID = "01", FullName = "Thầy Phong", Address = "Quận 9" });
            teachers.Add(new Teacher { ID = "02", FullName = "Cô Lan", Address = "Thủ Đức" });
            teachers.Add(new Teacher { ID = "03", FullName = "Thầy Hòa", Address = "Quận 9" });

            Console.WriteLine("Đã có sẵn dữ liệu mẫu!\n");

            // ============================
            // MENU CHÍNH
            // ============================

            bool isRunning = true;
            while (isRunning)
            {
                PrintMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddStudent(); break;
                    case "2": AddTeacher(); break;
                    case "3": DisplayStudents(); break;
                    case "4": DisplayTeachers(); break;
                    case "5": CountLists(); break;
                    case "6": FilterStudentByFaculty(); break;
                    case "7": FilterTeacherByAddress(); break;
                    case "8": HighestScoreFaculty(); break;
                    case "9": StudentGradeCount(); break;
                    case "0": isRunning = false; break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ"); break;
                }
            }
        }


        static void PrintMenu()
        {
            Console.WriteLine("\n=== BÀI 3 MENU ===");
            Console.WriteLine("1 – Thêm Sinh viên");
            Console.WriteLine("2 – Thêm Giáo viên");
            Console.WriteLine("3 – Xuất danh sách SV");
            Console.WriteLine("4 – Xuất danh sách GV");
            Console.WriteLine("5 – Tổng số lượng");
            Console.WriteLine("6 – SV theo khoa");
            Console.WriteLine("7 – GV theo địa chỉ");
            Console.WriteLine("8 – SV có ĐTB cao nhất theo khoa");
            Console.WriteLine("9 – Thống kê xếp loại");
            Console.WriteLine("0 – Thoát");
            Console.Write("Chọn: ");
        }

        static void AddStudent()
        {
            Student s = new Student();
            Console.Write("MSSV: "); s.ID = Console.ReadLine();
            Console.Write("Họ tên: "); s.FullName = Console.ReadLine();
            Console.Write("Khoa: "); s.Faculty = Console.ReadLine();
            Console.Write("ĐTB: "); float.TryParse(Console.ReadLine(), out float dtb);
            s.AverageScore = dtb;
            students.Add(s);
        }

        static void AddTeacher()
        {
            Teacher t = new Teacher();
            Console.Write("MSGV: "); t.ID = Console.ReadLine();
            Console.Write("Họ tên: "); t.FullName = Console.ReadLine();
            Console.Write("Địa chỉ: "); t.Address = Console.ReadLine();
            teachers.Add(t);
        }

        static void DisplayStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Danh sách sinh viên trống.");
                return;
            }

            Console.WriteLine("\n+---------+----------------------+------------+------+\n" +
                              "| MSSV    | Họ tên               | Khoa       | ĐTB  |\n" +
                              "+---------+----------------------+------------+------+");

            foreach (var s in students)
                Console.WriteLine($"| {s.ID,-7} | {s.FullName,-20} | {s.Faculty,-10} | {s.AverageScore,4} |");

            Console.WriteLine("+---------+----------------------+------------+------+\n");
        }
        static void DisplayTeachers()
        {
            if (teachers.Count == 0)
            {
                Console.WriteLine("Danh sách giáo viên trống.");
                return;
            }

            Console.WriteLine("\n+---------+----------------------+------------------+\n" +
                              "| MSGV    | Họ tên               | Địa chỉ          |\n" +
                              "+---------+----------------------+------------------+");

            foreach (var t in teachers)
                Console.WriteLine($"| {t.ID,-7} | {t.FullName,-20} | {t.Address,-16} |");

            Console.WriteLine("+---------+----------------------+------------------+\n");
        }
        static void CountLists()
        {
            Console.WriteLine($"Tổng sinh viên: {students.Count}");
            Console.WriteLine($"Tổng giáo viên: {teachers.Count}");
        }

        static void FilterStudentByFaculty()
        {
            Console.Write("Nhập khoa: ");
            string k = Console.ReadLine();
            DisplayStudents(students.Where(s => s.Faculty.Equals(k, StringComparison.OrdinalIgnoreCase)).ToList());
        }

        static void FilterTeacherByAddress()
        {
            Console.Write("Nhập địa chỉ: ");
            string a = Console.ReadLine();
            DisplayTeachers(teachers.Where(t => t.Address.Contains(a)).ToList());
        }

        static void HighestScoreFaculty()
        {
            Console.Write("Nhập khoa: ");
            string k = Console.ReadLine();
            var list = students.Where(s => s.Faculty.Equals(k, StringComparison.OrdinalIgnoreCase)).ToList();
            float max = list.Max(s => s.AverageScore);
            DisplayStudents(list.Where(s => s.AverageScore == max).ToList());
        }

        static void StudentGradeCount()
        {
            var grades = new Dictionary<string, Func<float, bool>>()
            {
                {"Xuất sắc (9-10)", x => x >= 9 && x <= 10 },
                {"Giỏi (8-<9)", x => x >= 8 && x < 9 },
                {"Khá (7-<8)", x => x >= 7 && x < 8 },
                {"TB (5-<7)", x => x >= 5 && x < 7 },
                {"Yếu (4-<5)", x => x >= 4 && x < 5 },
                {"Kém (<4)", x => x < 4 }
            };

            foreach (var g in grades)
                Console.WriteLine($"{g.Key}: {students.Count(s => g.Value(s.AverageScore))}");
        }

        // Overload để in subset
        static void DisplayStudents(List<Student> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Danh sách trống.");
                return;
            }

            Console.WriteLine("\n+---------+----------------------+------------+------+\n" +
                              "| MSSV    | Họ tên               | Khoa       | ĐTB  |\n" +
                              "+---------+----------------------+------------+------+");

            foreach (var s in list)
                Console.WriteLine($"| {s.ID,-7} | {s.FullName,-20} | {s.Faculty,-10} | {s.AverageScore,4} |");

            Console.WriteLine("+---------+----------------------+------------+------+\n");
        }
        static void DisplayTeachers(List<Teacher> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Danh sách trống.");
                return;
            }

            Console.WriteLine("\n+---------+----------------------+------------------+\n" +
                              "| MSGV    | Họ tên               | Địa chỉ          |\n" +
                              "+---------+----------------------+------------------+");

            foreach (var t in list)
                Console.WriteLine($"| {t.ID,-7} | {t.FullName,-20} | {t.Address,-16} |");

            Console.WriteLine("+---------+----------------------+------------------+\n");
        }
    }
}
