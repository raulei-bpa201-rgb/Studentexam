using System.Drawing;

namespace _6noyabr
{
    internal class Program
    {
        public static  void sert()
        {
            Console.WriteLine("1. Tələbə əlavə et");
            Console.WriteLine("2. Tələbəyə imtahan əlavə et");
            Console.WriteLine("3. Tələbənin bir imtahan balına bax");
            Console.WriteLine("4. Tələbənin bütün imtahanlarını göstər");
            Console.WriteLine("5.Tələbənin imtahan ortalamasını göstər");
            Console.WriteLine("6.Tələbədən imtahan sil");
            Console.WriteLine("0.Proqramı bitir");
        }
        static void Main(string[] args)
        {   
            List<Student> S_list = new List<Student>();
            int programfinisher=10;
            while (programfinisher != 0)
            {
                sert();
                programfinisher = int.Parse(Console.ReadLine());

                int nomre;
                switch (programfinisher)
                {
                    case 0:
                        break;
                    case 1:
                        Student student = new Student();
                        Console.WriteLine("enter full name");
                        student.FullName = Console.ReadLine();
                        S_list.Add(student);
                        break;
                    case 2:
                        Console.WriteLine("enter full name");
                        string name = Console.ReadLine();
                        foreach (var telebe in S_list)
                        {
                            if (telebe.FullName == name)
                            {
                                Console.WriteLine("enter NO");
                                telebe.No = int.Parse(Console.ReadLine());
                                Console.WriteLine("enter exam:");
                                string ders = Console.ReadLine();
                                Console.WriteLine("enter point");
                                decimal pooint = decimal.Parse(Console.ReadLine());
                                telebe.AddExam(ders,pooint);
                                break;
                            }
                        }
                        break;
                    case 3:
                        Console.WriteLine("enter NO");
                        nomre = int.Parse(Console.ReadLine());
                        foreach (var telebe in S_list)
                        {
                            if (telebe.No == nomre)
                            {
                                Console.WriteLine("enter exam:");
                                string exam = Console.ReadLine();
                                Console.WriteLine(telebe.GetExamResult(exam));
                                break;
                            }
                        }
                        break;
                    case 4:
                        Console.WriteLine("enter NO");
                        nomre = int.Parse(Console.ReadLine());
                        foreach (var telebe in S_list)
                        {
                            if (telebe.No == nomre)
                            {
                                foreach (var fenn in telebe.dictionary)
                                {
                                    Console.WriteLine($"{fenn.Key}:{fenn.Value}");
                                }
                                break;
                            }
                        }
                        break;
                    case 5:
                        Console.WriteLine("enter NO");
                        nomre = int.Parse(Console.ReadLine());
                        foreach (var telebe in S_list)
                        {
                            if (telebe.No == nomre)
                            {
                                Console.WriteLine(telebe.GetExamAvg());
                                break;
                            }
                        }
                        break;
                    case 6:
                        Console.WriteLine("enter NO");
                        nomre = int.Parse(Console.ReadLine());
                        foreach (var telebe in S_list)
                        {
                            if (telebe.No == nomre)
                            {
                                Console.WriteLine("enter exam:");
                                string imtahan = Console.ReadLine();
                                telebe.Exams.Remove(imtahan);
                                telebe.dictionary.Remove(imtahan);
                                break;
                            }
                        }
                        break;
                    default:
                        Console.WriteLine("please enter some number between 0-6");
                        break;
                }
        }   }   
    }
}
