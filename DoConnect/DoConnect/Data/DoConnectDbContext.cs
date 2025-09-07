using DoConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace DoConnect.Data
{
    public class DoConnectDbContext : DbContext // Ensure DoConnectDbContext inherits from DbContext
    {
        public DoConnectDbContext(DbContextOptions<DoConnectDbContext> options) : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<User> Users { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<QuestionImage> QuestionImages { get; set; }
        public DbSet<AnswerImage> AnswerImages { get; set; }
        public DbSet<QuestionLike> QuestionLikes { get; set; }
        public DbSet<AnswerLike> AnswerLikes { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    // Configure User relationships
        //    modelBuilder.Entity<Message>()
        //        .HasOne(m => m.SenderUser)
        //        .WithMany(u => u.SentMessages)
        //        .HasForeignKey(m => m.SenderId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<Message>()
        //        .HasOne(m => m.ReceiverUser)
        //        .WithMany(u => u.ReceivedMessages)
        //        .HasForeignKey(m => m.ReceiverId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    // Configure Report relationships
        //    modelBuilder.Entity<Report>()
        //        .HasOne(r => r.ReportedUser)
        //        .WithMany(u => u.ReportsReceived)
        //        .HasForeignKey(r => r.ReportedUserId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<Report>()
        //        .HasOne(r => r.ReportingUser)
        //        .WithMany(u => u.ReportsMade)
        //        .HasForeignKey(r => r.ReportingUserId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    // Configure unique constraints
        //    modelBuilder.Entity<User>()
        //        .HasIndex(u => u.Username)
        //        .IsUnique();

        //    modelBuilder.Entity<User>()
        //        .HasIndex(u => u.Email)
        //        .IsUnique();

        //    // Configure composite unique constraints for likes
        //    modelBuilder.Entity<QuestionLike>()
        //        .HasIndex(ql => new { ql.QuestionId, ql.UserId })
        //        .IsUnique();

        //    modelBuilder.Entity<AnswerLike>()
        //        .HasIndex(al => new { al.AnswerId, al.UserId })
        //        .IsUnique();

        //    modelBuilder.Entity<UserGroup>()
        //        .HasIndex(ug => new { ug.UserId, ug.GroupId })
        //        .IsUnique();
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User relationships for Messages
            modelBuilder.Entity<Message>()
                .HasOne(m => m.SenderUser)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.ReceiverUser)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Report relationships
            modelBuilder.Entity<Report>()
                .HasOne(r => r.ReportedUser)
                .WithMany(u => u.ReportsReceived)
                .HasForeignKey(r => r.ReportedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.ReportingUser)
                .WithMany(u => u.ReportsMade)
                .HasForeignKey(r => r.ReportingUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Question approval relationship
            modelBuilder.Entity<Question>()
                .HasOne(q => q.ApprovedByUser)
                .WithMany()
                .HasForeignKey(q => q.ApprovedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure Answer approval relationship
            modelBuilder.Entity<Answer>()
                .HasOne(a => a.ApprovedByUser)
                .WithMany()
                .HasForeignKey(a => a.ApprovedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure Report review relationship
            modelBuilder.Entity<Report>()
                .HasOne(r => r.ReviewedByUser)
                .WithMany()
                .HasForeignKey(r => r.ReviewedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure Group creation relationship
            modelBuilder.Entity<Group>()
                .HasOne(g => g.CreatedByUser)
                .WithMany()
                .HasForeignKey(g => g.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure unique constraints
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Configure composite unique constraints for likes
            modelBuilder.Entity<QuestionLike>()
                .HasIndex(ql => new { ql.QuestionId, ql.UserId })
                .IsUnique();

            modelBuilder.Entity<AnswerLike>()
                .HasIndex(al => new { al.AnswerId, al.UserId })
                .IsUnique();

            modelBuilder.Entity<UserGroup>()
                .HasIndex(ug => new { ug.UserId, ug.GroupId })
                .IsUnique();


        }
    }
}
