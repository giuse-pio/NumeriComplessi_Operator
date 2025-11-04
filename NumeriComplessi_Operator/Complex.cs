using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumeriComplessi_Operator
{
    internal class Complex
    {
        public double R { get; set; }
        public double I { get; set; }


        public Complex() { }
        public Complex(double r, double i)
        {
            R = r;
            I = i;
        }


        public static Complex Parse(string s)
        {
            s = s.Replace(" ", "").ToLower();

            double r = 0, i = 0;

            // Numero con una parte immaginaria
            if (s.EndsWith("i"))
            {
                string imagPart = s.Substring(0, s.Length - 1);
                if (imagPart == "" || imagPart == "+")
                    i = 1;
                else if (imagPart == "-")
                    i = -1;
                else
                {
                    int plus = imagPart.LastIndexOf('+');
                    int minus = imagPart.LastIndexOf('-');
                    int split = Math.Max(plus, minus);

                    if (split > 0)
                    {
                        string realStr = imagPart.Substring(0, split);
                        string imagStr = imagPart.Substring(split);
                        double.TryParse(realStr, out r);
                        double.TryParse(imagStr, out i);
                    }
                    else
                    {
                        double.TryParse(imagPart, out i);
                    }
                }
            }
            else
            {
                double.TryParse(s, out r);
            }

            var complesso = new Complex();
            complesso.I = i;
            complesso.R = r;
            return complesso;
        }



        public static Complex operator +(Complex Complesso, Complex AltroComplesso)
        {

            return new Complex(Complesso.R + AltroComplesso.R, Complesso.I + AltroComplesso.I);

        }

        public static Complex operator +(Complex Complesso, double AltroComplesso)
        {
            return new Complex(Complesso.R + AltroComplesso, Complesso.I);
        }


        public static Complex operator -(Complex Complesso, Complex ALtroComplesso)
        {

            return new Complex(Complesso.R - ALtroComplesso.R, Complesso.I - ALtroComplesso.I);

        }



        public static Complex operator -(Complex Complesso, double AltroComplesso)
        {
            return new Complex(Complesso.R - AltroComplesso, Complesso.I);
        }

        public static Complex operator *(Complex Complesso, Complex AltroComplesso)
        {


            return new Complex((Complesso.R * AltroComplesso.R) - (Complesso.I * AltroComplesso.I),
                (Complesso.R * AltroComplesso.I) + (Complesso.I * AltroComplesso.R));
        }

        public static Complex operator *(Complex Complesso, double AltroComplesso)
        {
            return new Complex(Complesso.R * AltroComplesso, Complesso.I * AltroComplesso);
        }


        public static Complex operator /(Complex Complesso, Complex AltroComplesso)
        {

            return new Complex((Complesso.R * AltroComplesso.R) + (Complesso.I * AltroComplesso.I) /
                               ((AltroComplesso.R * AltroComplesso.R) + (AltroComplesso.I * AltroComplesso.I)),
                               (Complesso.I * AltroComplesso.R) - (Complesso.R * AltroComplesso.I) /
                               ((AltroComplesso.R * AltroComplesso.R) + (AltroComplesso.I * AltroComplesso.I)));
        }

        public static Complex operator /(Complex Complesso, double AltroComplesso)
        {
            if (AltroComplesso == 0)
                throw new DivideByZeroException("Impossibile dividere per zero.");

            return new Complex(Complesso.R / AltroComplesso, Complesso.I / AltroComplesso);
        }
    }
}
