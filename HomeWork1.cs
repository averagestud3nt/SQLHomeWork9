using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;



internal class HomeWork1
{
    static void addData(Train data, ApplicationConcext db)
    {
        db.Database.EnsureCreated();
        db.Trains.Add(data);
        db.SaveChanges();
    }
    static void removeData(Train data, ApplicationConcext db)
    {
        db.Database.EnsureCreated();
        db.Trains.Remove(data);
        db.SaveChanges();
    }
    static Train[] getData(ApplicationConcext db)
    {
        db.Database.EnsureCreated();
        Train[] data = db.Trains.ToArray();
        return data;
    }

    static void modifyData(int id,ApplicationConcext db,
        string carrier = null, float mileage = -1, string technicalNumber = null,
        int year = -1, int month = -1, int day = -1, string managerPhoneNumber = null)
    {
        db.Database.EnsureCreated();
        Train data = db.Trains.FirstOrDefault(e => e.Id == id);
        if (data != null)
        { 
            if (carrier != null)
                data.Carrier = carrier;

            if (mileage != -1)
                data.Mileage = mileage;

            if (technicalNumber != null)
                data.TechnicalNumber = technicalNumber;

            if (managerPhoneNumber != null)
                data.ManagerPhoneNumber = managerPhoneNumber;

            if (year == -1 && month == -1 && day == -1)
            {
                DateOnly date = new DateOnly(data.RegistrationDate.Year, data.RegistrationDate.Month, data.RegistrationDate.Day);
                data.RegistrationDate = date;
            }
            else
            {
                if (year == -1)
                    year = data.RegistrationDate.Year;
                if (month == -1)
                    year = data.RegistrationDate.Month;
                if (day == -1)
                    year = data.RegistrationDate.Day;

                DateOnly date = new DateOnly(year, month, day);
                data.RegistrationDate = date;
            }
            db.Trains.Update(data);
            db.SaveChanges();
        }
    }

    static void Main(string[] args)
    {
        IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        string connectionString = config.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationConcext>();
        optionsBuilder.UseSqlServer(connectionString);

        using (ApplicationConcext db = new ApplicationConcext(optionsBuilder.Options))
        {
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            Train train1 = new Train("Something", 100, "12942", new DateOnly(2005, 1, 1), "12494");

            addData(train1, db);
            removeData(train1, db);
            addData(train1, db);
            var trains = getData(db);
            modifyData(1, db, default, 1000, default, 2004, 1, 4, default);
        }
    }
}

public class Train
{
    public int Id { get; set; }
    public string Carrier { get; set; }
    public float Mileage { get; set; }
    public string TechnicalNumber { get; set; }
    public DateOnly RegistrationDate { get; set; }
    public string ManagerPhoneNumber { get; set; }

    public Train (string carrier, float mileage, string technicalNumber, DateOnly registrationDate, string maganerPhoneNumber)
    {
        Carrier = carrier;
        Mileage = mileage;
        TechnicalNumber = technicalNumber;
        RegistrationDate = registrationDate;
        ManagerPhoneNumber = maganerPhoneNumber;
    }
}

class ApplicationConcext : DbContext
{
    public ApplicationConcext(DbContextOptions options) : base(options)
    {

    }
   
    public DbSet<Train> Trains { get; set; }
}