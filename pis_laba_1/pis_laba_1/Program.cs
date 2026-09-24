using System.Data;
using System.Diagnostics.Tracing;
using System.IO;
using System.Security.Cryptography;
namespace pis_laba_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string path = "C:\\Users\\Book\\source\\repos\\-\\git_for_l1\\pis_laba_1\\pis_laba_1\\file.txt";

            DateFiles dateFiles = new DateFiles();
            FileParse fileParse = new FileParse(dateFiles);
            UI ui = new UI(dateFiles);

<<<<<<< Updated upstream
                for (int i = 0; i < filesForDel.Count; i++)
                {
                    allFile.Remove(filesForDel[i]);
                }

            }

            int quatityNumbersAmong0(int[] numbers)
            {
                int counterNumbersAmong0 = 0;
                for(int i = 1; i < numbers.Length - 1; i++)
                {
                    if (numbers[i - 1] == 0 && numbers[i + 1] == 0)
                        counterNumbersAmong0++;
                }
                return counterNumbersAmong0;
            }

            void afterCase()
            {
                Console.WriteLine();
                Console.WriteLine("чтобы перейти в основное меню нажмите Enter..");
                Console.ReadLine();
                Console.Clear();
            }

            while (true)
            {
                Console.WriteLine("Выберите номер действия из списка");
                Console.WriteLine("__________________________________");
                Console.WriteLine();
                Console.WriteLine("1. Посмотреть список файлов");
                Console.WriteLine("2. Удалить файлы за период");
                Console.WriteLine("3. Завершение программы");
            WrongChose: string chose = Console.ReadLine();
                int choseUser;
                if (int.TryParse(chose, out int riteChose))
                {
                    if (riteChose < 1 || riteChose > 3)
                    {
                        Console.WriteLine("такого номера нет в списке, попробуйте еще раз");
                        Console.WriteLine();
                        goto WrongChose;
                    }
                    choseUser = riteChose;
                }
                else
                {
                    Console.WriteLine("такого номера нет в списке, попробуйте еще раз");
                    Console.WriteLine();
                    goto WrongChose;
                }
                Console.Clear();
                
                switch (choseUser)
                {
                    case 1:
                        for (int i = 0; i < allMyFile.Count; i++)
                            Console.WriteLine($"{i + 1}. {allMyFile[i].fileName} {allMyFile[i].sizeFile} {allMyFile[i].timeCreatedFile}");
                        afterCase();
                        break;

                    case 2:
                        Console.WriteLine("Выберите две даты (начало и конец периода)");
                        for (int i = 0; i < allMyFile.Count; i++)
                            Console.WriteLine($"{i+1}. {allMyFile[i].timeCreatedFile}");
                        Console.Write("Дата начала периода: ");
                    WrongChoseFrom: string choseFrom = Console.ReadLine();
                        if (int.TryParse(choseFrom, out int choseFromUser))
                        {
                            if (choseFromUser < 1 || choseFromUser > allMyFile.Count + 1)
                            {
                                Console.WriteLine("такого номера нет в списке, попробуйте еще раз");
                                Console.WriteLine();
                                goto WrongChoseFrom;
                            }
                        }
                        else
                        {
                            Console.WriteLine("такого номера нет в списке, попробуйте еще раз");
                            Console.WriteLine();
                            goto WrongChoseFrom;
                        }
                        Console.Write("Дата конца периода: ");
                    WrongChoseTo: string choseTo = Console.ReadLine();
                        if (int.TryParse(choseTo, out int choseToUser))
                        {
                            if (choseToUser < 1 || choseToUser > allMyFile.Count + 1)
                            {
                                Console.WriteLine("такого номера нет в списке");
                                Console.WriteLine();
                                goto WrongChoseTo;
                            }
                        }
                        else
                        {
                            Console.WriteLine("такого номера нет в списке, попробуйте еще раз");
                            Console.WriteLine();
                            goto WrongChoseTo;
                        }
                        DateTime dataFrome = allMyFile[choseFromUser - 1].timeCreatedFile;
                        DateTime dataTo = allMyFile[choseToUser - 1].timeCreatedFile;
                        f(allMyFile, dataFrome, dataTo);
                        Console.WriteLine($"Файлы за период от {dataFrome} до {dataTo} удалены");
                        afterCase();
                        break;
                    case 3:
                        return;
                }
            }
=======
            fileParse.parsingOfFile(path);
            ui.rendring();
>>>>>>> Stashed changes
        }

    }
}


