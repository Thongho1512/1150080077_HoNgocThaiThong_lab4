using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public class bai3
    {
        private int number;

        public bai3(int number)
        {
            if (number < 0)
                throw new ArgumentException("Incorrect Value");

            this.number = number;
        }

        public string ConvertDecimalToAnother(int bai3 = 2)
        {
            int n = this.number;

            if (bai3 < 2 || bai3 > 16)
                throw new ArgumentException("Invalid bai3");

            // Trường hợp đặc biệt: số 0
            if (n == 0)
                return "";

            List<string> result = new List<string>();

            while (n > 0)
            {
                int value = n % bai3;

                if (value < 10)
                {
                    result.Add(value.ToString());
                }
                else
                {
                    switch (value)
                    {
                        case 10: result.Add("A"); break;
                        case 11: result.Add("B"); break;
                        case 12: result.Add("C"); break;
                        case 13: result.Add("D"); break;
                        case 14: result.Add("E"); break;
                        case 15: result.Add("F"); break;
                    }
                }

                n /= bai3;
            }

            result.Reverse();
            return String.Join("", result.ToArray());
        }
    }
}
