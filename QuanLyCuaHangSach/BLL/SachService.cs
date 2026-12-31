using QuanLyCuaHangSach.DAL;
using QuanLyCuaHangSach.Models;

namespace QuanLyCuaHangSach.BLL;

public sealed class SachService
{
    private readonly SachRepository _repository;

    public SachService(SachRepository repository) => _repository = repository;

    public IReadOnlyList<Sach> Search(string? keyword) => _repository.Search(keyword);
}
