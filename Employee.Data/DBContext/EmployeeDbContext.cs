using Microsoft.EntityFrameworkCore;
using Employee.Data.Models;

namespace Employee.Data.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(
            DbContextOptions<EmployeeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee1> Employees { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<PasswordResetOtp> PasswordResetOtps { get; set; }

        public DbSet<LeaveRequest> LeaveRequests { get; set; }


        // SALES TARGET MANAGEMENT
        public DbSet<SalesTarget> SalesTargets { get; set; }

        public DbSet<SalesRecord> SalesRecords { get; set; }

        public DbSet<IncentiveRule> IncentiveRules { get; set; }

        public DbSet<EmployeeIncentive> EmployeeIncentives { get; set; }

        public DbSet<IncentivePayment> IncentivePayments { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USER TABLE
            modelBuilder.Entity<User>().ToTable("TblUsers");

            modelBuilder.Entity<User>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<User>()
                .Property(x => x.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(x => x.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(x => x.Role)
                .HasMaxLength(50)
                .HasDefaultValue("Employee");

            modelBuilder.Entity<User>()
                .Property(x => x.Department)
                .HasMaxLength(100)
                .IsRequired(false);

            modelBuilder.Entity<User>()
                .Property(x => x.Team)
                .HasMaxLength(100)
                .IsRequired(false);

            modelBuilder.Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique();

           
            modelBuilder.Entity<User>()
    .Property(x => x.TotalLeaves)
    .HasDefaultValue(0.00m);


            modelBuilder.Entity<User>()
    .Property(x => x.LastLeaveCreditMonth)
    .HasDefaultValue(0);

            modelBuilder.Entity<User>()
                .Property(x => x.LastLeaveCreditYear)
                .HasDefaultValue(0);

            modelBuilder.Entity<User>()
    .Property(x => x.CreatedAt)
    .HasColumnType("datetime")
    .IsRequired();



            modelBuilder.Entity<User>()
    .Property(x => x.LastLeaveCreditDate)
    .HasColumnType("datetime")
    .IsRequired(false);





            modelBuilder.Entity<User>()
                .Property(x => x.LeaveYear)
                .HasDefaultValue(DateTime.Now.Year);
            



            // EMPLOYEE TABLE
            modelBuilder.Entity<Employee1>().ToTable("Employees");

            modelBuilder.Entity<Employee1>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Employee1>()
                .Property(x => x.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<Employee1>()
                .Property(x => x.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<Employee1>()
                .Property(x => x.Department)
                .HasMaxLength(100);

            modelBuilder.Entity<Employee1>()
                .Property(x => x.Team)
                .HasMaxLength(100)
                .IsRequired(false);

            modelBuilder.Entity<Employee1>()
                .Property(x => x.Salary)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Employee1>()
                .Property(x => x.CreatedAt)
                .HasColumnType("datetime");

            modelBuilder.Entity<Employee1>()
                .Property(x => x.UpdatedAt)
                .HasColumnType("datetime");

            modelBuilder.Entity<Employee1>()
                .Property(x => x.CreatedBy);    

            modelBuilder.Entity<Employee1>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee1>()
                .HasOne(x => x.Manager)
                .WithMany(x => x.Employees)
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee1>()
                 .HasOne<User>()
                 .WithMany()
                 .HasForeignKey(x => x.LoginUserId)
                 .OnDelete(DeleteBehavior.Restrict);

            // USER SELF-RELATIONSHIPS
            modelBuilder.Entity<User>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // PASSWORD RESET OTP TABLE
            modelBuilder.Entity<PasswordResetOtp>()
                .ToTable("PasswordResetOtps");

            modelBuilder.Entity<PasswordResetOtp>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<PasswordResetOtp>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PasswordResetOtp>()
                .HasIndex(x => x.UserId);

            modelBuilder.Entity<PasswordResetOtp>()
                .Property(x => x.OtpHash)
                .IsRequired()
                .HasMaxLength(64);



            // LEAVE REQUEST TABLE
            modelBuilder.Entity<LeaveRequest>()
                .ToTable("TblLeaveRequests");

            modelBuilder.Entity<LeaveRequest>()
                .HasKey(x => x.Id);


            modelBuilder.Entity<LeaveRequest>()
    .Property(x => x.LeaveDays)
    .IsRequired();

            modelBuilder.Entity<LeaveRequest>()
                .Property(x => x.BeforeLeave)
                .IsRequired();

            modelBuilder.Entity<LeaveRequest>()
                .Property(x => x.AfterLeave)
                .IsRequired();

            modelBuilder.Entity<LeaveRequest>()
                .Property(x => x.LeaveYear)
                .IsRequired();


            // Employee relationship
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Applicant relationship (Employee, HR, Manager, Technical)
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(x => x.ApplicantUser)
                .WithMany()
                .HasForeignKey(x => x.ApplicantUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Reviewer relationship (HR, Manager, Admin, etc.)
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(x => x.ReviewerUser)
                .WithMany()
                .HasForeignKey(x => x.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict);





            // SALES TARGET TABLE

            modelBuilder.Entity<SalesTarget>()
                .ToTable("TblSalesTargets");

            modelBuilder.Entity<SalesTarget>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<SalesTarget>()
                .Property(x => x.TargetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SalesTarget>()
                .Property(x => x.IncentiveRatePerDollar)
                .HasPrecision(18, 2);

            // One target per employee per month
            modelBuilder.Entity<SalesTarget>()
                .HasIndex(x => new
                {
                    x.EmployeeId,
                    x.Month,
                    x.Year
                })
                .IsUnique();

            // Employee relationship
            modelBuilder.Entity<SalesTarget>()
                .HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Manager relationship - User.Id
            modelBuilder.Entity<SalesTarget>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);


            // SALES RECORD TABLE
            modelBuilder.Entity<SalesRecord>()
                .ToTable("TblSalesRecords");

            modelBuilder.Entity<SalesRecord>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<SalesRecord>()
                .Property(x => x.SalesAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SalesRecord>()
                .HasOne(x => x.SalesTarget)
                .WithMany(x => x.SalesRecords)
                .HasForeignKey(x => x.SalesTargetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SalesRecord>()
                .HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // User who entered the sale
            modelBuilder.Entity<SalesRecord>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.EnteredByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Manager who verified the sale
            modelBuilder.Entity<SalesRecord>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.VerifiedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // INCENTIVE RULE TABLE

            modelBuilder.Entity<IncentiveRule>()
                .ToTable("IncentiveRules");

            modelBuilder.Entity<IncentiveRule>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<IncentiveRule>()
                .Property(x => x.RatePerDollar)
                .HasPrecision(18, 2);

            // EMPLOYEE INCENTIVE TABLE

            modelBuilder.Entity<EmployeeIncentive>()
                .ToTable("EmployeeIncentives");

            modelBuilder.Entity<EmployeeIncentive>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<EmployeeIncentive>()
                .Property(x => x.TargetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EmployeeIncentive>()
                .Property(x => x.TotalSales)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EmployeeIncentive>()
                .Property(x => x.ExtraSales)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EmployeeIncentive>()
                .Property(x => x.IncentiveRate)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EmployeeIncentive>()
                .Property(x => x.IncentiveAmount)
                .HasPrecision(18, 2);

            // One incentive calculation per target
            modelBuilder.Entity<EmployeeIncentive>()
                .HasIndex(x => x.SalesTargetId)
                .IsUnique();

            modelBuilder.Entity<EmployeeIncentive>()
                .HasOne<SalesTarget>()
                .WithMany()
                .HasForeignKey(x => x.SalesTargetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmployeeIncentive>()
                .HasOne<Employee1>()
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmployeeIncentive>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.ApprovedByManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // INCENTIVE PAYMENT TABLE

            modelBuilder.Entity<IncentivePayment>()
                .ToTable("IncentivePayments");

            modelBuilder.Entity<IncentivePayment>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<IncentivePayment>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<IncentivePayment>()
                .HasOne<EmployeeIncentive>()
                .WithMany()
                .HasForeignKey(x => x.EmployeeIncentiveId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IncentivePayment>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.PaidByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}







