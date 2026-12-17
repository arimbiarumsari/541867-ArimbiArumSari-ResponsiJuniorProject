using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace responsi_junpro
{
    public abstract class Developer //abstraksi
    {
        private string nama_dev; //enkapsulasi
        public string Nama { get { return nama_dev; } set { nama_dev = value; } }

        public int Fitur { get; set; }
        public int Bug { get; set; }

        public abstract int HitungSkor();
        public abstract int HitungGaji();
    }

    public class Fulltime : Developer //inheritance
    {
        public override int HitungSkor() //polymorphism
        {
            return 10 * Fitur - 5 * Bug;
        }
        
        public override int HitungGaji() //polymorphism
        {
            int Skor = HitungSkor();
            return 5000000 + Skor * 20000;
        }
    }

    public class Freelance : Developer //inheritance
    {
        public override int HitungSkor() //polymorphism
        {
            return 100 * (1 - ((2 * Bug) / (3 * Fitur)));
        }
        public override int HitungGaji() //polymorphism
        {
           int Skor = HitungSkor();
            if (Skor >= 80) return 500000 * Skor;
            if (Skor < 50) return 250000 * Skor;
            else return 400000 * Skor;
        }
    }
}
