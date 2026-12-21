/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Tuition;

namespace Kindergarten.Infrastructure.Persistence;

/// <summary>
/// Kho dữ liệu giữ trong bộ nhớ, dùng cho test và làm lớp cha của kho JSON.
/// Các danh sách trả về là bản sao, vì nhiều người dùng web có thể truy cập cùng lúc.
/// [Pattern: Repository]
/// </summary>
public class InMemoryKindergartenRepository : IKindergartenRepository
{
    private readonly Lock _lock = new();
    private readonly List<Parent> _parents = [];
    private readonly List<ChildProfile> _children = [];
    private readonly List<KindergartenClass> _classes = [];
    private readonly List<DailyHealthCheck> _healthChecks = [];
    private readonly List<NutritionMenu> _menus = [];
    private readonly List<Teacher> _teachers = [];
    private readonly List<AttendanceRecord> _attendance = [];
    private readonly List<TuitionInvoice> _invoices = [];

    /// <inheritdoc />
    public IReadOnlyList<Parent> Parents => Snapshot(_parents);

    /// <inheritdoc />
    public IReadOnlyList<ChildProfile> Children => Snapshot(_children);

    /// <inheritdoc />
    public IReadOnlyList<KindergartenClass> Classes => Snapshot(_classes);

    /// <inheritdoc />
    public IReadOnlyList<DailyHealthCheck> HealthChecks => Snapshot(_healthChecks);

    /// <inheritdoc />
    public IReadOnlyList<NutritionMenu> Menus => Snapshot(_menus);

    /// <inheritdoc />
    public IReadOnlyList<Teacher> Teachers => Snapshot(_teachers);

    /// <inheritdoc />
    public IReadOnlyList<AttendanceRecord> AttendanceRecords => Snapshot(_attendance);

    /// <inheritdoc />
    public IReadOnlyList<TuitionInvoice> Invoices => Snapshot(_invoices);

    /// <inheritdoc />
    public void AddParent(Parent parent)
    {
        ArgumentNullException.ThrowIfNull(parent);
        lock (_lock)
            _parents.Add(parent);
    }

    /// <inheritdoc />
    public void AddChild(ChildProfile child)
    {
        ArgumentNullException.ThrowIfNull(child);
        lock (_lock)
            _children.Add(child);
    }

    /// <inheritdoc />
    public void AddClass(KindergartenClass kindergartenClass)
    {
        ArgumentNullException.ThrowIfNull(kindergartenClass);
        lock (_lock)
            _classes.Add(kindergartenClass);
    }

    /// <inheritdoc />
    public void AddHealthCheck(DailyHealthCheck check)
    {
        ArgumentNullException.ThrowIfNull(check);
        lock (_lock)
        {
            _healthChecks.RemoveAll(c => c.ChildId == check.ChildId && c.Date == check.Date);
            _healthChecks.Add(check);
        }
    }

    /// <inheritdoc />
    public void AddOrReplaceMenu(NutritionMenu menu)
    {
        ArgumentNullException.ThrowIfNull(menu);
        lock (_lock)
        {
            _menus.RemoveAll(m => m.Date == menu.Date);
            _menus.Add(menu);
        }
    }

    /// <inheritdoc />
    public void AddTeacher(Teacher teacher)
    {
        ArgumentNullException.ThrowIfNull(teacher);
        lock (_lock)
            _teachers.Add(teacher);
    }

    /// <inheritdoc />
    public void AddAttendance(AttendanceRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        lock (_lock)
        {
            _attendance.RemoveAll(a => a.ChildId == record.ChildId && a.Date == record.Date);
            _attendance.Add(record);
        }
    }

    /// <inheritdoc />
    public void AddInvoice(TuitionInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        lock (_lock)
        {
            _invoices.RemoveAll(i => i.ChildId == invoice.ChildId && i.Month == invoice.Month);
            _invoices.Add(invoice);
        }
    }

    /// <inheritdoc />
    public void RemoveChild(ChildProfile child)
    {
        ArgumentNullException.ThrowIfNull(child);
        lock (_lock)
        {
            if (!_children.Remove(child))
                return;

            _classes.Find(c => c.Id == child.ClassId)?.Remove(child);
            child.Parent.RemoveChild(child);
            _healthChecks.RemoveAll(c => c.ChildId == child.Id);
            _attendance.RemoveAll(a => a.ChildId == child.Id);
            _invoices.RemoveAll(i => i.ChildId == child.Id);
        }
    }

    /// <inheritdoc />
    public virtual void Save()
    {
        // Dữ liệu chỉ nằm trong bộ nhớ nên không cần lưu
    }

    private List<T> Snapshot<T>(List<T> source)
    {
        lock (_lock)
            return [.. source];
    }
}
