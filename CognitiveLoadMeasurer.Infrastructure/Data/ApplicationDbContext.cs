
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.Infrastructure.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CognitiveLoadMeasurer.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IDatabasePathService dbPathService;

        public DbSet<Experiment> Experiments { get; set; }
        public DbSet<ExperimentTask> ExperimentTasks { get; set; }
        public DbSet<ParticipantExperiment> ParticipantExperiments { get; set; }
        public DbSet<Participant> Participants { get; set; }

        public DbSet<ParticipantTask> ParticipantTasks { get; set; }
        public DbSet<ParticipantTaskRecordedData> GazeDataFiles { get; set; }
        public DbSet<Researcher> Researchers { get; set; }
        public DbSet<ShapeImage> ShapeImages { get; set; }
        public DbSet<TaskConfiguration> Tasks { get; set; }
        public DbSet<TaskConfigurationShapeImage> TaskConfigurationShapeImages { get; set; }

        public DbSet<Visualization> Visualizations { get; set; }




        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IDatabasePathService dbPathService) : base(options)
        {
            this.dbPathService=dbPathService;
            //Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdateAt = DateTime.UtcNow;
                }
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
//#if DEBUG
            optionsBuilder.EnableSensitiveDataLogging();
//#endif
            if (!optionsBuilder.IsConfigured)
            {
                string dbPath = dbPathService.GetDatabasePath();
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
                // Disable to sql output in the debug output console
                //optionsBuilder.LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.None);
                optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);


            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Participant>()
                .ToTable("Participants")
                .HasOne<ParticipantExperiment>() // No navigation property on Participant
                .WithOne(pe => pe.Participant)
                .HasForeignKey<ParticipantExperiment>(pe => pe.ParticipantId)
                .OnDelete(DeleteBehavior.Cascade); 



            // Configure ParticipantExperiment relationships
            modelBuilder.Entity<ParticipantExperiment>()
                .ToTable("ParticipantExperiments")
                .HasOne(pe => pe.Experiment)  // ParticipantExperiment is for one Experiment
                .WithMany(e => e.ParticipantsInExperiment)  // An Experiment can have many ParticipantExperiments
                .HasForeignKey(pe => pe.ExperimentId)  // Foreign key in ParticipantExperiment
                .OnDelete(DeleteBehavior.Cascade);  // Deleting Experiment cascades to ParticipantExperiments

            modelBuilder.Entity<ParticipantExperiment>()
                .HasOne(pe => pe.Participant)  // ParticipantExperiment has one Participant
                .WithOne()  // No navigation property back from Participant to ParticipantExperiment
                .HasForeignKey<ParticipantExperiment>(pe => pe.ParticipantId)
                .OnDelete(DeleteBehavior.Cascade);  // Deleting ParticipantExperiment cascades to Participant


            modelBuilder.Entity<Experiment>()
                .ToTable("Experiments")
                .HasMany(e => e.ExperimentTasks) // Enable cascade delete for ExperimentTasks
                .WithOne(et => et.Experiment)
                .HasForeignKey(et => et.ExperimentId)
                .OnDelete(DeleteBehavior.Cascade); // This ensures related ExperimentTasks are deleted

            modelBuilder.Entity<Experiment>()
                .HasMany(e => e.ParticipantsInExperiment) // Enable cascade delete for ParticipantExperiments
                .WithOne(pe => pe.Experiment)
                .HasForeignKey(pe => pe.ExperimentId)
                .OnDelete(DeleteBehavior.Cascade); // This ensures related ParticipantExperiments are deleted


            modelBuilder.Entity<ExperimentTask>()
                .ToTable("ExperimentTasks")
                .HasOne(et => et.TaskConfiguration)
                .WithMany()
                .HasForeignKey(et => et.TaskConfigurationId)
                .OnDelete(DeleteBehavior.Cascade);





            modelBuilder.Entity<TaskConfigurationShapeImage>()
                .ToTable("TaskConfigurationShapeImages");
             //   .HasIndex(tcs => new { tcs.TaskConfigurationId, tcs.ShapeImageId }) // Ensure unique TaskConfigurationId, ShapeImageId pairs
            //    .IsUnique();


            // Configure relationship: TaskConfiguration -> TaskConfigurationShapeImage.
            modelBuilder.Entity<TaskConfigurationShapeImage>()
                .HasOne(tcs => tcs.TaskConfiguration)
                .WithMany(tc => tc.TaskConfigurationShapeImages)
                .HasForeignKey(tcs => tcs.TaskConfigurationId);

            // Configure relationship: ShapeImage -> TaskConfigurationShapeImage.
            modelBuilder.Entity<TaskConfigurationShapeImage>()
                .HasOne(tcs => tcs.ShapeImage)
                .WithMany() 
                .HasForeignKey(tcs => tcs.ShapeImageId);

            // Configure the required solution relationship.
            modelBuilder.Entity<TaskConfiguration>(entity =>
            {
                entity.HasOne(tc => tc.SolutionShapeImage)
                      .WithMany()  // A single ShapeImage can be used as the solution for many TaskConfigurations.
                      .HasForeignKey(tc => tc.SolutionShapeImageId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<ParticipantTask>()
                .ToTable("ParticipantTasks")
                .HasOne(pt => pt.ParticipantExperiment)
                .WithMany(pe => pe.ParticipantTasks)
                .HasForeignKey(pt => pt.ParticipantExperimentId)
                .OnDelete(DeleteBehavior.Cascade); // Ensure cascade delete for ParticipantTasks as well

            modelBuilder.Entity<ParticipantTask>()
                .HasOne(pt => pt.TaskConfiguration)
                .WithMany()
                .HasForeignKey(pt => pt.TaskConfigurationId);

            modelBuilder.Entity<ParticipantTask>()
                .HasOne(pt => pt.ParticipantTaskRecordedData)
                .WithOne(gf => gf.ParticipantTask)
                .HasForeignKey<ParticipantTaskRecordedData>(gf => gf.ParticipantTaskId)
                .OnDelete(DeleteBehavior.Cascade); // Optional: cascade delete

            modelBuilder.Entity<ParticipantTaskRecordedData>()
                .ToTable("ParticipantTaskRecordedDatasets"); 


            modelBuilder.Entity<Researcher>()
                .ToTable("Researchers")
                .HasMany(r => r.CreatedExperiments)
                .WithOne(e => e.Creator)
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.Cascade);


          

            modelBuilder.Entity<Visualization>().HasData(
                    new Visualization { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow, Name = "Gazepoints", Description = "Shows gaze points on the screen.", VisualizationType= VisualizationType.GazePoints },
                    new Visualization { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow, Name = "Heatmap", Description = "Displays heatmaps based on gaze density.", VisualizationType= VisualizationType.GazeHeatmap },
                    new Visualization { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow, Name = "Scanpath", Description = "Tracks scanpaths of gaze movements.", VisualizationType = VisualizationType.Scanpath }
            );

        }
    }
}


