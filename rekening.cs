using System;

namespace TugasBank
{
    public class BankRekening
    {
        private int _saldo;

        public int Saldo
        {
            get { return _saldo; }
        }

        public BankRekening(int saldoAwal)
        {
            if (saldoAwal < 0)
                _saldo = 0;
            else
                _saldo = saldoAwal;
        }

        public void Setor(int jumlah)
        {
            if (jumlah > 0)
            {
                _saldo += jumlah;
                Console.WriteLine($"Setoran berhasil: Rp{jumlah:N0}");
            }
            else
            {
                Console.WriteLine("Transaksi gagal: jumlah tidak valid");
            }
        }

        public void TarikTunai(int jumlah)
        {
            if (jumlah <= 0)
            {
                Console.WriteLine("Transaksi gagal: jumlah tidak valid");
            }
            else if (jumlah > _saldo)
            {
                Console.WriteLine("Transaksi gagal: saldo tidak cukup");
            }
            else
            {
                _saldo -= jumlah;
                Console.WriteLine($"Penarikan berhasil: Rp{jumlah:N0}");
            }
        }
    }
}