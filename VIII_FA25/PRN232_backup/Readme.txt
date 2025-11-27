Bước 1: Tao: Razor, Repositories, Services

Buoc 2: Open terminal trong repositories va down het phan duoi 
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.5
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.5
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.5
dotnet add package Microsoft.Extensions.Configuration --version 8.0.0
dotnet add package Microsoft.Extensions.Configuration.Json --version 8.0.0

Bước 3: Right Click -> EFCorePowerTools -> Reverse Engineer
 - Click Add -> Add DB Connection
  + Fill ServerName (Ten dat trong SQL. Ví dụ: DESKTOP-SVTDQQT\ANDREW)
  + Authentication: SQL Server Authentication
  + Username: sa
  + Password: 12345
  + Encrypt: Optional (False)
  + Save my password
  + Select or enter a database name: Tên DB cần làm
  + Test Connection
  + Ok
 - Choose DB add just
  + EF Core 8
  + Ok
 - Tick All Table -> Ok
  + Naming: 2 tick(Pluralize or singularize... and Use table and column names...)
  + Include connection...
  + Install the EF Core
  + Ok
 
Buoc 4: Tao folder DBContext trong Repositories
 - Keo file co ten DB trong Model vo DBContext
 - Keo tu tu xuong den "protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)"
  * comment lai, khong duoc xoa
 - Sau do paste dong duoi day vao tren phan comment:
//-------------------------------------------------------------------------------------
public static string GetConnectionString(string connectionStringName)
{
    var config = new ConfigurationBuilder()
        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
        .AddJsonFile("appsettings.json")
        .Build();

    string connectionString = config.GetConnectionString(connectionStringName);
    return connectionString;
}

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    => optionsBuilder.UseSqlServer(GetConnectionString("DefaultConnection")).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
//-------------------------------------------------------------------------------------

 - Vao RazorWebApp tim file "appsettings.json", add them dong nay thay cho dong "AllowedHosts": "*":
 //-------------------------------------------------------------------------------------
 "AllowedHosts": "*",
 "ConnectionStrings": {
   "DefaultConnection": "..."
 }
//-------------------------------------------------------------------------------------

 - Phan trong dau nhay "..." DefaultConnection, tìm lại phần comment trong file DB trong DBContext có phần:
//-------------------------------------------------------------------------------------
=> optionsBuilder.UseSqlServer("***");
//-------------------------------------------------------------------------------------

 - Add phan "***" vao "..."

Buoc 5: Tao folder Basic trong Repositories
 - Tao class GenericRepository.cs
 -Xoa ruot cu va bo ruot moi vao:
//-------------------------------------------------------------------------------------
    public class GenericRepository<T> where T : class
{
    protected zPaymentContext _context;

    public GenericRepository()
    {
        _context ??= new zPaymentContext();
    }

    public GenericRepository(zPaymentContext context)
    {
        _context = context;
    }

    public List<T> GetAll()
    {
        return _context.Set<T>().ToList();
    }
    public async Task<List<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }
    public void Create(T entity)
    {
        _context.Add(entity);
        _context.SaveChanges();
    }

    public async Task<int> CreateAsync(T entity)
    {
        _context.Add(entity);
        return await _context.SaveChangesAsync();
    }
    public void Update(T entity)
    {
        //// Turning off Tracking for UpdateAsync in Entity Framework
        _context.ChangeTracker.Clear();
        var tracker = _context.Attach(entity);
        tracker.State = EntityState.Modified;
        _context.SaveChanges();
    }

    public async Task<int> UpdateAsync(T entity)
    {
        //// Turning off Tracking for UpdateAsync in Entity Framework
        _context.ChangeTracker.Clear();
        var tracker = _context.Attach(entity);
        tracker.State = EntityState.Modified;
        return await _context.SaveChangesAsync();

        /*
        try
        {
            // Get primary key dynamically
            var keyValues = _context.Model.FindEntityType(typeof(T))
                            ?.FindPrimaryKey()
                            ?.Properties
                            ?.Select(p => p.PropertyInfo.GetValue(entity))
                            .ToArray();

            if (keyValues == null || keyValues.Length == 0)
                throw new InvalidOperationException("No primary key defined for entity.");

            // Fetch existing entity without tracking
            var existingEntity = await _context.Set<T>().FindAsync(keyValues);

            if (existingEntity == null) return 0;

            _context.Entry(existingEntity).State = EntityState.Detached; // ✅ Prevent tracking conflicts
            _context.Entry(entity).State = EntityState.Modified; // ✅ Mark for update

            return await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return 0;
        }           
         */
    }

    public bool Remove(T entity)
    {
        _context.Remove(entity);
        _context.SaveChanges();
        return true;
    }

    public async Task<bool> RemoveAsync(T entity)
    {
        _context.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public T GetById(int id)
    {
        return _context.Set<T>().Find(id);
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public T GetById(string code)
    {
        return _context.Set<T>().Find(code);
    }

    public async Task<T> GetByIdAsync(string code)
    {return await _context.Set<T>().FindAsync(code);
    }

    /*
    https://guidgenerator.com/
    daacb4fb-ff73-46ef-98f1-4af9aab2a30a
     */
    public T GetById(Guid code)
    {
        return _context.Set<T>().Find(code);
    }

    public async Task<T> GetByIdAsync(Guid code)
    {
        return await _context.Set<T>().FindAsync(code);
    }

    #region Separating asigned entity and save operators        

    public void PrepareCreate(T entity)
    {
        _context.Add(entity);
    }

    public void PrepareUpdate(T entity)
    {
        var tracker = _context.Attach(entity);
        tracker.State = EntityState.Modified;
    }

    public void PrepareRemove(T entity)
    {
        _context.Remove(entity);
    }

    public int Save()
    {
        return _context.SaveChanges();
    }

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }

    #endregion Separating asign entity and save operators
}
//-------------------------------------------------------------------------------------

 - Chinh lai database name

Buoc 6: 
 - Tao file gom: 
  + Table chinh + Repository
  + Table phu + Repository

  + Table User + Repository
//-------------------------------------------------------------------------------------
    public class SystemUserAccountRepository : GenericRepository<System_UserAccount>
    {
        public SystemUserAccountRepository() { }
        public SystemUserAccountRepository(SU25_PRN222_SE1709_G2_DrugPreventionSystemContext context) => _context = context;

        public async Task<System_UserAccount> GetUserAccount(string userName, string password)
        {

            //return await _context.SystemUserAccounts
            //    .FirstOrDefaultAsync(u => u.Email == userName && u.Password == password && u.IsActive == true);
            return await _context.System_UserAccounts
                .FirstOrDefaultAsync(u => u.UserName == userName 
                                    && u.Password == password 
                                    && u.IsActive == true);
            //return await _context.SystemUserAccounts
            //    .FirstOrDefaultAsync(u => u.Phone == userName && u.Password == password);
            //return await _context.SystemUserAccounts
            //    .FirstOrDefaultAsync(u => u.EmployeeCode == userName && u.Password == password);
        }
    }
//-------------------------------------------------------------------------------------