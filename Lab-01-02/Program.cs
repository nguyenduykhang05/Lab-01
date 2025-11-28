using Lab01_02;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_02
{
    class Program
    {
        static List<Student> studentList = new List<Student>();

        static void Main()
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // --- Thêm dữ liệu mẫu ---
            studentList.Add(new Student { StudentID = "SV001", FullName = "Nguyễn Văn A", Faculty = "CNTT", AverageScore = 8.5f });
            studentList.Add(new Student { StudentID = "SV002", FullName = "Trần Thị B", Faculty = "Kinh tế", AverageScore = 7.2f });
            studentList.Add(new Student { StudentID = "SV003", FullName = "Lê Văn C", Faculty = "CNTT", AverageScore = 9.0f });
            studentList.Add(new Student { StudentID = "SV004", FullName = "Phạm Thị D", Faculty = "CNTT", AverageScore = 5.8f });
            studentList.Add(new Student { StudentID = "SV005", FullName = "Hoàng Văn E", Faculty = "Ngoại ngữ", AverageScore = 6.5f });
            studentList.Add(new Student { StudentID = "SV006", FullName = "Đỗ Thị F", Faculty = "Kinh tế", AverageScore = 4.5f });

            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                string c = Console.ReadLine();

                switch (c)
                {
                    case "1": AddStudent(); break;
                    case "2": DisplayStudentList(studentList); break;
                    case "3": FilterByFaculty(); break;
                    case "4": FilterByScore(5); break;
                    case "5": SortByScore(); break;
                    case "6": FilterByFacultyAndScore(); break;
                    case "7": HighestScoreCNTT(); break;
                    case "8": ClassificationCount(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
                }
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1 – Thêm sinh viên");
            Console.WriteLine("2 – Xuất danh sách sinh viên");
            Console.WriteLine("3 - Xuất các SV thuộc khoa nhập từ bàn phím");
            Console.WriteLine("4 - Xuất SV có điểm TB >= 5");
            Console.WriteLine("5 - Sắp xếp theo điểm TB tăng dần");
            Console.WriteLine("6 - SV có điểm TB >= 5 và thuộc khoa nhập từ bàn phím");
            Console.WriteLine("7 - SV có điểm TB cao nhất và thuộc khoa CNTT");
            Console.WriteLine("8 - Số lượng xếp loại theo thang điểm 10");
            Console.WriteLine("0 – Thoát");
            Console.Write("Chọn: ");
        }

        static void AddStudent()
        {
            Student s = new Student();
            s.Input();
            studentList.Add(s);
            Console.WriteLine("✔ Đã thêm sinh viên!");
        }

        static void DisplayStudentList(List<Student> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Danh sách trống.");
                return;
            }

            // Tiêu đề bảng
            Console.WriteLine("\n+---------+----------------------+------------+------+\n" +
                              "| MSSV    | Họ tên               | Khoa       | ĐTB  |\n" +
                              "+---------+----------------------+------------+------+");

            // In từng sinh viên
            foreach (var s in list)
            {
                Console.WriteLine($"| {s.StudentID,-7} | {s.FullName,-20} | {s.Faculty,-10} | {s.AverageScore,4} |");
            }

            Console.WriteLine("+---------+----------------------+------------+------+\n");
        }


        static void FilterByFaculty()
        {
            Console.Write("Nhập tên khoa cần lọc: ");
            string faculty = Console.ReadLine();

            var res = studentList.Where(s =>
                s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();

            DisplayStudentList(res);
        }

        static void FilterByScore(float minScore)
        {
            var res = studentList.Where(s => s.AverageScore >= minScore).ToList();
            DisplayStudentList(res);
        }

        static void SortByScore()
        {
            var res = studentList.OrderBy(s => s.AverageScore).ToList();
            DisplayStudentList(res);
        }

        static void FilterByFacultyAndScore()
        {
            Console.Write("Nhập tên khoa cần lọc: ");
            string faculty = Console.ReadLine();

            var res = studentList.Where(s => s.AverageScore >= 5 &&
                    s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();

            DisplayStudentList(res);
        }

        static void HighestScoreCNTT()
        {
            var res = studentList.Where(s =>
                    s.Faculty.Equals("CNTT", StringComparison.OrdinalIgnoreCase)).ToList();

            if (res.Count == 0)
            {
                Console.WriteLine("Không có sinh viên CNTT.");
                return;
            }

            float max = res.Max(s => s.AverageScore);
            var best = res.Where(s => s.AverageScore == max).ToList();

            Console.WriteLine($"\n✔ Sinh viên CNTT có ĐTB cao nhất: {max}");
            DisplayStudentList(best);
        }

        static void ClassificationCount()
        {
            var grades = new Dictionary<string, Func<float, bool>>()
            {
                {"Xuất sắc (9-10)", x => x >= 9 && x <= 10},
                {"Giỏi (8-<9)", x => x >= 8 && x < 9},
                {"Khá (7-<8)", x => x >= 7 && x < 8},
                {"Trung bình (5-<7)", x => x >= 5 && x < 7},
                {"Yếu (4-<5)", x => x >= 4 && x < 5},
                {"Kém (<4)", x => x < 4}
            };

            Console.WriteLine();
            foreach (var g in grades)
            {
                int count = studentList.Count(s => g.Value(s.AverageScore));
                Console.WriteLine($"{g.Key}: {count}");
            }
        }
    }
}
