Bước 1: Tạo: Api, Repositories, Services

Bước 2: Open terminal trong repositories rồi down đống dưới
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.5
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.5
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.5
dotnet add package Microsoft.Extensions.Configuration --version 8.0.0
dotnet add package Microsoft.Extensions.Configuration.Json --version 8.0.0

ở lớp api
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.10
dotnet add package Microsoft.AspNetCore.OData --version 8.2.5
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.11
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design --version 8.0.7
dotnet add package Swashbuckle.AspNetCore --version 6.6.2


Bước 3: Right Click lớp repo -> EFCorePowerTools -> Reverse Engineer
 - Click Add -> Add DB Connection
  + Fill ServerName (Ten dat trong SQL. Ví dụ: ONE-SELF\ONESELF)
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

nhớ add project reference (API Add Service, Service add Repo, xong build)
 
Bướcc 4: Tạo folder DBContext trong Repositories
 - Kéo file có tên DB trong Model vào DBContext
 - Kéo từ từ xuống đến "protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)"
  * comment lại, không được xóa
 - Sau đó paste dòng dưới đây vào trên phần comment:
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

 - Vào API tìm file "appsettings.json", add thêm dòng này thay cho dòng "AllowedHosts": "*":
 //-------------------------------------------------------------------------------------
 "AllowedHosts": "*",
 "ConnectionStrings": {
   "DefaultConnection": "..."
 },
  "Jwt": {
    "Key": "0ccfeb299b126a479a64630e2d34e9e91e5fcbcaea8ac9e3347e224b0557a53e",
    "Issuer": "https://localhost:7172",
    "Audience": "https://localhost:7172"
  }
//-------------------------------------------------------------------------------------

 - Phần trong dấu nháy "..." DefaultConnection, tìm lại phần comment trong file DB trong DBContext có phần:
//-------------------------------------------------------------------------------------
=> optionsBuilder.UseSqlServer("***");
//-------------------------------------------------------------------------------------

 - Add phần "***" vào "..."

 còn cái Key thì xài cái trên cũng dc, còn rảnh thì bật console lên rồi paste dòng dưới vào chạy để tạo key mới
 ([guid]::NewGuid().ToString("N") + [guid]::NewGuid().ToString("N")).ToUpper()
 nó sẽ ném ra 1 guid gồm 64 ký tự, copy paste vô là ok

Bước 5: Tạo folder Basic trong Repositories
 - Tạo class GenericRepository.cs
 -Xóa ruột cũ và bỏ ruột mới vào:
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

 - Chỉnh lại database name

Buoc 6: 
 - Tạo file gồm: 
  + Table chính + Repository
  + Table phụ + Repository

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

Bước 7:
- Lên tầng service implement lại rồi gọi xuống repo

Bước 8:
- Vào lớp Repo, paste đống này vào class của CRUD rồi sửa lại
//-------------------------------------------------------------------------------------
public class LionPetRepository : GenericRepository<LionProfile>
{
    public LionPetRepository() { }

    public LionPetRepository(SU25LionDBContext context) => _context = context;

    public async Task<List<LionProfile>> GetAllAsync()
    {
        var item = await _context.LionProfiles.Include(c => c.LionType).ToListAsync();
        return item ?? new List<LionProfile>();
    }

    public async Task<LionProfile> GetByIdAsync(int code)
    {
        var item = await _context.LionProfiles
            .Include(d => d.LionType)
            .FirstOrDefaultAsync(d => d.LionProfileId == code);

        return item ?? new LionProfile();
    }

    public async Task<List<LionProfile>> SearchAsync(int weight, string name)
    {
        var item = await _context.LionProfiles.Include(d => d.LionType)
            .Where(d =>
                (weight == 0 || d.Weight == weight) &&
                (string.IsNullOrEmpty(name) || d.LionName.Contains(name))
            ).OrderByDescending(d => d.LionTypeId).ToListAsync();

        return item ?? new List<LionProfile>();
    }

}
//-------------------------------------------------------------------------------------

Bước 9:
- Lên tầng class CRUD của lớp service, paste đống này vô r sửa lại
//-------------------------------------------------------------------------------------
public class LionPetService
{
    private readonly LionPetRepository _repository;

    public LionPetService() => _repository ??= new LionPetRepository();

    public async Task<List<LionProfile>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<LionProfile> GetByIdAsync(int code)
    {
        return await _repository.GetByIdAsync(code);
    }

    public async Task<List<LionProfile>> SearchAsync(int code, string name)
    {
        return await _repository.SearchAsync(code, name);
    }

    public async Task<int> CreateAsync(LionProfile entity)
    {
        return await _repository.CreateAsync(entity);
    }

