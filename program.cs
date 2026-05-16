using System;

namespace TugasBank
{
    class Program
    {
        static void Main(string[] args)
        {
            BankRekening akunSaya = new BankRekening(500000);

            int pilihan;

            do
            {
                Console.Clear();

                Console.WriteLine("RAYYAN INTERNATIONAL BANK ECONOMY");
                Console.WriteLine("|||||||||||||||||||||||||||||||||");
                Console.WriteLine($"Saldo Saat Ini: Rp{akunSaya.Saldo:N0}");
                Console.WriteLine("1 Setor Uang");
                Console.WriteLine("2 Tarik Tunai");
                Console.WriteLine("3 Simulasi Keamanan");
                Console.WriteLine("4 Keluar");

                Console.Write("Pilih Menu: ");
                pilihan = Convert.ToInt32(Console.ReadLine());

                switch (pilihan)
                {
                    case 1:
                        Console.Write("Jumlah setor: ");
                        int setor = Convert.ToInt32(Console.ReadLine());
                        akunSaya.Setor(setor);
                        break;

                    case 2:
                        Console.Write("Jumlah tarik: ");
                        int tarik = Convert.ToInt32(Console.ReadLine());
                        akunSaya.TarikTunai(tarik);
                        break;

    case 3:

    Console.WriteLine("||| SIMULASI KEAMANAN SISTEM ||| By : Rayyan Internet Police");
    Console.WriteLine("Masukkan data pengujian");

    int saldoAwal = akunSaya.Saldo;

    Console.Write("Input uji setor (contoh: -100000): ");
    int ujiSetor = Convert.ToInt32(Console.ReadLine());

    Console.Write("Input uji tarik (contoh: 1000000): ");
    int ujiTarik = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("\nHasil Pengujian\n");

    Console.WriteLine($"Saldo awal: Rp{saldoAwal:N0}");

    akunSaya.Setor(ujiSetor);
    Console.WriteLine($"Saldo setelah setor test: Rp{akunSaya.Saldo:N0}");

    akunSaya.TarikTunai(ujiTarik);
    Console.WriteLine($"Saldo setelah tarik test: Rp{akunSaya.Saldo:N0}");

    if (akunSaya.Saldo == saldoAwal)
    {
        Console.WriteLine("\nHASIL: SISTEM AMAN (tidak ada perubahan ilegal)");
    }
    else
    {
        Console.WriteLine("\nHASIL: TERJADI PERUBAHAN SALDO");
    }

    break;
    

                    case 4:
                        Console.WriteLine("Selesai");
                        break;

                    default:
                        Console.WriteLine("Menu tidak valid");
                        break;
                }

                Console.ReadKey();

            } while (pilihan != 4);
        }
    }
}