/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Domain.Entities;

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
