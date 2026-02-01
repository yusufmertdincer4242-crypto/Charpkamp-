using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double Değişken
            //double number = 4.42;
            //Console.WriteLine(number);


            //double elmaFiyat, portakalFiyat, çilekFiyat, domatesFiyat, patatesFiyat;
            //elmaFiyat = 14.83;
            //portakalFiyat = 28.50;
            //çilekFiyat = 16.24;
            //domatesFiyat = 33;
            //patatesFiyat = 42.42;

            //Console.WriteLine("------------------------------------------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("***** Manav Fiyat Listesi *****");
            //Console.WriteLine();
            //Console.WriteLine("------------------------------------------------------------------------");
            //Console.WriteLine("----Elma Birim Fiyatı: "+elmaFiyat+" TL");
            //Console.WriteLine("----Portakal Birim Fiyatı: "+portakalFiyat+" TL");
            //Console.WriteLine("----Çilek Birim Fiyatı: "+çilekFiyat+" TL");
            //Console.WriteLine("----Domates Birim Fiyatı: "+domatesFiyat+" TL");
            //Console.WriteLine("----Patates Birim Fiyatı: "+patatesFiyat+" TL");
            //Console.WriteLine();

            //double elmaGram, portakalGram, çilekGram, domatesGram, patatesGram;
            //elmaGram = 1.245;
            //portakalGram = 2.650;
            //çilekGram = 0.750;
            //domatesGram = 4.859;
            //patatesGram = 3.745;

            //double topElmaGR,topPortakalGR,topÇilekGR,topDomatesGR,topPatatesGR;
            //topElmaGR = elmaGram * elmaFiyat;
            //topPortakalGR = portakalGram * portakalFiyat;
            //topÇilekGR = çilekGram * çilekFiyat;
            //topDomatesGR = domatesGram * domatesFiyat;
            //topPatatesGR = patatesGram * patatesFiyat;


            //Console.WriteLine("------------------------------------------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("***** Müşteri Fişi *****");
            //Console.WriteLine();
            //Console.WriteLine("------------------------------------------------------------------------");
            //Console.WriteLine("Alınan Ürün: ELMA    Gramaj: " + elmaGram + " Gram" +  "    Ürünün Toplam Fiyatı: " + topElmaGR+" TL");
            //Console.WriteLine("Alınan Ürün: PORTAKAL    Gramaj: " + portakalGram + " Gram" + "    Ürünün Toplam Fiyatı: " + topPortakalGR+" TL");
            //Console.WriteLine("Alınan Ürün: ÇİLEK    Gramaj: " + çilekGram + " Gram" + "    Ürünün Toplam Fiyatı: " + topÇilekGR+" TL");
            //Console.WriteLine("Alınan Ürün: DOMATES    Gramaj: " + domatesGram + " Gram" + "    Ürünün Toplam Fiyatı: " + topDomatesGR+" TL");
            //Console.WriteLine("Alınan Ürün: PATATES    Gramaj: " + patatesGram + " Gram" + "    Ürünün Toplam Fiyatı: " + topPatatesGR+" TL");
            //Console.WriteLine();

            //double Toplamtutar;
            //Toplamtutar = topDomatesGR + topElmaGR + topPatatesGR + topPortakalGR + topÇilekGR;

            //Console.WriteLine("Toplam Ödenecek Tutar: "+Toplamtutar+" TL") ;


            #endregion

            #region Char Değişkeni

            //char sembol;
            //sembol = 'a';
            //Console.WriteLine(sembol);

            #endregion

            #region Klavyeden Veri Girişleri String Değişkenler
            //string yolcuisim, yolcusoyisim;
            //Console.Write("Yolcu Adı: ");
            //yolcuisim = Console.ReadLine();

            //Console.Write("Yolcu Soy İsim: ");
            //yolcusoyisim = Console.ReadLine();

            //Console.WriteLine(yolcuisim + " " + yolcusoyisim);


            #endregion

            #region Klavyeden Tam Sayı Girişleri ve Dönüşümler
            //Console.WriteLine("-------------------------------------------------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("***** Yaş Ölçme Sistemi *****");
            //Console.WriteLine();
            //Console.WriteLine("-------------------------------------------------------------------------------");

            //int şimdikiTarih, doğumTarihi;

            //Console.Write("Lütfen doğum yılınızı yazınız: ");
            //doğumTarihi = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen şuanki yılı yazınız: ");
            //şimdikiTarih = int.Parse(Console.ReadLine());



            //int yaş;
            //yaş = şimdikiTarih - doğumTarihi;

            //Console.WriteLine();
            //Console.WriteLine("Yaşınız: "+yaş);

            //int doğumAyı, şimdikiAy;
            //Console.Write("Lütfen doğduğunuz ayın sırasını yazınız: ");
            //doğumAyı = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen şuan bulunduğunuz ayın sırasını yazınız: ");
            //şimdikiAy=int.Parse(Console.ReadLine());    

            //int ayFarkı;
            //ayFarkı = şimdikiAy - doğumAyı;
            //Console.WriteLine(yaş + " yaşınıza girmenize" + ayFarkı + " ay var.");






            #endregion

            #region Klavyeden ondalıklı sayı girişleri

            //double sınav11, sınav12, sınav21, sınav22, ort1, ort2, genelOrtalama;
            //Console.Write("Lütfen Öğrencinin 1. Dönem 1. Yazılı Notunu Giriniz: ");
            //sınav11=double.Parse(Console.ReadLine());

            //Console.Write("Lütfen Öğrencinin 1. Dönem 2. Yazılı Notunu Giriniz: ");
            //sınav12 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen Öğrencinin 2. Dönem 1. Yazılı Notunu Giriniz: ");
            //sınav21 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen Öğrencinin 2. Dönem 2. Yazılı Notunu Giriniz: ");
            //sınav22 = double.Parse(Console.ReadLine());

            //ort1 = (sınav11 + sınav12) / 2;
            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------------------------");
            //Console.WriteLine();
            //Console.WriteLine("Öğrencinin 1. Dönem Ortalaması: " + ort1);
            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------------------------");
            //Console.WriteLine();


            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------------------------");
            //Console.WriteLine();
            //ort2 = (sınav21 + sınav22) / 2;
            //Console.WriteLine("Öğrencinin 2. Dönem Ortalaması: " + ort2);
            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------------------------");
            //Console.WriteLine();




            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------------------------");
            //Console.WriteLine();
            //genelOrtalama = (ort1 + ort2) / 2;
            //Console.WriteLine("Öğrencinin Not Ortalaması: " + genelOrtalama);
            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------------------------");
            //Console.WriteLine();




            #endregion

            #region Klavyeden karakter girişleri
            //char cinsiyet;
            //Console.Write("Lütfen Cinsiyetinizi Yazın: (E/K) ");
            //cinsiyet=char.Parse(Console.ReadLine());

            //Console.WriteLine("Seçtiğiniz Cinsiyet :" + cinsiyet);


            #endregion

            Console.Read();
        }
    }
}
