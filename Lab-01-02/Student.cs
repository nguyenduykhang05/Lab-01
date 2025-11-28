using System;

namespace Lab01_02
{
    class Student
    {
        public string StudentID { get; set; }
        public string FullName { get; set; }
        public float AverageScore { get; set; }
        public string Faculty { get; set; }

        public void Input()
        {
            Console.Write("Nhập MSSV: ");
            StudentID = Console.ReadLine();
            Console.Write("Nhập Họ tên: ");
            FullName = Console.ReadLine();
            Console.Write("Nhập Khoa: ");
            Faculty = Console.ReadLine();
            Console.Write("Nhập điểm trung bình: ");
            float.TryParse(Console.ReadLine(), out float dtb);
            AverageScore = dtb;
        }
    }
}
