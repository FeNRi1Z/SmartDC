using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models;

namespace backend.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
        : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                // 1) ตั้ง default UUID ให้ property ชื่อ "id" (type Guid)
                var idProp = entityType.FindProperty("id");
                if (idProp != null && idProp.ClrType == typeof(Guid))
                {
                    // ต้องมี extension pgcrypto หรือใช้ uuid-ossp แทน (ดูหมายเหตุด้านล่าง)
                    idProp.SetDefaultValueSql("gen_random_uuid()");
                }

                // 2) บังคับ DateTime => timestamp without time zone
                foreach (var prop in entityType.GetProperties())
                {
                    if (prop.ClrType == typeof(DateTime)  || prop.ClrType == typeof(DateTime?))
                    {
                        prop.SetColumnType("timestamp without time zone");

                        // ตั้ง default CURRENT_TIMESTAMP สำหรับฟิลด์ที่ต้องการ
                        if (prop.Name == "created_at" || prop.Name == "updated_at" || prop.Name == "timestamp")
                        {
                            prop.SetDefaultValueSql("CURRENT_TIMESTAMP");
                        }
                    }
                }
            }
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

    }
}