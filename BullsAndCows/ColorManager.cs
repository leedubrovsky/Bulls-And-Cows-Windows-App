using System;
using System.Drawing;

namespace BullsAndCows
{
    public static class ColorManager
    {
        public static Color GetSystemColor(eGuessOption i_Color)
        {
            switch (i_Color)
            {
                case eGuessOption.Purple:
                    return Color.Purple;
                case eGuessOption.Red:
                    return Color.Red;
                case eGuessOption.Green:
                    return Color.Green;
                case eGuessOption.Cyan:
                    return Color.Cyan;
                case eGuessOption.Blue:
                    return Color.Blue;
                case eGuessOption.Yellow:
                    return Color.Yellow;
                case eGuessOption.Brown:
                    return Color.Brown;
                case eGuessOption.White:
                    return Color.White;
                default:
                    return Color.Gray;
            }
        }

        public static eGuessOption[] GetAllColors()
        {
            return (eGuessOption[])Enum.GetValues(typeof(eGuessOption));
        }
    }
}
