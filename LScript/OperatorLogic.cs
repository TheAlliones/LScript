using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LScript
{
    public enum ComparisonType
    {
        Equal,
        NotEqual,
        Greater,
        Smaller,
        GreaterEquals,
        SmallerEquals
    }
    public enum CalculationType
    {
        Plus,
        Minus,
        Multiply,
        Divide,
        Modulo,
    }

    public static class OperatorLogic
    {
        public static object Compare(ComparisonType type,object x, object y)
        {
            switch (type)
            {
                case ComparisonType.Equal:
                    {
                        if (x is int && y is int) return EqualInt((int)x, (int)y);
                        if (x is float && y is float) return EqualFloat((float)x, (float)y);
                        if (x is int && y is float) return EqualFloat((int)x, (float)y);
                        if (x is float && y is int) return EqualFloat((float)x, (int)y);
                        if (x is bool && y is bool) return EqualBool((bool)x, (bool)y);
                        if (x is string && y is string) return EqualString((string)x, (string)y);
                        break;
                    }
                case ComparisonType.NotEqual:
                    {
                        if (x is int && y is int) return NotEqualInt((int)x, (int)y);
                        if (x is float && y is float) return NotEqualFloat((float)x, (float)y);
                        if (x is int && y is float) return NotEqualFloat((int)x, (float)y);
                        if (x is float && y is int) return NotEqualFloat((float)x, (int)y);
                        if (x is bool && y is bool) return NotEqualBool((bool)x, (bool)y);
                        if (x is string && y is string) return NotEqualString((string)x, (string)y);
                        break;
                    }
                case ComparisonType.Greater:
                    {
                        if (x is int && y is int) return GreaterInt((int)x, (int)y);
                        if (x is float && y is float) return GreaterFloat((float)x, (float)y);
                        if (x is int && y is float) return GreaterFloat((int)x, (float)y);
                        if (x is float && y is int) return GreaterFloat((float)x, (int)y);
                        break;
                    }
                case ComparisonType.GreaterEquals:
                    {
                        if (x is int && y is int) return GreaterEqualsInt((int)x, (int)y);
                        if (x is float && y is float) return GreaterEqualsFloat((float)x, (float)y);
                        if (x is int && y is float) return GreaterEqualsFloat((int)x, (float)y);
                        if (x is float && y is int) return GreaterEqualsFloat((float)x, (int)y);
                        break;
                    }
                case ComparisonType.Smaller:
                    {
                        if (x is int && y is int) return SmallerInt((int)x, (int)y);
                        if (x is float && y is float) return SmallerFloat((float)x, (float)y);
                        if (x is int && y is float) return SmallerFloat((int)x, (float)y);
                        if (x is float && y is int) return SmallerFloat((float)x, (int)y);
                        break;
                    }
                case ComparisonType.SmallerEquals:
                    {
                        if (x is int && y is int) return SmallerEqualsInt((int)x, (int)y);
                        if (x is float && y is float) return SmallerEqualsFloat((float)x, (float)y);
                        if (x is int && y is float) return SmallerEqualsFloat((int)x, (float)y);
                        if (x is float && y is int) return SmallerEqualsFloat((float)x, (int)y);
                        break;
                    }
            }
            return false;
        }

        public static object Calculate(CalculationType type, object x, object y)
        {
            switch (type)
            {
                case CalculationType.Plus:
                    {
                        if (x is int && y is int) return PlusInt((int)x, (int)y);
                        if (x is float && y is float) return PlusFloat((float)x, (float)y);
                        if (x is int && y is float) return PlusFloat((int)x, (float)y);
                        if (x is float && y is int) return PlusFloat((float)x, (int)y);
                        if (x is string) return PlusString((string)x,y);
                        break;
                    }
                case CalculationType.Minus:
                    {
                        if (x is int && y is int) return MinusInt((int)x, (int)y);
                        if (x is float && y is float) return MinusFloat((float)x, (float)y);
                        if (x is int && y is float) return MinusFloat((int)x, (float)y);
                        if (x is float && y is int) return MinusFloat((float)x, (int)y);
                        break;
                    }
                case CalculationType.Multiply:
                    {
                        if (x is int && y is int) return MultiplyInt((int)x, (int)y);
                        if (x is float && y is float) return MultiplyFloat((float)x, (float)y);
                        if (x is int && y is float) return MultiplyFloat((int)x, (float)y);
                        if (x is float && y is int) return MultiplyFloat((float)x, (int)y);
                        break;
                    }
                case CalculationType.Divide:
                    {
                        if (x is int && y is int) return DivideInt((int)x, (int)y);
                        if (x is float && y is float) return DivideFloat((float)x, (float)y);
                        if (x is int && y is float) return DivideFloat((int)x, (float)y);
                        if (x is float && y is int) return DivideFloat((float)x, (int)y);
                        break;
                    }
                case CalculationType.Modulo:
                    {
                        if (x is int && y is int) return ModuloInt((int)x, (int)y);
                        if (x is float && y is float) return ModuloFloat((float)x, (float)y);
                        if (x is int && y is float) return ModuloFloat((int)x, (float)y);
                        if (x is float && y is int) return ModuloFloat((float)x, (int)y);
                        break;
                    }
            }
            return 0;
        }

        #region Comparison
        private static bool EqualInt(int x, int y)
        {
            return x == y;
        }
        private static bool EqualFloat(float x, float y)
        {
            return x == y;
        }
        private static bool EqualBool(bool x, bool y)
        {
            return x == y;
        }
        private static bool EqualString(string x, string y)
        {
            return x == y;
        }

        private static bool NotEqualInt(int x, int y)
        {
            return x != y;
        }
        private static bool NotEqualFloat(float x, float y)
        {
            return x != y;
        }
        private static bool NotEqualBool(bool x, bool y)
        {
            return x != y;
        }
        private static bool NotEqualString(string x, string y)
        {
            return x != y;
        }

        private static bool GreaterInt(int x, int y)
        {
            return x > y;
        }
        private static bool GreaterFloat(float x, float y)
        {
            return x > y;
        }

        private static bool GreaterEqualsInt(int x, int y)
        {
            return x >= y;
        }
        private static bool GreaterEqualsFloat(float x, float y)
        {
            return x >= y;
        }

        private static bool SmallerInt(int x, int y)
        {
            return x < y;
        }
        private static bool SmallerFloat(float x, float y)
        {
            return x < y;
        }

        private static bool SmallerEqualsInt(int x, int y)
        {
            return x <= y;
        }
        private static bool SmallerEqualsFloat(float x, float y)
        {
            return x <= y;
        }
        #endregion

        #region Calculation
        private static int PlusInt(int x, int y)
        {
            return x + y;
        }
        private static float PlusFloat(float x, float y)
        {
            return x + y;
        }
        private static string PlusString(string x, object y)
        {
            string rightString = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}", y);
            return x + rightString;
        }

        private static int MinusInt(int x, int y)
        {
            return x - y;
        }
        private static float MinusFloat(float x, float y)
        {
            return x - y;
        }

        private static int MultiplyInt(int x, int y)
        {
            return x * y;
        }
        private static float MultiplyFloat(float x, float y)
        {
            return x * y;
        }

        private static int DivideInt(int x, int y)
        {
            return x / y;
        }
        private static float DivideFloat(float x, float y)
        {
            return x / y;
        }

        private static int ModuloInt(int x, int y)
        {
            return x % y;
        }
        private static float ModuloFloat(float x, float y)
        {
            return x % y;
        }
        #endregion
    }
}
