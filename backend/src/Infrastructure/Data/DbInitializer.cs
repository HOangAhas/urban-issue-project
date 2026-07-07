using Microsoft.EntityFrameworkCore;
using UrbanIssue.Domain.Entities;
using UrbanIssue.Infrastructure.Auth;

namespace UrbanIssue.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, bool allowSeedReset = false)
    {
        // Check if database needs a reset from HCMC to Hanoi coordinates
        if (allowSeedReset && await context.Database.CanConnectAsync())
        {
            var hasBd = await context.Areas.AnyAsync(a => a.Name == "Quận Ba Đình");
            if (!hasBd && await context.Areas.AnyAsync())
            {
                // We have old seeded data (like Quận 1), let's clear it
                await context.Database.EnsureDeletedAsync();
            }
        }

        // Migrate database automatically
        await context.Database.MigrateAsync();

        // 1. Seed Roles
        if (!await context.Roles.AnyAsync())
        {
            var roles = new List<Role>
            {
                new Role { Id = 1, Name = "Admin", Description = "Quản trị viên hệ thống", IsSystem = true },
                new Role { Id = 2, Name = "DepartmentStaff", Description = "Cán bộ xử lý sự cố của phòng ban", IsSystem = true },
                new Role { Id = 3, Name = "Citizen", Description = "Công dân báo cáo sự cố", IsSystem = true }
            };

            await context.Roles.AddRangeAsync(roles);
            
            if (context.Database.IsSqlServer())
            {
                await context.Database.OpenConnectionAsync();
                try
                {
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Roles ON");
                    await context.SaveChangesAsync();
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Roles OFF");
                }
                finally
                {
                    await context.Database.CloseConnectionAsync();
                }
            }
            else
            {
                await context.SaveChangesAsync();
            }
        }

        // 2. Seed Categories (10 detailed categories)
        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Ổ gà, sụt lún đường bộ", Description = "Các sự cố hư hỏng mặt đường nhựa, ổ gà sâu, vỉa hè nứt vỡ...", IsActive = true },
                new Category { Id = 2, Name = "Đèn chiếu sáng đô thị hỏng", Description = "Các sự cố đèn đường công cộng tắt, nhấp nháy hoặc hỏng cột đèn...", IsActive = true },
                new Category { Id = 3, Name = "Rác thải sinh hoạt ùn ứ", Description = "Khu vực tập kết rác thải tự phát lâu ngày, bốc mùi hôi thối...", IsActive = true },
                new Category { Id = 4, Name = "Cống thoát nước bị nghẹt", Description = "Cống thoát nước ven đường bị bùn đất rác thải bít kín gây tắc nghẽn...", IsActive = true },
                new Category { Id = 5, Name = "Hố ga mất nắp nguy hiểm", Description = "Hố ga bị mất nắp hoặc nắp đậy bị sập bể cực kỳ nguy hiểm cho giao thông...", IsActive = true },
                new Category { Id = 6, Name = "Cây xanh gãy đổ, nghiêng", Description = "Cây xanh đô thị bị gãy đổ chắn đường hoặc nghiêng lớn có nguy cơ đổ sau bão...", IsActive = true },
                new Category { Id = 7, Name = "Đường phố ngập úng cục bộ", Description = "Tình trạng úng ngập nước sâu cục bộ trên đường giao thông sau cơn mưa lớn...", IsActive = true },
                new Category { Id = 8, Name = "Dây cáp điện/viễn thông chùng võng", Description = "Dây cáp viễn thông hoặc dây điện đứt chùng võng sa thấp nguy hiểm...", IsActive = true },
                new Category { Id = 9, Name = "Đèn tín hiệu giao thông hỏng", Description = "Hệ thống đèn giao thông xanh đỏ tại ngã tư bị mất tín hiệu hoặc chập chờn...", IsActive = true },
                new Category { Id = 10, Name = "Lấn chiếm vỉa hè trái phép", Description = "Các hành vi buôn bán kinh doanh hoặc đậu đỗ xe lấn chiếm vỉa hè đi bộ...", IsActive = true }
            };

            await context.Categories.AddRangeAsync(categories);
            
            if (context.Database.IsSqlServer())
            {
                await context.Database.OpenConnectionAsync();
                try
                {
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Categories ON");
                    await context.SaveChangesAsync();
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Categories OFF");
                }
                finally
                {
                    await context.Database.CloseConnectionAsync();
                }
            }
            else
            {
                await context.SaveChangesAsync();
            }
        }

        // 3. Seed Areas (12 Districts of Hanoi)
        if (!await context.Areas.AnyAsync())
        {
            var areas = new List<Area>
            {
                new Area { Id = 1, Name = "Quận Ba Đình", Code = "HN-BD", IsActive = true },
                new Area { Id = 2, Name = "Quận Hoàn Kiếm", Code = "HN-HK", IsActive = true },
                new Area { Id = 3, Name = "Quận Tây Hồ", Code = "HN-TH", IsActive = true },
                new Area { Id = 4, Name = "Quận Long Biên", Code = "HN-LB", IsActive = true },
                new Area { Id = 5, Name = "Quận Cầu Giấy", Code = "HN-CG", IsActive = true },
                new Area { Id = 6, Name = "Quận Đống Đa", Code = "HN-DD", IsActive = true },
                new Area { Id = 7, Name = "Quận Hai Bà Trưng", Code = "HN-HBT", IsActive = true },
                new Area { Id = 8, Name = "Quận Hoàng Mai", Code = "HN-HM", IsActive = true },
                new Area { Id = 9, Name = "Quận Thanh Xuân", Code = "HN-TX", IsActive = true },
                new Area { Id = 10, Name = "Quận Nam Từ Liêm", Code = "HN-NTL", IsActive = true },
                new Area { Id = 11, Name = "Quận Bắc Từ Liêm", Code = "HN-BTL", IsActive = true },
                new Area { Id = 12, Name = "Quận Hà Đông", Code = "HN-HD", IsActive = true }
            };

            await context.Areas.AddRangeAsync(areas);
            
            if (context.Database.IsSqlServer())
            {
                await context.Database.OpenConnectionAsync();
                try
                {
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Areas ON");
                    await context.SaveChangesAsync();
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Areas OFF");
                }
                finally
                {
                    await context.Database.CloseConnectionAsync();
                }
            }
            else
            {
                await context.SaveChangesAsync();
            }
        }

        // 4. Seed Departments
        if (!await context.Departments.AnyAsync())
        {
            var departments = new List<Department>
            {
                new Department { Id = 1, Name = "Công ty Cổ phần Chiếu sáng Đô thị Hà Nội", Description = "Xử lý sự cố hệ thống đèn chiếu sáng và đèn tín hiệu công cộng", IsActive = true },
                new Department { Id = 2, Name = "Công ty TNHH MTV Thoát nước Hà Nội", Description = "Thông cống nghẹt, xử lý úng ngập và sửa chữa nắp hố ga đô thị", IsActive = true },
                new Department { Id = 3, Name = "Công ty Môi trường Đô thị Hà Nội (URENCO)", Description = "Thu dọn rác thải sinh hoạt ùn ứ và dọn dẹp vệ sinh môi trường", IsActive = true },
                new Department { Id = 4, Name = "Ban Quản lý Duy tu Hạ tầng Giao thông Hà Nội", Description = "Vá đường nhựa sụt lún, sửa chữa vỉa hè và cọc tiêu rào chắn đường bộ", IsActive = true },
                new Department { Id = 5, Name = "Công ty TNHH MTV Công viên Cây xanh Hà Nội", Description = "Cắt tỉa cành cây, giải phóng cây đổ chắn ngang đường gây cản trở giao thông", IsActive = true }
            };

            await context.Departments.AddRangeAsync(departments);

            if (context.Database.IsSqlServer())
            {
                await context.Database.OpenConnectionAsync();
                try
                {
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Departments ON");
                    await context.SaveChangesAsync();
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Departments OFF");
                }
                finally
                {
                    await context.Database.CloseConnectionAsync();
                }
            }
            else
            {
                await context.SaveChangesAsync();
            }
        }

        // 5. Seed Routing Rules for automatic assignment by category and area
        if (!await context.RoutingRules.AnyAsync())
        {
            var areaIds = await context.Areas
                .Where(a => a.IsActive)
                .Select(a => a.Id)
                .ToListAsync();

            var categoryIds = await context.Categories
                .Where(c => c.IsActive)
                .Select(c => c.Id)
                .ToListAsync();

            var rules = new List<RoutingRule>();
            foreach (var areaId in areaIds)
            {
                foreach (var categoryId in categoryIds)
                {
                    var departmentId = GetDefaultDepartmentId(categoryId);
                    if (departmentId.HasValue)
                    {
                        rules.Add(new RoutingRule
                        {
                            AreaId = areaId,
                            CategoryId = categoryId,
                            DepartmentId = departmentId.Value,
                            PriorityOrder = 1,
                            IsActive = true
                        });
                    }
                }
            }

            await context.RoutingRules.AddRangeAsync(rules);
        }

        // 6. Seed Test Users (Admin & Staff) for authentication testing
        if (!await context.Users.AnyAsync(u => u.Email == "admin@gmail.com"))
        {
            var adminUser = new User
            {
                FullName = "Quản trị viên Hệ thống",
                Email = "admin@gmail.com",
                PasswordHash = PasswordHasher.HashPassword("Admin123!"),
                RoleId = 1, // Admin
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            await context.Users.AddAsync(adminUser);
        }

        if (!await context.Users.AnyAsync(u => u.Email == "staff@gmail.com"))
        {
            var staffUser = new User
            {
                FullName = "Cán bộ Giao thông HN",
                Email = "staff@gmail.com",
                PasswordHash = PasswordHasher.HashPassword("Staff123!"),
                RoleId = 2, // DepartmentStaff
                DepartmentId = 4, // Ban Quản lý Duy tu Hạ tầng Giao thông Hà Nội
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            await context.Users.AddAsync(staffUser);
        }

        await context.SaveChangesAsync();
    }

    private static int? GetDefaultDepartmentId(int categoryId)
    {
        return categoryId switch
        {
            1 or 10 => 4,
            2 or 8 or 9 => 1,
            3 => 3,
            4 or 5 or 7 => 2,
            6 => 5,
            _ => null
        };
    }
}
