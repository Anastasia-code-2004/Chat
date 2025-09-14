using ChatApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatApi.Data
{
    public class ChatDbContext(DbContextOptions<ChatDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<RoomMember> RoomMembers { get; set; }
        public DbSet<RoomMessage> RoomMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Username).HasMaxLength(50).IsRequired(); ;
                entity.Property(u => u.DisplayName).HasMaxLength(100);
                entity.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired(); ;
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("NOW()").IsRequired();
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.Property(m => m.Text).HasMaxLength(2000).IsRequired();
                entity.Property(m => m.SentAt).HasDefaultValueSql("NOW()").IsRequired();

                entity.HasOne(m => m.FromUser)
                    .WithMany()
                    .HasForeignKey(m => m.FromUserId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                entity.HasOne(m => m.ToUser)
                    .WithMany()
                    .HasForeignKey(m => m.ToUserId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                entity.HasIndex(m => new { m.FromUserId, m.ToUserId, m.SentAt });
                entity.HasIndex(m => new { m.ToUserId, m.FromUserId, m.SentAt });
                entity.HasIndex(m => m.SentAt);
            });

            modelBuilder.Entity<ChatRoom>(entity =>
            {
                entity.Property(r => r.Name).HasMaxLength(100).IsRequired();
                entity.Property(r => r.Description).HasMaxLength(500);

                entity.HasOne(r => r.CreatedBy)
                    .WithMany()
                    .HasForeignKey(r => r.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RoomMember>(entity =>
            {
                entity.HasIndex(rm => new { rm.RoomId, rm.UserId }).IsUnique();

                entity.HasOne(rm => rm.Room)
                    .WithMany(r => r.Members)
                    .HasForeignKey(rm => rm.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(rm => rm.User)
                    .WithMany()
                    .HasForeignKey(rm => rm.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RoomMessage>(entity =>
            {
                entity.Property(rm => rm.Text).HasMaxLength(2000).IsRequired();

                entity.HasOne(rm => rm.Room)
                    .WithMany(r => r.Messages)
                    .HasForeignKey(rm => rm.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(rm => rm.User)
                    .WithMany()
                    .HasForeignKey(rm => rm.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(rm => new { rm.RoomId, rm.SentAt });
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}