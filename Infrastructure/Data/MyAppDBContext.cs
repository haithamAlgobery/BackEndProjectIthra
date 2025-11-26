using Domain.Models;
using Infrastructure.Roles;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class MyAppDBContext : IdentityDbContext<ModelUser>
    {
        public MyAppDBContext(DbContextOptions<MyAppDBContext> options) : base(options)
        {

            
        }


        public DbSet<Content> Contents { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Types> Types { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Registry> Registries { get; set; }
        public DbSet<Love> Loves { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<TypeReport> TypeReports { get; set; }

        public DbSet<Showing> showings { get; set; }
        public DbSet<DataInfo> DataInfos { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Files> Files { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ContentTag> ContentTags { get; set; }

        public DbSet<FileDownload> FilesDownload { get; set; }

        public DbSet<GlobalNotification> GlobalNotifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = RoleName.AdminId,
                    Name = RoleName.Admin,
                    NormalizedName = RoleName.Admin.ToUpper()
                },
                new IdentityRole
                {
                    Id = RoleName.ModeratorId,
                    Name = RoleName.Moderator,
                    NormalizedName = RoleName.Moderator.ToUpper()
                },
                new IdentityRole
                {
                    Id = RoleName.EditorId,
                    Name = RoleName.Editor,
                    NormalizedName = RoleName.Editor.ToUpper()
                },
                new IdentityRole
                {
                    Id = RoleName.UserId,
                    Name = RoleName.User,
                    NormalizedName = RoleName.User.ToUpper()
                }
            );

            //builder.Entity<Types>().HasData(
            //    new Types
            //    {
            //        Id=Guid.NewGuid(),
            //        Code="research",
            //        Title="بحث"
            //    },
            //     new Types
            //     {
            //         Id = Guid.NewGuid(),
            //         Code = "post",
            //         Title = "منشور"
            //     }

            //    );



            builder.Entity<Categories>()
                .HasOne<ModelUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ عدلناها لتفادي الخطأ

            builder.Entity<Content>()
                .HasOne<ModelUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Comment>()
                .HasOne<ModelUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Showing>()
                .HasOne<ModelUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Like>()
                .HasOne<ModelUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Report>()
                .HasOne<ModelUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Love>()
                .HasOne<ModelUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Registry>()
                .HasOne<ModelUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

           builder.Entity<FileDownload>()
           .HasOne<ModelUser>()
           .WithMany()
           .HasForeignKey(c => c.UserId)
           .OnDelete(DeleteBehavior.Restrict);



            //indexing
            builder.Entity<Categories>().HasIndex( c=> new {c.CategoryId,c.DateCreated});
            builder.Entity<Content>().HasIndex(c => new {c.DateCreate,c.UserId,c.CategoryId,c.TypeId });
            builder.Entity<Showing>().HasIndex( s=> new {s.ContentId });
            builder.Entity<Resource>().HasIndex(r => new {r.ContentId });
            builder.Entity<Report>().HasIndex( r=> new { r.ContentId,r.DateCreate});
            builder.Entity<Comment>().HasIndex( c=> new {c.ContentId,c.DateCreated });
            builder.Entity<Registry>().HasIndex(r => new { r.UserId,r.DateCreated});
            builder.Entity<Like>().HasIndex( l=> new {l.ContentId });
            builder.Entity<Love>().HasIndex( l=> new { l.ContentId,l.DateCreated});
            builder.Entity<FileDownload>().HasIndex(f => new {f.FileId });
            builder.Entity<Files>().HasIndex( f=> new {f.ContentId });
            builder.Entity<ContentTag>().HasIndex( ct=> new { ct.ContentId,ct.TagId});
            builder.Entity<GlobalNotification>().HasIndex( g=> new { g.DateCreated});















            builder.Entity<Categories>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Types>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Comment>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Content>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Registry>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Love>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Report>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<TypeReport>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Showing>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<DataInfo>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Like>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Resource>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Files>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<Tag>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<ContentTag>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<FileDownload>().Property(x => x.Id).HasDefaultValueSql("(newid())");
            builder.Entity<GlobalNotification>().Property(x => x.Id).HasDefaultValueSql("(newid())");


        }
    }
}
