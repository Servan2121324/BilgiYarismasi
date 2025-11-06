using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Kim_Milyoner_Olmak_İsterr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bilgi Yarışmasına Hoşgeldiniz : ");


            Console.Title = "Kim milyoner Olmak İster";

            string ad, soyad;
            Console.WriteLine("Lütfen Adınızı giriniz : ");
            ad = Convert.ToString(Console.ReadLine());

            Console.WriteLine("Soyadınıızı Giriniz : ");
            soyad = Convert.ToString(Console.ReadLine());

            Console.WriteLine("Enter Tusuna Basınız : ");
            Console.WriteLine("Cevapları Kulanırken Buyuk Harf Kulanınız : ");
            Console.ReadLine();

            int dogru, yanlıs, puan;
            dogru = 0;
            yanlıs = 0;
            puan = 0;

            string soru1;
            Console.WriteLine("Cumhuriyet kaç yılında kurulmuştur: ");
            soru1 = Convert.ToString(Console.ReadLine());
            string cevap1;
            Console.WriteLine(" A-1920\n B-1923\n C-1930\n D-1935");
            cevap1 = Console.ReadLine();



            if (cevap1 == "B")
            {
                dogru = dogru + 1;
                puan = puan + 100;
                Console.WriteLine("dogru cevap enter tuşuna basınız : ");
                Console.ReadLine();
            }
            else
            {
                yanlıs = yanlıs + 1;
                puan = puan - 100;
                Console.WriteLine("yanlış cevap enter tusuna basınıız : ");
                Console.ReadLine();
            }
            string soru2;
            Console.WriteLine("Dünyaanın en iyisi kimdir ? ");
            soru2 = Convert.ToString(Console.ReadLine());

            string cevap2;
            Console.WriteLine("(\"A/Ronaldo , B/Messi , C/Baba Ronaldo , D/Maradona , E/Neymar \")");
     
            cevap2 = Console.ReadLine();


            if (cevap2 == "B")
            {

                dogru = dogru + 1;
                puan += 200;
                Console.WriteLine("dogru cewap enter tusuna basınızı : ");
                Console.ReadLine();
            }
            else
            {
                yanlıs = yanlıs + 1;
                puan = puan - 200;
                Console.WriteLine("Yanlıs cewap enter tusuna baınız : ");
                Console.ReadLine();
            }
            string soru3;
            Console.WriteLine(("Miyke Tyson mı Kazanır Paul mu ? "));
            soru3 = Convert.ToString(Console.ReadLine());

            string cevap3;
            Console.WriteLine(("A/Miyke , B/Paul , C/Dövüş başlamaz , D/Yarıda Kalır , E/Paul Olur "));
            cevap3 = Console.ReadLine();



            if (cevap3 == "A")
            {
                dogru = dogru + 1;
                puan = puan + 500;
                Console.WriteLine("tebrikler dogru cevap verdiniz : ");
                Console.ReadLine();

            }
            else
            {
                yanlıs = yanlıs + 1;
                puan = puan - 500;
                Console.WriteLine("yanlış cewap ");
                Console.ReadLine();

            }

            string soru4;
            Console.WriteLine("En devdiğiniz Yazar ? ");
            soru4 = Convert.ToString(Console.ReadLine());

            string cevap4;
            Console.WriteLine(("A/Halil Sezai , B/Jose Saramago , C/John Stenbieck , D/George Orwell , E/Sezai Karakoç "));
            cevap4 = Console.ReadLine();

            if (cevap4 == "C")
            {
                dogru = dogru + 1;
                puan = puan + 500;
                Console.WriteLine("tebrikler dogru cewap : ");
                Console.ReadLine();

            }
            else
            {

                yanlıs = yanlıs + 1;
                puan = puan - 500;
                Console.WriteLine("malesef Yanlış Cewap : ");
                Console.ReadLine();

            }
            string soru5;
            Console.WriteLine("Hangi Yazılım Sektorundesınız? ");
            soru5 = Convert.ToString(Console.ReadLine());
            string cevap5;
            Console.WriteLine(("A/Game Developer , B/Fronted Developer , C/Bacekend Developer , D/Scber System , E/Web Developer "));
            cevap5 = Console.ReadLine();
            if (cevap5 == "D")
            {
                dogru = dogru + 1;
                puan = puan + 500;
                Console.WriteLine("dogru cewap Tebrikler : ");
                Console.ReadLine();
            }
            else
            {
                yanlıs = yanlıs + 1;
                puan = puan - 500;
                Console.WriteLine("Mallesef Yeanlış Cewap  : ");
                Console.ReadLine();
            }
            string soru6;
            Console.WriteLine("Ne zaman mutlu olucaz ? ");
            soru6 = Convert.ToString(Console.ReadLine());
            string cevap6;
            Console.WriteLine("A/elbet bir gün , B/Çocuken mutluyduk , C/Ailen ve Kmertaş İle  , D/Hiç bir zaman , E/Su an mutluyuz ");
            cevap6 = Console.ReadLine();
            if (cevap6 == "C")
            {
                dogru = dogru + 1;
                puan = puan + 500;
                Console.WriteLine("Tebrikler dogru cewap ");
                Console.ReadLine();
            }
            else
            {
                yanlıs = yanlıs + 1;
                puan = puan - 500;
                Console.WriteLine("Mallesef yanlış cewap ");
                Console.ReadLine();
            }
            Console.WriteLine("ad : " + ad);
            Console.WriteLine("soyad : " + soyad);
            Console.WriteLine("Dogru : " + dogru);
            Console.WriteLine("yanlıs :  " + yanlıs);
            Console.WriteLine("kazandıgınız puan  : " + puan);
            Console.WriteLine("Oyun Bitti : " + "tesekurleer");
            Console.ReadLine();
        }
    }
}