    public async Task<int> UpdateAsync(LionProfile entity)
    {
        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteAsync(int code)
    {
        var item = await _repository.GetByIdAsync(code);

        if (item != null)
        {
            return await _repository.RemoveAsync(item);
        }

        return false;
    }
}
//-------------------------------------------------------------------------------------

Bước 10:
- Vào program.cs tìm đoạn này
//-------------------------------------------------------------------------------------
builder.Services.AddControllers();

...

var app = builder.Build();
//-------------------------------------------------------------------------------------
thay cái đoạn AddController thành đoạn này (đây là đoạn ngăn ko cho vòng lặp vô hạn khi json serialize, và đoạn add JWT)
//-------------------------------------------------------------------------------------

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddSwaggerGen(option =>
{
    ////JWT Config
    option.DescribeAllParametersInCamelCase();
    option.ResolveConflictingActions(conf => conf.First());     // duplicate API name if any
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});

//-------------------------------------------------------------------------------------

Ctrl + K + D format lại code cho đẹp

rồi trên cái dòng AddController đó, add Scope service
//-------------------------------------------------------------------------------------

builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<MainService>();
builder.Services.AddScoped<SubService>();

//-------------------------------------------------------------------------------------

//-------------------------------------------------------------------------------------
bên trên cái đoạn comment add service to the container, add đoạn này (đây là OData, và yes, 2 cái add controller)
//-------------------------------------------------------------------------------------

static IEdmModel GetEdmModel()
{
    var odataBuilder = new ODataConventionModelBuilder();
    odataBuilder.EntitySet<MainDAO>("MainDAO");
    odataBuilder.EntitySet<SubDAO>("SubDAO");
    return odataBuilder.GetEdmModel();
}
builder.Services.AddControllers().AddOData(options =>
{
    options.Select().Filter().OrderBy().Expand().SetMaxTop(null).Count();
    options.AddRouteComponents("odata", GetEdmModel());
});

//-------------------------------------------------------------------------------------

nhớ thay 2 cái entity thành 2 bảng

app.UseAuthentication();
app.UseAuthorization();


Bước 11:
- Vào controllers ở api, add controller mới (account)
//-------------------------------------------------------------------------------------

[Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly AccountService _accountsService;

        public AccountsController(IConfiguration config, userAccountService userAccountsService)
        {
            _config = config;
            _accountsService = userAccountsService;
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _accountsService.Authenticate(request.UserName, request.Password);

            if (user == null || user.Result == null)
                return Unauthorized();

            var token = GenerateJSONWebToken(user.Result);

            return Ok(token);
        }

        private string GenerateJSONWebToken(UserAccount userAccount)
        {
            if (userAccount.RoleId == 3)
            {
                return string.Empty;
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(_config["Jwt:Issuer"]
                    , _config["Jwt:Audience"]
                    , new Claim[]
                    {
                    new(ClaimTypes.Name, userAccount.UserName),
                    new(ClaimTypes.Role, userAccount.RoleId.ToString()),
                    },
                    expires: DateTime.Now.AddMinutes(120),
                    signingCredentials: credentials
                );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return tokenString;
        }

        public sealed record LoginRequest(string UserName, string Password);
    }

//-------------------------------------------------------------------------------------

đọc đề check role mà sửa, sửa lại token mang j theo đề
nếu đề yêu cầu log email/pass thì nhớ đổi tên biến

rồi khui hàng mà chỉnh sửa r làm th, có cái khoai là Odata Search

//-------------------------------------------------------------------------------------

nhớ add controller là chuột phải Controllers -> Add -> Controller
chọn API Controller - Api controller with actions, using Entity Framework
Model class: chọn bảng cần làm (bảng chính)
Data context class: chọn DBContext tương ứng
Controller name: tự đặt, miễn là có ý nghĩa liên quan đến bài

//-------------------------------------------------------------------------------------

những method Create và Update (là POST và PUT) thì thêm cái [FromBody] vào các chỗ đầu truyền

add model extendsion vào project api và chỉnh lại nếu muốn làm search Odata (ko cần)

muốn xài OData thì ở cái hàm GetAllAsync trong controller thêm cái [EnableQuery] lên trên

nhớ thêm [Authorize] và [Authorize(Roles = "1, 2, Admin")] vào controller hoặc action cần bảo vệ bằng jwt

trong model, nhớ thêm annotation [Key] vào primary key của bảng

//-------------------------------------------------------------------------------------
chuyên mục validation:

add mấy cái này vô trong Model cần validate

[Required(ErrorMessage = "Required")]
[MinLength(4)]
[RegularExpression(@"^([A-Z][a-zA-Z]+)(\s[A-Z][a-zA-Z]+)*$",ErrorMessage = "Each word must start with a capital letter and contain no special characters")]

[Range(30.01, double.MaxValue, ErrorMessage = "Must be greater than 30")]

[Range(3, 10, ErrorMessage = "Duration must be between 3 and 10 minutes.")]


//-------------------------------------------------------------------------------------
chuyên mục tổng hợp lỗi:
- lỗi 401 unauthorized: token sai hoặc hết hạn
- lỗi 403 forbidden: user ko có quyền truy cập
- lỗi 500 internal server error: code bị lỗi, debug lại
- lỗi 404 not found: đường dẫn sai hoặc ko tìm thấy tài nguyên

System.InvalidOperationException: Unable to resolve service for type 'Service.SongService' while attempting to activate 'PRN231PE_SP24B3_PracticalExam_SE123.Controllers.SongsController'.
   at Microsoft.Extensions.DependencyInjection.ActivatorUtilities.Thro

-> này là quên add scope service vào program.cs rồi
=> đi add đi

System.InvalidOperationException: No route matches the supplied values. 
   at Microsoft.AspNetCore.Mvc.CreatedAtActionResult.OnFormatting(ActionContext context)

-> này là tạo xong api rồi quên thêm [HttpGet("{id}")] cho hàm GetById trong controller
hoặc quên tạo/ghi sai tên hàm GetById trong controller
=> đi thêm/sửa lại đi
return CreatedAtAction("GetSong", new { id = song.SongID }, song);
cả chỗ này cũng sẽ lỗi như trên nếu GetSong ko đúng tên hàm GetById trong controller

System.AggregateException: One or more errors occurred. (No database provider has been configured for this DbContext.
-> này là quên add GetConnectionString, OnConfiguring vô DBContext rồi má ơi, lên bước 4

//-------------------------------------------------------------------------------------