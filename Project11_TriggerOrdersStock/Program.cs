using Project11_TriggerOrdersStock.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Project11_TriggerOrdersStock
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Db11Project20Entities1 db = new Db11Project20Entities1();
            // Veritabanına bağlanma

            Console.WriteLine("----Sipariş Stok Sistemi-----");
            Console.WriteLine();
            Console.WriteLine("1-Ürün Listesi");
            Console.WriteLine("2-Sipariş Listesi");
            Console.WriteLine("3-Kasa Durumu");
            Console.WriteLine("4-Yeni Ürün Satışı");
            Console.WriteLine("5-İşlem Sayıcı");

            Console.WriteLine();
            Console.WriteLine("-----------------------------------------");
            Console.Write("Lütfen İşlem Seçiniz:");

            //işlem seçenekleri
            int islemSecim = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Seçtiğiniz İşlem: " + islemSecim);
            Console.WriteLine();
            Console.WriteLine("-----------------------------------------");
            //işlem seçeneklerine göre işlemler
            Console.WriteLine("Seçtiğiniz İşleme Göre İşlemler Yapılıyor...");
            Console.WriteLine("Lütfen Bekleyiniz...");
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine("İşlemler Yapılıyor...");
            if (islemSecim == 1)
            {
                Console.WriteLine(
                    "Ürün Listesi");
                var urunler = db.TblProducts.ToList();
                foreach (var urun in urunler)
                {
                    Console.WriteLine("Ürün Id: "+urun.ProductId+ " Ürün Adı: " + urun.ProductName + " - Stok: " + urun.ProductStock+ " Ürün Fiyatı: "+urun.ProductPrice);
                }
            }
            Console.WriteLine();
            if (islemSecim == 2)
            {
                Console.WriteLine(
                    "Sipariş Listesi");
                var siparisler = db.TblOrders.ToList();
                foreach (var siparis in siparisler)
                {
                    Console.WriteLine("Sipariş ID: " + siparis.OrderId + " - Ürün Adı: " + siparis.TblProduct.ProductName + " - Birim Fiyat: " + siparis.UnitPrice + " - Miktar: " + siparis.Quantity + " Toplam Fiyat: " +siparis.TotalPrice);
                }
            }
            Console.WriteLine();
            if (islemSecim == 3)
            {
                Console.WriteLine(
                    "Kasa Durumu");
                var kasaDurumu = db.TblCashRegisters.ToList();
                foreach (var kasa in kasaDurumu)
                {
                    Console.WriteLine("Kasa ID: " + kasa.CashRegisterId + " - Toplam Tutar: " + kasa.Balance);
                }
            }
            Console.WriteLine();
            if (islemSecim == 4)
            {
                // Yeni Ürün Satışı
                Console.WriteLine("Yeni Ürün Satışı");
                Console.WriteLine("Lütfen Satış Bilgilerini Giriniz:");
                Console.Write("Müşteri Id: ");
                int musteriId = Convert.ToInt32(Console.ReadLine());
                Console.Write("Müşteri Adını Giriniz: ");
                string musteriAdi = Console.ReadLine();
                Console.Write("Ürün Adı: ");
                string urunAdi = Console.ReadLine();
                Console.Write("Miktar: ");
                int miktar = Convert.ToInt32(Console.ReadLine());
                Console.Write("Ürün Fiyatı: ");
                decimal urunFiyati = Convert.ToDecimal(Console.ReadLine());
                // Toplam fiyat hesaplama
                decimal toplamFiyat = urunFiyati * miktar;
                var urun = db.TblProducts.FirstOrDefault(u => u.ProductName == urunAdi);
                Console.WriteLine("Müşteri Adı: " + musteriAdi + "Ürün Adı: " + urunAdi + " - Miktar: " + miktar + " - Ürün Fiyatı: " + urunFiyati + " - Toplam Tutar: " + toplamFiyat);
                if (urun != null)
                    {
                    if (urun.ProductStock >= miktar)
                    {
                        // Stok kontrolü
                        urun.ProductStock -= miktar;
                        db.SaveChanges();
                        // Sipariş ekleme
                        TblOrder yeniSiparis = new TblOrder
                        {
                            OrderId = musteriId, // Müşteri Id'yi Sipariş Id olarak kullanıyoruz
                            Customer =musteriAdi,
                            ProductId = urun.ProductId,
                            Quantity = miktar,
                            UnitPrice = urunFiyati,
                            TotalPrice = toplamFiyat
                        };
                        db.TblOrders.Add(yeniSiparis);
                        db.SaveChanges();
                        // Kasa güncelleme
                        TblCashRegister kasa = db.TblCashRegisters.FirstOrDefault();
                        if (kasa == null)
                        {
                            kasa = new TblCashRegister { Balance = 0 };
                            db.TblCashRegisters.Add(kasa);
                        }
                        kasa.Balance += urunFiyati * miktar;
                        db.SaveChanges();
                        Console.WriteLine("Ürün satışı başarılı.");
                    }
                    else
                    {
                        Console.WriteLine("Yetersiz stok.");
                    }
                }
                else
                {
                    Console.WriteLine("Ürün bulunamadı.");
                }
            }
            Console.WriteLine();
            if (islemSecim == 5)
            {
                //işlem sayıcı
                Console.WriteLine("İşlem Sayıcı");
                var islemSayici = db.TblProcesses.ToList();
                if (islemSayici.Count == 0)
                {
                    Console.WriteLine("İşlem sayıcı bulunamadı.");
                }
                else
                {
                    foreach (var islem in islemSayici)
                    {
                        Console.WriteLine("İşlem ID: " + islem.ProcessId + " - İşlem Sayısı: " + islem.Process);
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine("İşlemler Tamamlandı.");
            Console.WriteLine("Çıkmak için bir tuşa basın...");
            Console.ReadLine();
        }
    }
}
