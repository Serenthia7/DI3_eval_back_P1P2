using Microsoft.EntityFrameworkCore;
using QuestService.Domain.Entities;

namespace QuestService.Infrastructure.Persistence;

public class QuestDbContext : DbContext
{
    public QuestDbContext(DbContextOptions<QuestDbContext> options)
        : base(options)
    {
    }

    public DbSet<InboxState> InboxStates { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Quest>(entity =>
        {
            entity.ToTable("Quest");
            
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Code)
                .HasMaxLength(5);
            
            entity.HasIndex(e => e.Code)
                .IsUnique();
        });
        
        modelBuilder.Entity<PlayerQuest>(entity =>
        {
            entity.ToTable("PlayerQuest");
            
            entity.HasKey(e => e.Id);
        
            entity.HasOne(e => e.Quest)
                .WithMany() 
                .HasForeignKey(e => e.QuestId)
                .OnDelete(DeleteBehavior.Cascade);
        
            // /!\ 1 état par joueur/quête
            entity.HasIndex(e => new { e.PlayerId, e.QuestId }).IsUnique();
            entity.Property(e => e.UpdatedAt);
        });

        modelBuilder.Entity<InboxState>(entity =>
        {
            entity.ToTable("InboxStates");
            entity.HasKey(e => e.EventId);
            entity.Property(e => e.EventType);
            entity.Property(e => e.ConsumerType);
            entity.Property(e => e.ProcessedAt);
        });
        
        base.OnModelCreating(modelBuilder);
    }
}