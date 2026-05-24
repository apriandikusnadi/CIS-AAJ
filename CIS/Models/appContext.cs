using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CIS.Models;

public partial class appContext : DbContext
{
    public appContext()
    {
    }

    public appContext(DbContextOptions<appContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApvHistory> ApvHistories { get; set; }

    public virtual DbSet<ApvPosition> ApvPositions { get; set; }

    public virtual DbSet<Blending> Blendings { get; set; }

    public virtual DbSet<BlendingParameter> BlendingParameters { get; set; }

    public virtual DbSet<Buyer> Buyers { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<FlowDetail> FlowDetails { get; set; }

    public virtual DbSet<FlowHeader> FlowHeaders { get; set; }

    public virtual DbSet<FlowName> FlowNames { get; set; }

    public virtual DbSet<MasterMethod> MasterMethods { get; set; }

    public virtual DbSet<MasterParameter> MasterParameters { get; set; }

    public virtual DbSet<MasterSpec> MasterSpecs { get; set; }

    public virtual DbSet<MasterUnit> MasterUnits { get; set; }

    public virtual DbSet<MenuItem> MenuItems { get; set; }

    public virtual DbSet<Mesin> Mesins { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductParameter> ProductParameters { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Site> Sites { get; set; }

    public virtual DbSet<SoAttachment> SoAttachments { get; set; }

    public virtual DbSet<SoRevHistory> SoRevHistories { get; set; }

    public virtual DbSet<Sodetail> Sodetails { get; set; }

    public virtual DbSet<Soheader> Soheaders { get; set; }

    public virtual DbSet<Trading> Tradings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRoleDt> UserRoleDts { get; set; }

    public virtual DbSet<UserRoleHd> UserRoleHds { get; set; }

    public virtual DbSet<UserTask> UserTasks { get; set; }

    public virtual DbSet<VFlowDetail> VFlowDetails { get; set; }

    public virtual DbSet<VFlowHeader> VFlowHeaders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        if (!optionsBuilder.IsConfigured)
        {

#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.

            //optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=CIS-AAJ;uid=sa;pwd=123456");

            optionsBuilder.UseSqlServer(configuration.GetConnectionString("ApplicationDB"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApvHistory>(entity =>
        {
            entity.ToTable("ApvHistory");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApvDate).HasColumnType("datetime");
            entity.Property(e => e.ApvStatus)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasComment("A=Approve, R=Reject, C=Cancel");
            entity.Property(e => e.Comment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.FlowHdId).HasComment("Id from FlowHeader");
            entity.Property(e => e.RequestId).HasComment("dari pengajuan SO atau COA");
        });

        modelBuilder.Entity<ApvPosition>(entity =>
        {
            entity.ToTable("ApvPosition");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Flag)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasComment("Singkatan penamaan saja");
            entity.Property(e => e.Note)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Keterangan");
            entity.Property(e => e.PosName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasComment("Position Name: Originator, HOD, dll");
        });

        modelBuilder.Entity<Blending>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_QCBlending");

            entity.ToTable("Blending");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete).HasDefaultValue(false);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Sohid).HasColumnName("SOHId");
        });

        modelBuilder.Entity<BlendingParameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BlendingSpec");

            entity.ToTable("BlendingParameter");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BlendingId).HasComment("Id From Tabel Blending");
            entity.Property(e => e.ParamId).HasComment("Id From Tabel Master Parameter");
            entity.Property(e => e.Result)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Buyer>(entity =>
        {
            entity.ToTable("Buyer");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BuyerName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasComment("Soft delete");
            entity.Property(e => e.Location)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Department");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DeptName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasComment("Soft Delete");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FlowDetail>(entity =>
        {
            entity.ToTable("FlowDetail");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.FlowHd).WithMany(p => p.FlowDetails)
                .HasForeignKey(d => d.FlowHdId)
                .HasConstraintName("FK_FlowDetail_FlowHeader");

            entity.HasOne(d => d.User).WithMany(p => p.FlowDetails)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_FlowDetail_Users");
        });

        modelBuilder.Entity<FlowHeader>(entity =>
        {
            entity.ToTable("FlowHeader");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApvPositionId).HasComment("from tabel ApvPosition");
            entity.Property(e => e.FlowNameId).HasComment("Type name nya: SO, COA.     SO = MKT_ORG - FC.        COA = LAB_ORG - LAB_HOD - MKT_ORG - MKT_HOD  dari tbl FlowName");

            entity.HasOne(d => d.ApvPosition).WithMany(p => p.FlowHeaders)
                .HasForeignKey(d => d.ApvPositionId)
                .HasConstraintName("FK_FlowHeader_ApvPosition");

            entity.HasOne(d => d.FlowName).WithMany(p => p.FlowHeaders)
                .HasForeignKey(d => d.FlowNameId)
                .HasConstraintName("FK_FlowHeader_FlowName");
        });

