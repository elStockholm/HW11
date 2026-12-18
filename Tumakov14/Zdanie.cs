using System;

namespace HW11
{
    [DeveloperOrganization("Александр Москвин", "Учебная группа 09-621")]
    public class Zdanie
    {
        private static int genNum = 1;
        private static int GenerateNum()
        {
            genNum += 1;
            return genNum;
        }
        public int Num { get; }
        public int Hight { get; set; }
        public int Floors { get; set; }
        public int Kv { get; set; }
        public int Padik { get; set; }
        internal Zdanie(int hight, int floors, int kv)
            : this(hight, floors, kv, 1)
        {
        }

        internal Zdanie(int hight, int floors, int kv, int padik)
        {
            Num = GenerateNum();
            Hight = hight;
            Floors = floors;
            Kv = kv;
            Padik = padik;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Номер здания: {Num}");
            Console.WriteLine($"Высота здания: {Hight}");
            Console.WriteLine($"Количество этажей в здании: {Floors}");
            Console.WriteLine($"Количество квартир в здании: {Kv}");
            Console.WriteLine($"Количество подьездов в здании {Padik}");
        }
        public void GetHightFloor()
        {
            double HightFloor = (double)this.Hight / (double)this.Floors;
            Console.WriteLine($"Высота одного этажа в здании равна {HightFloor:F2}");
        }
        public void GetKvInPadik()
        {
            int KvInPadik = (int)this.Kv / (int)this.Padik;
            Console.WriteLine($"Количество квартир в одном подьезде равно {KvInPadik}");
        }
    }
}
