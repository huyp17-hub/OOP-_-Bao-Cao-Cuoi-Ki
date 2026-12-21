/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Enums;
using Kindergarten.Domain.Exceptions;
using Kindergarten.Domain.Rules;
using Kindergarten.Domain.Tuition;

namespace Kindergarten.Application.Services;

/// <summary>
/// Tính học phí tháng (UC08).
/// [Pattern: Facade]
/// </summary>
public sealed class TuitionService
{
    private readonly IKindergartenRepository _repository;
    private readonly TuitionFeeCalculator _calculator;

    /// <summary>Tạo service với kho dữ liệu và bộ tính học phí.</summary>
    public TuitionService(IKindergartenRepository repository, TuitionFeeCalculator calculator)
    {
        _repository = repository;
        _calculator = calculator;
    }

    /// <summary>
    /// Tính học phí của một trẻ trong tháng. Trẻ đã có lớp thì tính theo khối của lớp,
    /// chưa có lớp thì tính theo khối của tuổi vào cuối tháng.
    /// </summary>
    public TuitionBreakdown Calculate(string childId, int year, int month)
    {
        var child = _repository.FindChild(childId);
        var context = new TuitionContext(child, GetGrade(child, year, month),
            CountDaysAttended(childId, year, month), child.Parent.GetSiblingOrder(child));
        return _calculator.Calculate(context);
    }

    /// <summary>Số ngày đi học trong tháng, tức số ngày có phiếu kiểm tra sức khỏe (BR07).</summary>
    public int CountDaysAttended(string childId, int year, int month)
        => _repository.HealthChecks
            .Where(c => c.ChildId == childId && c.Date.Year == year && c.Date.Month == month)
            .Select(c => c.Date)
            .Distinct()
            .Count();

    /// <summary>Hóa đơn của một trẻ trong tháng, null nếu chưa lập.</summary>
    public TuitionInvoice? FindInvoice(string childId, int year, int month)
        => _repository.Invoices.FirstOrDefault(i => i.ChildId == childId && i.Month == new DateOnly(year, month, 1));

    /// <summary>
    /// Thu học phí tháng của một trẻ. Chưa có hóa đơn thì lập theo bảng tính hiện tại,
    /// đã thu rồi thì Domain báo lỗi BR10.
    /// </summary>
    public TuitionInvoice Pay(string childId, int year, int month)
    {
        var invoice = FindInvoice(childId, year, month)
            ?? new TuitionInvoice(childId, new DateOnly(year, month, 1), Calculate(childId, year, month));
        invoice.MarkPaid();
        _repository.AddInvoice(invoice);
        _repository.Save();
        return invoice;
    }

    private Grade GetGrade(ChildProfile child, int year, int month)
    {
        if (child.ClassId is not null)
            return _repository.FindClass(child.ClassId).Grade;

        var endOfMonth = new DateOnly(year, month, DateTime.DaysInMonth(year, month));
        return GradeRules.GetGrade(child.AgeInMonthsAt(endOfMonth))
            ?? throw new DomainException("BR01", $"Trẻ {child.FullName} không thuộc khối nào nên không tính được học phí.");
    }
}
