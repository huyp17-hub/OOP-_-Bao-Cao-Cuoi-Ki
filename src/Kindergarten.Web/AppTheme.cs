/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using MudBlazor;

namespace Kindergarten.Web;

/// <summary>
/// Màu sắc, font chữ và độ bo góc dùng chung cho toàn bộ giao diện.
/// </summary>
public static class AppTheme
{
    /// <summary>Theme chính của hệ thống.</summary>
    public static MudTheme Default { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#0F766E",
            Secondary = "#64748B",
            Info = "#2563EB",
            Success = "#15803D",
            Warning = "#C2560C",
            Error = "#DC2626",
            Background = "#F5F7F6",
            Surface = "#FFFFFF",
            AppbarBackground = "#FFFFFF",
            AppbarText = "#1E293B",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#334155",
            DrawerIcon = "#64748B",
            TextPrimary = "#1E293B",
            TextSecondary = "#64748B",
            LinesDefault = "#E2E8F0",
            TableLines = "#E9EEF2",
            TableStriped = "#F8FAFA",
            TableHover = "#EEF6F5"
        },
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "12px" },
        Typography = new Typography
        {
            Default = new DefaultTypography { FontFamily = ["Be Vietnam Pro", "Segoe UI", "Arial", "sans-serif"], LetterSpacing = "normal" },
            H4 = new H4Typography { FontSize = "1.6rem", FontWeight = "700", LetterSpacing = "-0.01em" },
            H6 = new H6Typography { FontSize = "1.05rem", FontWeight = "600", LetterSpacing = "normal" },
            Button = new ButtonTypography { TextTransform = "none", FontWeight = "600", LetterSpacing = "normal" }
        }
    };
}
