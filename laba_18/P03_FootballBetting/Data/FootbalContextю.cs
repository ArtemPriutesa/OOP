using Microsoft.EntityFrameworkCore;
using P03_FootballBetting.Data.Models;

namespace P03_FootballBetting.Data
{
    public class FootballBettingContext : DbContext
    {
        public FootballBettingContext()
        {
        }

        public FootballBettingContext(DbContextOptions options)
            : base(options)
        {
        }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<Town> Towns { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<PlayerStatistic> PlayerStatistics { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Bet> Bets { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=FootbalDataBase;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PlayerStatistic>()
                .HasKey(ps => new { ps.PlayerId, ps.GameId });
            modelBuilder.Entity<Team>()
                .HasOne(t => t.PrimaryKitColor)//одна команда має один основний колір форми
                .WithMany(c => c.PrimaryKitTeams)//один колір може бути у багатьох командах як основний
                .HasForeignKey(t => t.PrimaryKitColorId)//вказує який ключ є зовнішнім
                .OnDelete(DeleteBehavior.Restrict); 
            modelBuilder.Entity<Team>()
                .HasOne(t => t.SecondaryKitColor)//одна команда має один додатковий колір форми
                .WithMany(c => c.SecondaryKitTeams)//один колір може бути у багатьох командах як додатковий
                .HasForeignKey(t => t.SecondaryKitColorId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>()
                .HasOne(g => g.HomeTeam)//одна гра має одну домашню команду
                .WithMany(t => t.HomeGames)//одна команда може бути домашньою у багатьох іграх
                .HasForeignKey(g => g.HomeTeamId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Game>()
                .HasOne(g => g.AwayTeam)//одна гра має одну гостьову команду
                .WithMany(t => t.AwayGames)//одна команда може бути гостьовою у багатьох іграх
                .HasForeignKey(g => g.AwayTeamId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}