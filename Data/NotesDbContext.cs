using Microsoft.EntityFrameworkCore; using NotesApi.Models;
namespace NotesApi.Data;
public class NotesDbContext(DbContextOptions<NotesDbContext> options) : DbContext(options) {
 public DbSet<AppUser> Users => Set<AppUser>(); public DbSet<Note> Notes => Set<Note>();
 protected override void OnModelCreating(ModelBuilder b) { b.Entity<AppUser>().HasIndex(x=>x.Email).IsUnique(); b.Entity<Note>().HasOne(x=>x.User).WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Cascade); }
}
