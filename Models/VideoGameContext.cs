using Microsoft.EntityFrameworkCore;

namespace Assignment_11._3_API.Models
{
    public class VideoGameContext : DbContext
    {
        public VideoGameContext(DbContextOptions<VideoGameContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VideoGame>().HasData(
                new VideoGame { ID = 1, Title = "Grounded", Developer = "Obsidian Entertainment", Publisher = "Xbox Game Studios", ReleaseYear = 2022 },
                new VideoGame { ID = 2, Title = "Remnant II", Developer = "Gunfire Games", Publisher = "Gearbox Publishing", ReleaseYear = 2023 },
                new VideoGame { ID = 3, Title = "Spelunky", Developer = "Mossmouth", Publisher = "Mossmouth", ReleaseYear = 2008 },
                new VideoGame { ID = 4, Title = "It Takes Two", Developer = "Hazelight Studios", Publisher = "Electronic Arts", ReleaseYear = 2021 }
                );
        }
        public DbSet<VideoGame> VideoGame { get; set; } = default!;
    }
}
