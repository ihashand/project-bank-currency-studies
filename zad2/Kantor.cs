namespace zad2
{
    public partial class Bank
    {
        public class Kantor
        {
            private int euroCurrency;
            private int dolarCurrency;
            private int funtCurrency;

            public Kantor()
            {
                euroCurrency = 2;
                dolarCurrency = 3;
                funtCurrency = 4;
            }

            virtual public int getEuro()
            {
                return euroCurrency;
            }

            virtual public int getDolar()
            {
                return dolarCurrency;
            }

            virtual public int getFunt()
            {
                return funtCurrency;
            }
        }
    }
}
