using System;

namespace NQueenSolver
{
    internal class BoardConfiguration
    {
        public int QCount
        {
            get;
            set
            {
                if (value < 1 || value > 20)
                    throw new ArgumentOutOfRangeException(nameof(QCount));

                field = value;
            }
        } = 8;

        public int Speed
        {
            get;
            set
            {
                if (value < 0 || value > 10000)
                    throw new ArgumentOutOfRangeException(nameof(Speed));

                field = value;
            }
        } = 100;

        public ColorScheme ColorScheme
        {
            get;
            set
            {
                if (!Enum.IsDefined(typeof(ColorScheme), value))
                    throw new ArgumentException("Invalid ColorScheme");

                field = value;
            }
        } = ColorScheme.BeigeBrown;
    }
}