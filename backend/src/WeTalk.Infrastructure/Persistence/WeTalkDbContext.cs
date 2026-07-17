using Microsoft.EntityFrameworkCore;
using WeTalk.Domain.Entities;

namespace WeTalk.Infrastructure.Persistence;

public sealed class WeTalkDbContext(DbContextOptions<WeTalkDbContext> options) : DbContext(options)
{
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var message = modelBuilder.Entity<Message>();
        message.ToTable("messages");
        message.HasKey(x => x.Id);
        message.Property(x => x.Sender).HasMaxLength(100).IsRequired();
        message.Property(x => x.Content).HasMaxLength(4000).IsRequired();
        message.Property(x => x.SentAt).IsRequired();
    }
}
