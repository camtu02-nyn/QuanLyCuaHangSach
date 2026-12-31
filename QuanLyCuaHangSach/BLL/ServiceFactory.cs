using QuanLyCuaHangSach.DAL;

namespace QuanLyCuaHangSach.BLL;

public static class ServiceFactory
{
    private static readonly DbConnectionFactory ConnectionFactory = new();

    public static AuthService Auth => new(new AuthRepository(ConnectionFactory));
    public static SachService Books => new(new SachRepository(ConnectionFactory));
    public static TransactionService Transactions =>
        new(new TransactionRepository(ConnectionFactory));
    public static ReportService Reports => new(new ReportRepository(ConnectionFactory));
    public static CatalogService Catalog =>
        new(new CatalogRepository(ConnectionFactory), new BookCrudRepository(ConnectionFactory));
    public static AdvancedTransactionService AdvancedTransactions =>
        new(new AdvancedTransactionRepository(ConnectionFactory));
    public static AccountService Accounts => new(new AccountRepository(ConnectionFactory));
    public static EmployeeService Employees => new(new EmployeeRepository(ConnectionFactory));
}