        modelBuilder.Entity<FlowName>(entity =>
        {
            entity.ToTable("FlowName");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FlowName1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("Flow Name: SO, COA")
                .HasColumnName("FlowName");
            entity.Property(e => e.Note)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterMethod>(entity =>
        {
            entity.ToTable("MasterMethod");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete).HasDefaultValue(false);
            entity.Property(e => e.Method)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("Methode: AOCS Te 1a-64, AOCS Tg 1a-64, AOCS Db 10-48, Karl Fischer, Dll");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Note)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterParameter>(entity =>
        {
            entity.ToTable("MasterParameter");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasComment("Soft Delete");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Note)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Parameter)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Nama Parameter: Acid, Iodine Value, Titer, Moisture, Colour, Fatty Acid, Dll");
        });

        modelBuilder.Entity<MasterSpec>(entity =>
        {
            entity.ToTable("MasterSpec");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete).HasDefaultValue(false);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Note)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SpecName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterUnit>(entity =>
        {
            entity.ToTable("MasterUnit");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete).HasDefaultValue(false);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Note)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ItemMenu)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MainMenu)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sorting).HasComment("For Sorting of View Menu");
        });

        modelBuilder.Entity<Mesin>(entity =>
        {
            entity.ToTable("Mesin");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.MesinName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Note).HasMaxLength(150);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete).HasDefaultValue(false);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Note)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProductName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProductParameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ProductSpec");

            entity.ToTable("ProductParameter");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.MethodId).HasComment("Id dari tabel MasterMethod");
            entity.Property(e => e.ParamId).HasComment("Id dari tabel MasterParameter");
            entity.Property(e => e.ProductId).HasComment("Id dari tabel Product");
            entity.Property(e => e.SpecId).HasComment("Id dari tabel MasterSpec");
            entity.Property(e => e.UnitId).HasComment("Id dari tabel MasterUnit");

            entity.HasOne(d => d.Method).WithMany(p => p.ProductParameters)
                .HasForeignKey(d => d.MethodId)
                .HasConstraintName("FK_ProductParameter_MasterMethod");

            entity.HasOne(d => d.Param).WithMany(p => p.ProductParameters)
                .HasForeignKey(d => d.ParamId)
                .HasConstraintName("FK_ProductParameter_MasterParameter1");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductParameters)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_ProductParameter_Product1");

            entity.HasOne(d => d.Spec).WithMany(p => p.ProductParameters)
                .HasForeignKey(d => d.SpecId)
                .HasConstraintName("FK_ProductParameter_MasterSpec");

            entity.HasOne(d => d.Unit).WithMany(p => p.ProductParameters)
                .HasForeignKey(d => d.UnitId)
                .HasConstraintName("FK_ProductParameter_MasterUnit");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.ToTable("Section");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.SecName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Site>(entity =>
        {
            entity.ToTable("Site");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.SiteName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SoAttachment>(entity =>
        {
            entity.ToTable("SoAttachment");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.OriFileName).IsUnicode(false);
            entity.Property(e => e.PhyFileName).IsUnicode(false);
            entity.Property(e => e.UploadDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SoRevHistory>(entity =>
        {
            entity.ToTable("SoRevHistory");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasColumnName("isDelete");
            entity.Property(e => e.IsDraft)
                .HasDefaultValue(false)
                .HasComment("Jika diperlukan sebagai Draft")
                .HasColumnName("isDraft");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Note).IsUnicode(false);
            entity.Property(e => e.ProductCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SoNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubmitDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Sodetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SODetails");

            entity.ToTable("SODetail");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Note).IsUnicode(false);
            entity.Property(e => e.Packing)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasComment("Packing Size / Type");
            entity.Property(e => e.Quantity)
                .HasMaxLength(350)
                .IsUnicode(false);
            entity.Property(e => e.SoHdId).HasComment("Id from tabel SOHeader");
            entity.Property(e => e.SpcConditon)
                .IsUnicode(false)
                .HasComment("Special Condition");
            entity.Property(e => e.StuffingDate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Range date untuk stuffing");

            entity.HasOne(d => d.SoHd).WithMany(p => p.Sodetails)
                .HasForeignKey(d => d.SoHdId)
                .HasConstraintName("FK_SODetail_SOHeader");
        });

        modelBuilder.Entity<Soheader>(entity =>
        {
            entity.ToTable("SOHeader");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApvCode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasComment("D = Draft, S = Submit, A = Approve , R = Revisi, Cancel/Reject = C,  O = Obsolete, V = Void");
            entity.Property(e => e.ContNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FlowId).HasComment("Id from FlowHeader");
            entity.Property(e => e.IsDelete).HasColumnName("isDelete");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.RevDate)
                .HasComment("saat di submit by originator")
                .HasColumnType("datetime");
            entity.Property(e => e.RevNo)
                .HasDefaultValue(0)
                .HasComment("Untuk Status Revisi Number");
            entity.Property(e => e.SoDate).HasColumnType("datetime");
            entity.Property(e => e.SoNo)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Trading>(entity =>
        {
            entity.ToTable("Trading");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete).HasDefaultValue(false);
            entity.Property(e => e.Location)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Trader)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsDelete).HasDefaultValue(false);
            entity.Property(e => e.IsStatus)
                .HasDefaultValue(false)
                .HasComment("0 = Local 1 = Domain");
            entity.Property(e => e.Mail)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Pwd)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.Dept).WithMany(p => p.Users)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_Users_Department");

            entity.HasOne(d => d.IdRoleHdNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRoleHd)
                .HasConstraintName("FK_Users_UserRoleHd");
        });

        modelBuilder.Entity<UserRoleDt>(entity =>
        {
            entity.ToTable("UserRoleDt");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasComment("Id User");
            entity.Property(e => e.HeaderId).HasComment("Id from table UserRoleHeader");
            entity.Property(e => e.IsAdd)
                .HasDefaultValue(false)
                .HasColumnName("isAdd");
            entity.Property(e => e.IsDelete)
                .HasDefaultValue(false)
                .HasColumnName("isDelete");
            entity.Property(e => e.IsEdit)
                .HasDefaultValue(false)
                .HasColumnName("isEdit");
            entity.Property(e => e.IsOpen)
                .HasDefaultValue(false)
                .HasColumnName("isOpen");
            entity.Property(e => e.MenuId).HasComment("Id from Tabel Menu");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasComment("Id User");

            entity.HasOne(d => d.Header).WithMany(p => p.UserRoleDts)
                .HasForeignKey(d => d.HeaderId)
                .HasConstraintName("FK_UserRoleDt_UserRoleHd");

            entity.HasOne(d => d.Menu).WithMany(p => p.UserRoleDts)
                .HasForeignKey(d => d.MenuId)
                .HasConstraintName("FK_UserRoleDt_MenuItems");
        });

        modelBuilder.Entity<UserRoleHd>(entity =>
        {
            entity.ToTable("UserRoleHd");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("Description of role");
            entity.Property(e => e.ModifiedBy)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserTask>(entity =>
        {
            entity.ToTable("UserTask");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.SubmittedId).HasComment("User Pemberi Task");
            entity.Property(e => e.TaskDate)
                .HasComment("Tanggal saat mendapatkan task")
                .HasColumnType("datetime");
            entity.Property(e => e.TaskNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasComment("Taskno ini bisa dari No SO atau No COA");
            entity.Property(e => e.TaskType)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasComment("pilihan SO atau COA");
            entity.Property(e => e.UserId).HasComment("User Penerima Task");

            entity.HasOne(d => d.Submitted).WithMany(p => p.UserTaskSubmitteds)
                .HasForeignKey(d => d.SubmittedId)
                .HasConstraintName("FK_UserTask_Users1");

            entity.HasOne(d => d.User).WithMany(p => p.UserTaskUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserTask_Users");
        });

        modelBuilder.Entity<VFlowDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vFlowDetail");

            entity.Property(e => e.PosName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VFlowHeader>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vFlowHeader");

            entity.Property(e => e.FlowName)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PosName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
