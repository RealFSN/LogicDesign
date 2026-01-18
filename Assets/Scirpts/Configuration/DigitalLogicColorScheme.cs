using UnityEngine;

public static class DigitalLogicColorScheme
{
    public static Color HighlightColor
    {
        get
        {
            // #FFBE00
            return new Color32(0xFF, 0xBE, 0x00, 0xFF);
        }
    }
    public static Color PoweredColor
    {
        get
        {
            // #0EE500
            return new Color32(0x0E, 0xE5, 0x00, 0xFF);
        }
    }

    public static Color UnpoweredColor
    {
        get
        {
            return Color.white;
        }
    }

    public static Color UndefinedPowerColor
    {
        get
        {
            // #AD2828
            return new Color32(0xAD, 0x28, 0x28, 0xFF);
        }
    }
}