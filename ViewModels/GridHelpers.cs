using System;

namespace FRONTEND_QuickAppHero.ViewModels;

public static class GridHelpers
{

    public static ColumnDefinitionCollection LoginGridDisplay(bool isWide)
    {
        return isWide ? // isWide ?
        new ColumnDefinitionCollection // isWide == true
        {
            new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(9, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) }
        } :
        new ColumnDefinitionCollection // isWide == false
        {

            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(13, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
        };
    }
}
