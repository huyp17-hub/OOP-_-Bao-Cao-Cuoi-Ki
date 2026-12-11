/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

namespace Kindergarten.Application.Services;

/// <summary>Số liệu tổng quan cho trang chủ.</summary>
public sealed record DashboardSummary(int ChildCount, int ClassCount, int FeverTodayCount, int FullClassCount);
