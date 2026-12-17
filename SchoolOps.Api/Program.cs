using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder=WebApplication.CreateBuilder(args);
var key=builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Configure Jwt:Key.");
builder.Services.AddDbContext<SchoolDb>(o=>o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddControllers(); builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o=>{o.SwaggerDoc("v1",new OpenApiInfo{Title="SchoolOps API",Version="v1"});o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT"});o.AddSecurityRequirement(new OpenApiSecurityRequirement{{new OpenApiSecurityScheme{Reference=new OpenApiReference{Type=ReferenceType.SecurityScheme,Id="Bearer"}},Array.Empty<string>()}});});
builder.Services.AddHealthChecks().AddDbContextCheck<SchoolDb>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=true,ValidateAudience=true,ValidateLifetime=true,ValidateIssuerSigningKey=true,ValidIssuer=builder.Configuration["Jwt:Issuer"],ValidAudience=builder.Configuration["Jwt:Audience"],IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),ClockSkew=TimeSpan.FromSeconds(30)});
builder.Services.AddAuthorization();
var app=builder.Build();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.UseAuthentication();app.UseAuthorization();app.MapControllers();app.MapHealthChecks("/health");
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<SchoolDb>();await db.Database.EnsureCreatedAsync();if(!await db.Users.AnyAsync()){db.Users.Add(new User{FullName="Administrador da Rede",Email="admin@schoolops.local",PasswordHash=BCrypt.Net.BCrypt.HashPassword("SchoolOps@2026"),Role="Admin"});await db.SaveChangesAsync();}if(!await db.Units.AnyAsync()){var a=new Unit{Name="Escola Municipal Horizonte",Code="EMH-001",City="Maringá",State="PR"};var b=new Unit{Name="Escola Municipal Caminhos",Code="EMC-002",City="Londrina",State="PR"};db.Units.AddRange(a,b);await db.SaveChangesAsync();db.Assets.Add(new Asset{UnitId=a.Id,Name="Sistema de climatização",Category="Elétrica",InventoryCode="HVAC-001",Condition="Attention"});await db.SaveChangesAsync();}}
app.Run();
public partial class Program {}

