using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace SkorOyunu
{
    class Program
    {
        static int genislik = 40;
        static int yukseklik = 20;
        static int oyuncuX = 20;
        static int oyuncuY = 18;
        static int skor = 0;
        static int hedefSkor = 10;
        static bool oyunDevamEdiyor = true;
        static string logDosyasi = "kayıtlar.txt";

        static List<Obje> objeler = new List<Obje>();
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            try { Console.SetWindowSize(genislik + 1, yukseklik + 2); } catch { }
            
            File.WriteAllText(logDosyasi, "--- OYUN BASLADI ---\n");

            while (oyunDevamEdiyor)
            {
                GirisKontrol();
                Guncelle();
                Ciz();
                
                if (skor >= hedefSkor)
                {
                    OyunBitir("Hedef skora ulasildi!");
                }

                Thread.Sleep(100);
            }

            Console.SetCursorPosition(0, yukseklik + 1);
            Console.WriteLine("Oyun Bitti! Cikmak icin bir tusa basin.");
            Console.ReadKey();
        }

        static void GirisKontrol()
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                int eskiX = oyuncuX;

                if (key == ConsoleKey.LeftArrow && oyuncuX > 0) oyuncuX--;
                if (key == ConsoleKey.RightArrow && oyuncuX < genislik - 1) oyuncuX++;

                LogYaz("INPUT → key=" + key + " playerX=" + oyuncuX + " playerY=" + oyuncuY);
                
                if (eskiX != oyuncuX)
                {
                    LogYaz("MOVE → playerMoved fromX=" + eskiX + " toX=" + oyuncuX);
                }
            }
        }

        static void Guncelle()
        {
            if (rnd.Next(0, 10) < 2)
            {
                int x = rnd.Next(0, genislik);
                objeler.Add(new Obje(x, 0));
                LogYaz("UPDATE → itemSpawned x=" + x + " y=0");
            }

            for (int i = 0; i < objeler.Count; i++)
            {
                objeler[i].Y++;
                LogYaz("OBJECT_MOVE → id=" + i + " x=" + objeler[i].X + " y=" + objeler[i].Y);

                LogYaz("CHECK_COLLISION → objX=" + objeler[i].X + " objY=" + objeler[i].Y + " playerX=" + oyuncuX + " playerY=" + oyuncuY);
                
                if (objeler[i].Y == oyuncuY && objeler[i].X == oyuncuX)
                {
                    skor++;
                    LogYaz("COLLISION → score=" + skor);
                    objeler.RemoveAt(i);
                    i--;
                }
                else if (objeler[i].Y >= yukseklik)
                {
                    objeler.RemoveAt(i);
                    i--;
                }
            }
        }

        static void Ciz()
        {
            Console.Clear();
            Console.SetCursorPosition(oyuncuX, oyuncuY);
            Console.Write("@");

            foreach (var obj in objeler)
            {
                if (obj.Y < yukseklik)
                {
                    Console.SetCursorPosition(obj.X, obj.Y);
                    Console.Write("*");
                }
            }

            Console.SetCursorPosition(0, yukseklik);
            Console.Write("Skor: " + skor + " / " + hedefSkor);
        }

        static void LogYaz(string mesaj)
        {
            try
            {
                using (StreamWriter sw = File.AppendText(logDosyasi))
                {
                    sw.WriteLine(mesaj);
                }
            }
            catch { }
        }

        static void OyunBitir(string sebep)
        {
            oyunDevamEdiyor = false;
            LogYaz("GAME_OVER → reason='" + sebep + "' finalScore=" + skor);
        }
    }

    class Obje
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Obje(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}