using System;

namespace HW11
{
    [DeveloperInfo("Александр Москвин", DevelopmentDate = "11.12.2026")]
    public class RationalNumber
    {
        private readonly int numerator;
        private readonly int denominator;

        public RationalNumber(int numerator, int denominator)
            : this((long)numerator, denominator)
        {
        }

        private RationalNumber(long numerator, long denominator)
        {
            if (denominator == 0)
            {
                throw new DivideByZeroException("Знаменатель не может быть нулём.");
            }

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            long divisor = FindGcd(Math.Abs(numerator), denominator);
            this.numerator = checked((int)(numerator / divisor));
            this.denominator = checked((int)(denominator / divisor));
        }

        private static long FindGcd(long first, long second)
        {
            while (second != 0)
            {
                long remainder = first % second;
                first = second;
                second = remainder;
            }

            return first;
        }

        private static int Compare(RationalNumber first, RationalNumber second)
        {
            long left = (long)first.numerator * second.denominator;
            long right = (long)second.numerator * first.denominator;
            return left.CompareTo(right);
        }

        public static bool operator ==(RationalNumber first, RationalNumber second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (ReferenceEquals(first, null) || ReferenceEquals(second, null))
            {
                return false;
            }

            return first.numerator == second.numerator &&
                   first.denominator == second.denominator;
        }

        public static bool operator !=(RationalNumber first, RationalNumber second)
        {
            return !(first == second);
        }

        public override bool Equals(object obj)
        {
            return this == (obj as RationalNumber);
        }

        public override int GetHashCode()
        {
            return numerator.GetHashCode() ^ denominator.GetHashCode();
        }

        public static bool operator <(RationalNumber first, RationalNumber second)
        {
            return Compare(first, second) < 0;
        }

        public static bool operator >(RationalNumber first, RationalNumber second)
        {
            return Compare(first, second) > 0;
        }

        public static bool operator <=(RationalNumber first, RationalNumber second)
        {
            return Compare(first, second) <= 0;
        }

        public static bool operator >=(RationalNumber first, RationalNumber second)
        {
            return Compare(first, second) >= 0;
        }

        public static RationalNumber operator +(RationalNumber first, RationalNumber second)
        {
            long numerator = (long)first.numerator * second.denominator +
                             (long)second.numerator * first.denominator;
            long denominator = (long)first.denominator * second.denominator;
            return new RationalNumber(numerator, denominator);
        }

        public static RationalNumber operator -(RationalNumber first, RationalNumber second)
        {
            long numerator = (long)first.numerator * second.denominator -
                             (long)second.numerator * first.denominator;
            long denominator = (long)first.denominator * second.denominator;
            return new RationalNumber(numerator, denominator);
        }

        public static RationalNumber operator *(RationalNumber first, RationalNumber second)
        {
            return new RationalNumber((long)first.numerator * second.numerator,
                                      (long)first.denominator * second.denominator);
        }

        public static RationalNumber operator /(RationalNumber first, RationalNumber second)
        {
            return new RationalNumber((long)first.numerator * second.denominator,
                                      (long)first.denominator * second.numerator);
        }

        public static RationalNumber operator %(RationalNumber first, RationalNumber second)
        {
            // Приводим дроби к общему знаменателю и берём остаток числителей.
            long left = (long)first.numerator * second.denominator;
            long right = (long)second.numerator * first.denominator;
            return new RationalNumber(left % right, (long)first.denominator * second.denominator);
        }

        public static RationalNumber operator ++(RationalNumber number)
        {
            return number + 1;
        }

        public static RationalNumber operator --(RationalNumber number)
        {
            return number - 1;
        }

        public static implicit operator RationalNumber(int value)
        {
            return new RationalNumber(value, 1);
        }

        public static explicit operator int(RationalNumber number)
        {
            return number.numerator / number.denominator;
        }

        public static explicit operator float(RationalNumber number)
        {
            return (float)number.numerator / number.denominator;
        }

        public static explicit operator RationalNumber(float value)
        {
            // При переводе float округляем до шести знаков после запятой.
            const int scale = 1000000;
            long numerator = checked((long)Math.Round((double)value * scale));
            return new RationalNumber(numerator, (long)scale);
        }

        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }
    }
}