public sealed class SchoolDb(DbContextOptions<SchoolDb> options):DbContext(options){
 public DbSet<User> Users=>Set<User>(); public DbSet<Unit> Units=>Set<Unit>(); public DbSet<Asset> Assets=>Set<Asset>(); public DbSet<WorkOrder> WorkOrders=>Set<WorkOrder>();
 protected override void OnModelCreating(ModelBuilder b){b.Entity<User>().HasIndex(x=>x.Email).IsUnique();b.Entity<Unit>().HasIndex(x=>x.Code).IsUnique();b.Entity<Asset>().HasIndex(x=>new{x.UnitId,x.InventoryCode}).IsUnique();b.Entity<WorkOrder>().HasOne(x=>x.CreatedBy).WithMany().HasForeignKey(x=>x.CreatedById).OnDelete(DeleteBehavior.Restrict);b.Entity<WorkOrder>().HasOne(x=>x.AssignedTo).WithMany().HasForeignKey(x=>x.AssignedToId).OnDelete(DeleteBehavior.SetNull);}
}
public sealed class User{public Guid Id{get;set;}=Guid.NewGuid();public string FullName{get;set;}="";public string Email{get;set;}="";public string PasswordHash{get;set;}="";public string Role{get;set;}="Operator";public Guid? UnitId{get;set;}}
public sealed class Unit{public Guid Id{get;set;}=Guid.NewGuid();public string Name{get;set;}="";public string Code{get;set;}="";public string City{get;set;}="";public string State{get;set;}="";public bool IsActive{get;set;}=true;public List<Asset> Assets{get;set;}=[];public List<WorkOrder> WorkOrders{get;set;}=[];}
public sealed class Asset{public Guid Id{get;set;}=Guid.NewGuid();public Guid UnitId{get;set;}public Unit? Unit{get;set;}public string Name{get;set;}="";public string Category{get;set;}="";public string? InventoryCode{get;set;}public string? Location{get;set;}public string Condition{get;set;}="Good";public DateOnly? LastInspectionDate{get;set;}}
public sealed class WorkOrder{public Guid Id{get;set;}=Guid.NewGuid();public Guid UnitId{get;set;}public Unit? Unit{get;set;}public Guid? AssetId{get;set;}public Asset? Asset{get;set;}public Guid CreatedById{get;set;}public User? CreatedBy{get;set;}public Guid? AssignedToId{get;set;}public User? AssignedTo{get;set;}public string Title{get;set;}="";public string Description{get;set;}="";public string Category{get;set;}="General";public string Priority{get;set;}="Normal";public string Status{get;set;}="Open";public DateTime CreatedAtUtc{get;set;}=DateTime.UtcNow;public DateTime UpdatedAtUtc{get;set;}=DateTime.UtcNow;public DateTime? DueAtUtc{get;set;}public DateTime? ResolvedAtUtc{get;set;}}
public record LoginDto(string Email,string Password);
public record RegisterDto(string FullName,string Email,string Password,Guid? UnitId);
public record UnitDto(string Name,string Code,string City,string State);
public record AssetDto(Guid UnitId,string Name,string Category,string? InventoryCode,string? Location);
public record WorkOrderDto(Guid UnitId,Guid? AssetId,string Title,string Description,string Category,string Priority,DateTime? DueAtUtc);
public record WorkOrderUpdateDto(string Status,string Priority,Guid? AssignedToId);
[ApiController,Route("api/auth")]
public sealed class AuthController(SchoolDb db,IConfiguration cfg):ControllerBase{
 [HttpPost("login")] public async Task<IActionResult> Login(LoginDto d){var u=await db.Users.SingleOrDefaultAsync(x=>x.Email==d.Email.ToLower());if(u is null||!BCrypt.Net.BCrypt.Verify(d.Password,u.PasswordHash))return Unauthorized();return Ok(new{accessToken=Token(u),user=new{u.Id,u.FullName,u.Email,u.Role,u.UnitId}});}
 [HttpPost("register")] public async Task<IActionResult> Register(RegisterDto d){if(d.Password.Length<8)return BadRequest("A senha deve ter ao menos 8 caracteres.");var email=d.Email.Trim().ToLower();if(await db.Users.AnyAsync(x=>x.Email==email))return Conflict("E-mail já cadastrado.");var u=new User{FullName=d.FullName,Email=email,PasswordHash=BCrypt.Net.BCrypt.HashPassword(d.Password),UnitId=d.UnitId,Role="Operator"};db.Users.Add(u);await db.SaveChangesAsync();return Ok(new{accessToken=Token(u),user=new{u.Id,u.FullName,u.Email,u.Role}});}
 string Token(User u){var c=new[]{new Claim(ClaimTypes.NameIdentifier,u.Id.ToString()),new Claim(ClaimTypes.Name,u.FullName),new Claim(ClaimTypes.Email,u.Email),new Claim(ClaimTypes.Role,u.Role)};var sk=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!));return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(cfg["Jwt:Issuer"],cfg["Jwt:Audience"],c,expires:DateTime.UtcNow.AddHours(8),signingCredentials:new SigningCredentials(sk,SecurityAlgorithms.HmacSha256)));}
}
[ApiController,Route("api/units"),Authorize]
public sealed class UnitsController(SchoolDb db):ControllerBase{
 [HttpGet] public async Task<IActionResult> List([FromQuery]string? search){var q=db.Units.AsNoTracking();if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.Name.Contains(search)||x.Code.Contains(search)||x.City.Contains(search));return Ok(await q.OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name,x.Code,x.City,x.State,x.IsActive,Assets=x.Assets.Count,OpenOrders=x.WorkOrders.Count(w=>w.Status!="Resolved"&&w.Status!="Cancelled")}).ToListAsync());}
 [HttpPost,Authorize(Roles="Admin,Manager")] public async Task<IActionResult> Create(UnitDto d){var u=new Unit{Name=d.Name.Trim(),Code=d.Code.Trim().ToUpper(),City=d.City.Trim(),State=d.State.Trim().ToUpper()};db.Units.Add(u);await db.SaveChangesAsync();return Created($"/api/units/{u.Id}",u);}
 [HttpPatch("{id:guid}/status"),Authorize(Roles="Admin,Manager")] public async Task<IActionResult> Status(Guid id,[FromQuery]bool active){var u=await db.Units.FindAsync(id);if(u is null)return NotFound();u.IsActive=active;await db.SaveChangesAsync();return NoContent();}
}
[ApiController,Route("api/assets"),Authorize]
public sealed class AssetsController(SchoolDb db):ControllerBase{
 [HttpGet] public async Task<IActionResult> List([FromQuery]Guid? unitId,[FromQuery]string? condition){var q=db.Assets.AsNoTracking().Include(x=>x.Unit).AsQueryable();if(unitId.HasValue)q=q.Where(x=>x.UnitId==unitId);if(condition!=null)q=q.Where(x=>x.Condition==condition);return Ok(await q.Select(x=>new{x.Id,x.Name,x.Category,x.InventoryCode,x.Location,x.Condition,Unit=x.Unit!.Name,x.UnitId}).ToListAsync());}
 [HttpPost,Authorize(Roles="Admin,Manager")] public async Task<IActionResult> Create(AssetDto d){if(!await db.Units.AnyAsync(x=>x.Id==d.UnitId&&x.IsActive))return BadRequest("Unidade inválida ou inativa.");var a=new Asset{UnitId=d.UnitId,Name=d.Name,Category=d.Category,InventoryCode=d.InventoryCode,Location=d.Location};db.Assets.Add(a);await db.SaveChangesAsync();return Created("/api/assets",a);}
 [HttpPatch("{id:guid}/condition"),Authorize(Roles="Admin,Manager")] public async Task<IActionResult> Condition(Guid id,[FromQuery]string condition){if(!new[]{"Good","Attention","Maintenance","Unusable"}.Contains(condition))return BadRequest("Condição inválida.");var a=await db.Assets.FindAsync(id);if(a is null)return NotFound();a.Condition=condition;if(condition=="Good")a.LastInspectionDate=DateOnly.FromDateTime(DateTime.UtcNow);await db.SaveChangesAsync();return NoContent();}
}
[ApiController,Route("api/work-orders"),Authorize]
public sealed class WorkOrdersController(SchoolDb db):ControllerBase{
 [HttpGet] public async Task<IActionResult> List([FromQuery]Guid? unitId,[FromQuery]string? status,[FromQuery]string? priority){var q=db.WorkOrders.AsNoTracking().Include(x=>x.Unit).AsQueryable();if(unitId.HasValue)q=q.Where(x=>x.UnitId==unitId);if(status!=null)q=q.Where(x=>x.Status==status);if(priority!=null)q=q.Where(x=>x.Priority==priority);return Ok(await q.OrderByDescending(x=>x.CreatedAtUtc).Select(x=>new{x.Id,x.Title,x.Description,x.Category,x.Priority,x.Status,x.CreatedAtUtc,x.DueAtUtc,Unit=x.Unit!.Name,x.UnitId,x.AssetId,x.AssignedToId}).ToListAsync());}
 [HttpPost] public async Task<IActionResult> Create(WorkOrderDto d){if(!await db.Units.AnyAsync(x=>x.Id==d.UnitId&&x.IsActive))return BadRequest("Unidade inválida ou inativa.");if(d.AssetId.HasValue&&!await db.Assets.AnyAsync(x=>x.Id==d.AssetId&&x.UnitId==d.UnitId))return BadRequest("Ativo não pertence à unidade.");var id=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);var w=new WorkOrder{UnitId=d.UnitId,AssetId=d.AssetId,CreatedById=id,Title=d.Title,Description=d.Description,Category=d.Category,Priority=d.Priority,DueAtUtc=d.DueAtUtc};db.WorkOrders.Add(w);await db.SaveChangesAsync();return Created("/api/work-orders",new{w.Id,w.Title,w.Status,w.Priority});}
 [HttpPatch("{id:guid}")] public async Task<IActionResult> Update(Guid id,WorkOrderUpdateDto d){if(!new[]{"Open","InProgress","Waiting","Resolved","Cancelled"}.Contains(d.Status)||!new[]{"Low","Normal","High","Critical"}.Contains(d.Priority))return BadRequest("Status ou prioridade inválidos.");var w=await db.WorkOrders.FindAsync(id);if(w is null)return NotFound();w.Status=d.Status;w.Priority=d.Priority;w.AssignedToId=d.AssignedToId;w.UpdatedAtUtc=DateTime.UtcNow;w.ResolvedAtUtc=d.Status=="Resolved"?DateTime.UtcNow:null;await db.SaveChangesAsync();return NoContent();}
 [HttpGet("/api/overview/dashboard")] public async Task<IActionResult> Dashboard(){var q=db.WorkOrders.Where(x=>x.Status!="Resolved"&&x.Status!="Cancelled");return Ok(new{units=await db.Units.CountAsync(x=>x.IsActive),assets=await db.Assets.CountAsync(),openRequests=await q.CountAsync(),critical=await q.CountAsync(x=>x.Priority=="Critical"),overdue=await q.CountAsync(x=>x.DueAtUtc<DateTime.UtcNow&&x.DueAtUtc!=null),byStatus=await db.WorkOrders.GroupBy(x=>x.Status).Select(g=>new{status=g.Key,count=g.Count()}).ToListAsync(),byUnit=await q.GroupBy(x=>x.Unit!.Name).Select(g=>new{unit=g.Key,open=g.Count()}).OrderByDescending(x=>x.open).Take(10).ToListAsync()});}
}