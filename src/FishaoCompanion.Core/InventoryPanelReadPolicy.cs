namespace FishaoCompanion.Core;

public static class InventoryPanelReadPolicy
{
    // Same bounds as the original Parse guard. Crop OCR is not allowed to relax geometry.
    public static bool IsFishTabWord(string normalized,double left,double top,double width,double height,double x,double y,double scale) =>
        normalized=="fish" && scale>0 && width>0 && height>0 &&
        left>=x-370*scale && left+width<=x-200*scale &&
        top>=y+140*scale && top+height<=y+220*scale;
}
