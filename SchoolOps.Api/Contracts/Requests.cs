namespace SchoolOps.Api.Contracts;
public record LoginDto(string Email,string Password);
public record RegisterDto(string FullName,string Email,string Password,Guid? UnitId);
public record UnitDto(string Name,string Code,string City,string State);
public record AssetDto(Guid UnitId,string Name,string Category,string? InventoryCode,string? Location);
public record WorkOrderDto(Guid UnitId,Guid? AssetId,string Title,string Description,string Category,string Priority,DateTime? DueAtUtc);
public record WorkOrderUpdateDto(string Status,string Priority,Guid? AssignedToId);