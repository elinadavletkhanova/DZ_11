using tumakov_13.Attributes;

namespace tumakov_13.Classes
{
    [DeveloperInfo("Евгений Евгеньевич", "2026-12-22")]
    [DeveloperInfo("Яна", "2026-12-25")]
    public class Rational
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new DivideByZeroException("Знаменатель не может быть равным нулю");
            }

            var gcd = GCD(Math.Abs(numerator), Math.Abs(denominator));
            Numerator = numerator / gcd;
            Denominator = denominator / gcd;
        }

        /// <summary>
        /// Вычисляет НОД двух целых чисел для будущего сокращения дробей
        /// </summary>
        /// <param name="numerator">Первое число/числитель</param>
        /// <param name="denominator">Второе число/знаменатель</param>
        /// <returns>НОД чисел</returns>
        public static int GCD(int numerator, int denominator)
        {
            while (denominator != 0)
            {
                var temp = denominator;
                denominator = numerator % denominator;
                numerator = temp;
            }

            return numerator;
        }

        /// <summary>
        /// Определяет, равны ли две рациональные дроби
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Возвращает true, если дроби равны, иначе false</returns>
        public static bool operator ==(Rational left, Rational right)
        {
            if (left is null)
            {
                return right is null;
            }

            return left.Equals(right);
        }

        /// <summary>
        /// Определяет, не равны ли две рациональные дроби
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Возвращает true, если дроби не равны, иначе false</returns>
        public static bool operator !=(Rational left, Rational right)
            => !(left == right);

        /// <summary>
        /// Определяет, меньше ли первая дробь второй дроби
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Возвращает true, если первая дробь меньше второй, иначе false</returns>
        public static bool operator <(Rational left, Rational right)
            => left.Numerator * right.Denominator < right.Numerator * left.Denominator;

        /// <summary>
        /// Определяет, больше ли первая дробь второй дроби
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Возвращает true, если первая дробь больше второй, иначе false</returns>
        public static bool operator >(Rational left, Rational right)
            => left.Numerator * right.Denominator > right.Numerator * left.Denominator;

        /// <summary>
        /// Определяет, меньше или равна первая дробь, чем вторая дробь
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Возвращает true, если первая дробь меньше или равна второй, иначе false</returns>
        public static bool operator <=(Rational left, Rational right)
            => left < right || left == right;

        /// <summary>
        /// Определяет, больше или равна первая дробь, чем вторая дробь
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Возвращает true, если первая дробь больше или равна второй, иначе false</returns>
        public static bool operator >=(Rational left, Rational right)
            => left > right || left == right;

        /// <summary>
        /// Складывает две рациональные дроби
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Новая рациональная дробь, являющаяся суммой двух изначальных дробей</returns>
        public static Rational operator +(Rational left, Rational right)
            => new Rational(left.Numerator * right.Denominator + right.Numerator * left.Denominator, left.Denominator * right.Denominator);

        /// <summary>
        /// Вычитает вторую рациональную дробь из первой
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Новая рациональная дробь, являющаяся разностью двух изначальных дробей</returns>
        public static Rational operator -(Rational left, Rational right)
            => new Rational(left.Numerator * right.Denominator - right.Numerator * left.Denominator, left.Denominator * right.Denominator);

        /// <summary>
        /// Увеличивает значение рациональной дроби на единицу
        /// </summary>
        /// <param name="rational">Рациональная дробь</param>
        /// <returns>Новая рациональная дробь, являющаяся суммой изначальной дроби с единицей</returns>
        public static Rational operator ++(Rational rational)
            => new Rational(rational.Numerator + rational.Denominator, rational.Denominator);

        /// <summary>
        /// Уменьшает значение рациональной дроби на единицу
        /// </summary>
        /// <param name="rational">Рациональная дробь</param>
        /// <returns>Новая рациональная дробь, являющаяся разностью изначальной дроби с единицей</returns>
        public static Rational operator --(Rational rational)
            => new Rational(rational.Numerator - rational.Denominator, rational.Denominator);

        /// <summary>
        /// Умножает две рациональные дроби
        /// </summary>
        /// <param name="left">Первая дробь</param>
        /// <param name="right">Вторая дробь</param>
        /// <returns>Новая рациональная дробь, являющаяся произведением двух изначальных дробей</returns>
        public static Rational operator *(Rational left, Rational right)
            => new Rational(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

        /// <summary>
        /// Делит первую рациональную дробь на вторую
        /// </summary>
        /// <param name="left">Первая дробь, делимое</param>
        /// <param name="right">Вторая дробь, делитель</param>
        /// <returns>Новая рациональная дробь, являющаяся частным от деления двух изначальных дробей</returns>
        /// <exception cref="DivideByZeroException"></exception>
        public static Rational operator /(Rational left, Rational right)
        {
            if (right.Numerator == 0)
            {
                throw new DivideByZeroException("Деление на дробь с нулевым числетелем невозможно");
            }

            return new Rational(left.Numerator * right.Denominator, left.Denominator * right.Numerator);
        }

        /// <summary>
        /// Вычисляет остаток от деления первой рациональной дроби на вторую
        /// </summary>
        /// <param name="left">Первая дробь, делимое</param>
        /// <param name="right">Вторая дробь, делитель</param>
        /// <returns>Новая рациональная дробь, являющаяся остатком от деления двух изначальных дробей</returns>
        public static Rational operator %(Rational left, Rational right)
        {
            var first = (double)left.Numerator / left.Denominator;
            var second = (double)right.Numerator / right.Denominator;
            var temp = (int)(first / second);

            return left - (new Rational(temp, 1) * right);
        }

        /// <summary>
        /// Неявно преобразует целое число в рациональную дробь
        /// </summary>
        /// <param name="value">Целое число</param>
        public static implicit operator Rational(int value)
            => new Rational(value, 1);

        /// <summary>
        /// Явно преобразует рациональное число в целое с помощью деления
        /// </summary>
        /// <param name="value">Рациональное число</param>
        public static explicit operator int(Rational value)
            => value.Numerator / value.Denominator;

        /// <summary>
        /// Явно преобразует число с плавающей точкой в рациональную дробь
        /// </summary>
        /// <param name="value">Число с плавающей точкой</param>
        public static explicit operator Rational(float value)
        {
            var denominator = 10000;
            var num = (int)Math.Round(value * denominator);

            return new Rational(num, denominator);
        }

        /// <summary>
        /// Явно преобразует рациональное число в число с плавающей точкой
        /// </summary>
        /// <param name="value">Рациональное число</param>
        public static explicit operator float(Rational value)
            => (float)value.Numerator / value.Denominator;

        /// <summary>
        /// Сравнивает текущую рациональную дробь с указанным объектом по числителю и знаменателю
        /// </summary>
        /// <param name="obj">Объект для сравнения</param>
        /// <returns>Возвращает true, если объекты являются дробями с одинаковыми числителями и знаменателями, иначе false</returns>
        public override bool Equals(object obj)
        {
            if (obj is null || !(obj is Rational otherObj))
            {
                return false;
            }

            return Numerator == otherObj.Numerator && Denominator == otherObj.Denominator;
        }

        /// <summary>
        /// Вычисляет хеш код для текущей рациональной дроби на основе ее числителя и знаменателя
        /// </summary>
        /// <returns>Числовой хеш код объекта</returns>
        public override int GetHashCode()
        {
            return (Numerator, Denominator).GetHashCode();
        }

        /// <summary>
        /// Возвращает строковое представление рациональной дроби в формате a/b или целого числа, если знаменатель равен 1
        /// </summary>
        /// <returns>Строковое представление дроби</returns>
        public override string ToString()
        {
            if (Denominator == 1)
            {
                return Numerator.ToString();
            }
            return $"{Numerator}/{Denominator}";
        }
    }
}