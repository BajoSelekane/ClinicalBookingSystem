using ClinicalBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicalBookingSystem.Data
{
    public class ClinicalContextDB : DbContext
    {
        public ClinicalContextDB(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Appointment> appointments { get; set; }
        public DbSet<TimeSlot> timeslots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //seed Patients data
            modelBuilder.Entity<Patient>().HasData(
                new Patient { Id = Guid.NewGuid(), Name = "Bill", IDNumber = 9007295057081,  Email ="John@yahoo.com", DateOfBirth = new DateTime(1990,07,29), Description ="Fever" },
                new Patient { Id = Guid.NewGuid(), Name = "Jamie", IDNumber = 8010295057085, Email = "Jamie@yahoo.com", DateOfBirth = new DateTime(1980,10,05), Description = "Check-up" },
                new Patient { Id = Guid.NewGuid(), Name = "Brian", IDNumber = 0012950570815, Email = "Brian@yahoo.com", DateOfBirth = new DateTime(2000,01,15) , Description = "Insulin" },
                new Patient { Id = Guid.NewGuid(), Name = "Elon", IDNumber = 01072950570828, Email = "Elon@yahoo.com", DateOfBirth = new DateTime(2010,11,28) , Description = "Cough" }

                );

            //seed Doctors data
            modelBuilder.Entity<Doctor>().HasData(
               new Doctor { Id = Guid.NewGuid(), Name ="DR Mathew ", Specialty = "General" , Email ="Mathew@Medicare.com"},
               new Doctor { Id = Guid.NewGuid(), Name = "DR Selekon ", Specialty = "Gynecologist", Email = "Selekon@Medicare.com" },
               new Doctor { Id = Guid.NewGuid(), Name = "DR Zeelensky ", Specialty = "Heart-Surgeon", Email = "Zeelensky@Gov.com" }
               );




            base.OnModelCreating(modelBuilder);
        }

        protected ClinicalContextDB()
        {
        }

       
    }
}
