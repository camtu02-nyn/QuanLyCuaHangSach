using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.BLL;

public sealed class EmployeeService
{
    private readonly EmployeeRepository _repository;

    public EmployeeService(EmployeeRepository repository) => _repository = repository;

    public IReadOnlyList<NhanVien> All(bool includeInactive = true)
    {
        RequireAdmin();
        return _repository.All(includeInactive);
    }

    public IReadOnlyList<NhanVien> ActiveEmployees() => _repository.All(false);

    public int Save(NhanVien employee)
    {
        RequireAdmin();
        if (string.IsNullOrWhiteSpace(employee.HoTen))
            throw new ArgumentException("Họ tên nhân viên không được để trống.");
        if (employee.LuongTheoGio < 0)
            throw new ArgumentException("Lương theo giờ không hợp lệ.");
        if (!Jobs.Contains(employee.CongViec))
            throw new ArgumentException("Công việc không hợp lệ.");
        employee.HoTen = employee.HoTen.Trim();
        return _repository.Save(employee);
    }

    public void Deactivate(int id)
    {
        RequireAdmin();
        if (id > 0)
            _repository.Deactivate(id);
    }

    public IReadOnlyList<ChamCong> Attendance(DateTime? from, DateTime? to, string? job)
    {
        RequireAdmin();
        if (from.HasValue && to.HasValue && to.Value.Date < from.Value.Date)
            throw new ArgumentException("Khoảng ngày chấm công không hợp lệ.");
        return _repository.Attendance(from, to, job);
    }

    public void SaveAttendance(int employeeId, DateTime date, TimeSpan? start, TimeSpan? end)
    {
        RequireAdmin();
        if (start.HasValue != end.HasValue)
            throw new ArgumentException("Cần nhập đủ giờ vào và giờ ra.");
        if (start.HasValue && end!.Value <= start.Value)
            throw new ArgumentException("Giờ ra phải sau giờ vào.");
        _repository.SaveAttendance(
            employeeId,
            date,
            start,
            end,
            start.HasValue ? CalculateHours(end!.Value - start.Value) : 0
        );
    }

    public IReadOnlyList<ChamCong> MyAttendance(int employeeId, DateTime? from, DateTime? to)
    {
        if (employeeId <= 0)
            throw new UnauthorizedAccessException("Tài khoản chưa được gán hồ sơ nhân viên.");
        return _repository.Attendance(from, to, "").Where(x => x.MaNhanVien == employeeId).ToList();
    }

    public void PunchAttendance(int employeeId)
    {
        if (employeeId <= 0)
            throw new UnauthorizedAccessException("Tài khoản chưa được gán hồ sơ nhân viên.");
        _repository.Punch(employeeId, DateTime.Now);
    }

    public IReadOnlyList<BangLuongNhanVien> Payroll(DateTime from, DateTime to, string? job)
    {
        RequireAdmin();
        if (to.Date < from.Date)
            throw new ArgumentException("Kỳ lương không hợp lệ.");
        return _repository.Payroll(from, to, job);
    }

    public static (DateTime From, DateTime To) CurrentPayrollPeriod(DateTime today)
    {
        var cycleStart = new DateTime(today.Year, today.Month, 15);
        if (today.Day < 15)
            cycleStart = cycleStart.AddMonths(-1);
        return (cycleStart.AddMonths(-1), cycleStart.AddDays(-1));
    }

    public static decimal CalculateHours(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
            return 0;
        var fullHours = Math.Floor(duration.TotalHours);
        var minutes = duration.Minutes;
        var extra =
            minutes > 30 ? 1m
            : minutes > 15 ? 0.5m
            : 0m;
        return (decimal)fullHours + extra;
    }

    public static readonly string[] Jobs = ["Thu ngân", "Xếp sách", "Quản lý kho"];

    private static void RequireAdmin()
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("Chỉ Admin được quản lý nhân viên và chấm công.");
    }
}
