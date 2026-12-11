using Microsoft.EntityFrameworkCore;
using VoiceErp.Domain.Common;
using VoiceErp.Domain.Entities;

namespace VoiceErp.Infrastructure.Persistence;

public class VoiceErpDbContext(DbContextOptions<VoiceErpDbContext> options) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Turn> Turns => Set<Turn>();
    public DbSet<AuditRecord> AuditRecords => Set<AuditRecord>();
    public DbSet<MemoryItem> MemoryItems => Set<MemoryItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        foreach (var entity in b.Model.GetEntityTypes())
        {
            b.Entity(entity.ClrType).Property(nameof(Entity.TenantId)).IsRequired();
            b.Entity(entity.ClrType).HasIndex(nameof(Entity.TenantId));
        }

        b.Entity<Tenant>().Property(x => x.Name).HasMaxLength(200);
        b.Entity<Branch>().Property(x => x.Name).HasMaxLength(200);
        b.Entity<AppUser>().Property(x => x.DisplayName).HasMaxLength(200);
        b.Entity<Turn>().Property(x => x.Utterance).HasMaxLength(4000);
        b.Entity<Turn>().Property(x => x.Answer).HasMaxLength(8000);
        b.Entity<AuditRecord>().Property(x => x.Hash).HasMaxLength(64);
        b.Entity<AuditRecord>().Property(x => x.PreviousHash).HasMaxLength(64);
        b.Entity<Conversation>().HasMany(c => c.Turns).WithOne().HasForeignKey(t => t.ConversationId);
    }
}
