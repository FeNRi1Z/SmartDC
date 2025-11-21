using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Data
{
   public class DataContext : DbContext
   {
      public DataContext(DbContextOptions<DataContext> options) : base(options)
      {

      }

      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         base.OnModelCreating(modelBuilder);

         foreach (var entityType in modelBuilder.Model.GetEntityTypes())
         {
            var idProp = entityType.FindProperty("id");
            if (idProp != null && idProp.ClrType == typeof(Guid))
            {
               idProp.SetDefaultValueSql("gen_random_uuid()");
            }

            foreach (var prop in entityType.GetProperties())
            {
               if (prop.ClrType == typeof(DateTime) || prop.ClrType == typeof(DateTime?))
               {
                  prop.SetColumnType("timestamp without time zone");

                  if (prop.Name == "created_at" || prop.Name == "updated_at" || prop.Name == "timestamp")
                  {
                     prop.SetDefaultValueSql("CURRENT_TIMESTAMP");
                  }
               }
            }

            modelBuilder.Entity<SensorData>(entity =>
            {
               entity.HasKey(e => new { e.id, e.timestamp });
               entity.HasIndex(e => e.timestamp);
            });
         }

         modelBuilder.Entity<SensorAnomalyWindows>(entity =>
         {
            entity.HasIndex(e => e.timestamp);
            entity.HasOne(e => e.anomaly_event_)
                  .WithMany()
                  .OnDelete(DeleteBehavior.Cascade);
         });
      }

      public DbSet<AlertUser> AlertUsers => Set<AlertUser>();
      public DbSet<ClientEmails> ClientEmails => Set<ClientEmails>();
      public DbSet<Equipments> Equipments => Set<Equipments>();
      public DbSet<EquipmentTypes> EquipmentTypes => Set<EquipmentTypes>();
      public DbSet<EventTypes> EventTypes => Set<EventTypes>();
      public DbSet<FetchingInterval> FetchingInterval => Set<FetchingInterval>();
      public DbSet<RackPackages> RackPackages => Set<RackPackages>();
      public DbSet<Racks> Racks => Set<Racks>();
      public DbSet<ReportSchedules> ReportSchedules => Set<ReportSchedules>();
      public DbSet<ReportTemplate> ReportTemplate => Set<ReportTemplate>();
      public DbSet<ResourceUsage> ResourceUsages => Set<ResourceUsage>();
      public DbSet<Rooms> Rooms => Set<Rooms>();
      public DbSet<SelfServiceEvents> SelfServiceEvents => Set<SelfServiceEvents>();
      public DbSet<SensorData> SensorData => Set<SensorData>();
      public DbSet<SensorEvents> SensorEvents => Set<SensorEvents>();
      public DbSet<Sensors> Sensors => Set<Sensors>();
      public DbSet<SensorTypes> SensorTypes => Set<SensorTypes>();
      public DbSet<ServicePackages> ServicePackages => Set<ServicePackages>();
      public DbSet<ServiceTypes> ServiceTypes => Set<ServiceTypes>();
      public DbSet<Users> Users => Set<Users>();
      public DbSet<SensorAnomalyWindows> SensorAnomalyWindows => Set<SensorAnomalyWindows>();
   }
}