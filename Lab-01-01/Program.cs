using System;

namespace Lab01_01
{
    class Program
    {

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var rand = new Random();
            int targetNumber = rand.Next(100, 1000); // 100..999
            string target = targetNumber.ToString();
            const int MAX_GUESS = 7;
            int attempt = 0;
            bool won = false;

            Console.WriteLine("=== TRÒ CHƠI ĐOÁN SỐ (3 chữ số) ===");
            // Uncomment for debugging:
            // Console.WriteLine($"(DEBUG) Số cần đoán: {target}");

            while (attempt < MAX_GUESS && !won)
            {
                attempt++;
                Console.Write($"Lần đoán {attempt}/{MAX_GUESS}. Nhập số (3 chữ số): ");
                string guess = Console.ReadLine()?.Trim();

                if (!IsValidGuess(guess))
                {
                    Console.WriteLine("Dữ liệu không hợp lệ. Vui lòng nhập một số có 3 chữ số (100-999).");
                    attempt--; // không tính lượt nếu nhập sai
                    continue;
                }

                string feedback = GetFeedback(target, guess);
                Console.WriteLine($"Phản hồi: {feedback}");

                if (feedback == "+++")
                {
                    won = true;
                    Console.WriteLine($"Chúc mừng! Bạn đoán đúng số {target} trong {attempt} lần.");
                }
                else if (attempt == MAX_GUESS)
                {
                    Console.WriteLine($"Hết lượt! Số đúng là {target}. Chúc bạn may mắn lần sau.");
                }
            }

            Console.WriteLine("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }

        static bool IsValidGuess(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length != 3) return false;
            foreach (char c in s) if (!char.IsDigit(c)) return false;
            int v = int.Parse(s);
            return v >= 100 && v <= 999;
        }

        // Logic theo yêu cầu: tại mỗi vị trí:
        // nếu đúng chữ số và đúng vị trí -> '+'
        // else nếu chữ số có xuất hiện ở target (bất kỳ vị trí) -> '?'
        // else ' ' (không hiển thị ký tự)
        // NOTE: giáo trình yêu cầu TRẢ PHẢN HỒI cho mọi chữ số trùng, không giới hạn số lần.
        static string GetFeedback(string target, string guess)
        {
            char[] feedback = new char[3];
            for (int i = 0; i < 3; i++)
            {
                if (guess[i] == target[i]) feedback[i] = '+';
                else if (target.IndexOf(guess[i]) >= 0) feedback[i] = '?';
                else feedback[i] = ' ';
            }
            // Loại bỏ khoảng trắng cuối -> chỉ hiển thị + và ?
            return new string(feedback).TrimEnd();
        }
    }
}
