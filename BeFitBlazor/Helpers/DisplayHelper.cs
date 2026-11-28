using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BeFitBlazor.Helpers;

public static class DisplayHelper
{
    public static string Label(Type modelType, string propertyName)
    {
        var prop = modelType.GetProperty(propertyName);
        var displayAttr = prop?.GetCustomAttribute<DisplayAttribute>();
        return displayAttr?.Name ?? propertyName;
    }

    public static string? Desc(Type modelType, string propertyName)
    {
        var prop = modelType.GetProperty(propertyName);
        var displayAttr = prop?.GetCustomAttribute<DisplayAttribute>();
        return displayAttr?.Description;
    }
}
