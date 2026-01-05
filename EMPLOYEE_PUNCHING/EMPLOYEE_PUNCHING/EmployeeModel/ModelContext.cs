using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using EMPLOYEE_PUNCHING.EmployeeModel;
using EMPLOYEE_PUNCHING.EmployeeModelClass;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass;
//namespace CustomerModule.MACUAT

public partial class CustomerModelContext : DbContext
    {
        public CustomerModelContext()
        {
        }

        public CustomerModelContext(DbContextOptions<CustomerModelContext> options)
            : base(options)
        {
        }
    
        public virtual DbSet<DailyAttend> DailyAttends { get; set; } = null!;
        public virtual DbSet<EmployeeBlockDtl> EmployeeBlockDtls { get; set; } = null!;
        //public virtual DbSet<GeneralParameter> GeneralParameters { get; set; } = null!;
        public virtual DbSet<FamAssetAllocation> FamAssetAllocations { get; set; } = null!;
        public virtual DbSet<Dual> Duals { get; set; } = null!;
    public virtual DbSet<BlockMaster1> BlockMaster1s { get; set; } = null!;
    public virtual DbSet<FirmMaster> FirmMasters { get; set; } = null!;
    public virtual DbSet<TblRoledatum> TblRoledata { get; set; } = null!;
    public virtual DbSet<TblBlockDtl> TblBlockDtls { get; set; } = null!;
    public virtual DbSet<Attend> Attends { get; set; } = null!;
    public virtual DbSet<BranchMaster> BranchMasters { get; set; } = null!;
    public virtual DbSet<PunchingSplash> PunchingSplashes { get; set; } = null!;
    public virtual DbSet<GeneralParameter> GeneralParameters { get; set; } = null!;
    public virtual DbSet<EmployeeLateDtl> EmployeeLateDtls { get; set; } = null!;
    public virtual DbSet<HrmShiftChange> HrmShiftChanges { get; set; } = null!;
    public virtual DbSet<BranchRegistrationSplash> BranchRegistrationSplashes { get; set; } = null!;

    public virtual DbSet<TblBranchRegistration> TblBranchRegistrations { get; set; } = null!;

    public virtual DbSet<TblPunchApplication> TblPunchApplications { get; set; } = null!;


    public virtual DbSet<EmployeeMaster> EmployeeMasters { get; set; } = null!;
        public virtual DbSet<TimeTab> TimeTabs { get; set; } = null!;
        public virtual DbSet<PunchTblMacom> PunchTblMacoms { get; set; } = null!;

    public virtual DbSet<EmployPersonalDtl> EmployPersonalDtls { get; set; } = null!;





    //        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //        {
    //            if (!optionsBuilder.IsConfigured)
    //            {
    //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
    //                optionsBuilder.UseOracle("User Id=mactech;Password=tech#1234;Data Source=10.192.5.15:1521/macuat", options => options.UseOracleSQLCompatibility("11"));
    //            }
    //        }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            var A4 = System.Configuration.ConfigurationManager.AppSettings["customer"];
            // var encryptedText = EncryptPlainTextToCipherText(A4);    
            var decryptedText = DecryptCipherTextToPlainText(A4);
            Console.WriteLine("Passed Text = " + A4);
            //    Console.WriteLine("EncryptedText = " + encryptedText);
            Console.WriteLine("@\"" + decryptedText + "\"");

            optionsBuilder.UseOracle("@\"" + decryptedText + "\"");
            optionsBuilder.UseOracle(decryptedText, options => options.UseOracleSQLCompatibility("11"));
            optionsBuilder.EnableSensitiveDataLogging();


            //optionsBuilder.UseOracle("User Id=sd;Password=pass#1234;Data Source=10.192.5.41:1521/macompdb", 


        }
        private const string SecurityKey = "ComplexKeyHere_12121";
        public string EncryptPlainTextToCipherText(string PlainText)

        {
            byte[] toEncryptedArray = UTF8Encoding.UTF8.GetBytes(PlainText);

            MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();

            byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));

            objMD5CryptoService.Clear();

            var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

            objTripleDESCryptoService.Key = securityKeyArray;

            objTripleDESCryptoService.Mode = CipherMode.ECB;

            objTripleDESCryptoService.Padding = PaddingMode.PKCS7;


            var objCrytpoTransform = objTripleDESCryptoService.CreateEncryptor();

            byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptedArray, 0, toEncryptedArray.Length);
            objTripleDESCryptoService.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        public string DecryptCipherTextToPlainText(string CipherText)
        {
            byte[] toEncryptArray = Convert.FromBase64String(CipherText);
            MD5CryptoServiceProvider objMD5CryptoService = new MD5CryptoServiceProvider();


            byte[] securityKeyArray = objMD5CryptoService.ComputeHash(UTF8Encoding.UTF8.GetBytes(SecurityKey));
            objMD5CryptoService.Clear();

            var objTripleDESCryptoService = new TripleDESCryptoServiceProvider();

            objTripleDESCryptoService.Key = securityKeyArray;

            objTripleDESCryptoService.Mode = CipherMode.ECB;

            objTripleDESCryptoService.Padding = PaddingMode.PKCS7;

            var objCrytpoTransform = objTripleDESCryptoService.CreateDecryptor();

            byte[] resultArray = objCrytpoTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            objTripleDESCryptoService.Clear();


            return UTF8Encoding.UTF8.GetString(resultArray);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("MACTECH");

            modelBuilder.Entity<TblBlockDtl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TBL_BLOCK_DTL");

                entity.Property(e => e.ActiveStatus)
                    .HasPrecision(1)
                    .HasColumnName("ACTIVE_STATUS");

                entity.Property(e => e.BlkDesc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BLK_DESC");

                entity.Property(e => e.BlockId)
                    .HasPrecision(5)
                    .HasColumnName("BLOCK_ID");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");
            });
        modelBuilder.Entity<GeneralParameter>(entity =>
        {
            entity.HasKey(e => new { e.FirmId, e.ModuleId, e.ParmtrId })
                .HasName("P_GEN_PARM");

            entity.ToTable("GENERAL_PARAMETER");

            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.ModuleId)
                .HasPrecision(2)
                .HasColumnName("MODULE_ID");

            entity.Property(e => e.ParmtrId)
                .HasPrecision(3)
                .HasColumnName("PARMTR_ID");

            entity.Property(e => e.AccountType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("ACCOUNT_TYPE")
                .IsFixedLength();

            entity.Property(e => e.FifteenMinutes)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FIFTEEN_MINUTES");

            entity.Property(e => e.ParmtrName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PARMTR_NAME");

            entity.Property(e => e.ParmtrValue)
                .HasMaxLength(42)
                .IsUnicode(false)
                .HasColumnName("PARMTR_VALUE");

            entity.Property(e => e.SubLedger)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("SUB_LEDGER")
                .IsFixedLength();
        });


        modelBuilder.Entity<HrmShiftChange>(entity =>
        {
            entity.HasKey(e => new { e.EmpCode, e.EffDt })
                .HasName("CHANGESHIFT");

            entity.ToTable("HRM_SHIFT_CHANGE");

            entity.Property(e => e.EmpCode)
                .HasPrecision(6)
                .HasColumnName("EMP_CODE");

            entity.Property(e => e.EffDt)
                .HasColumnType("DATE")
                .HasColumnName("EFF_DT");

            entity.Property(e => e.DepId)
                .HasPrecision(5)
                .HasColumnName("DEP_ID");

            entity.Property(e => e.EnterDt)
                .HasColumnType("DATE")
                .HasColumnName("ENTER_DT");

            entity.Property(e => e.ShiftId)
                .HasPrecision(3)
                .HasColumnName("SHIFT_ID");

            entity.Property(e => e.Status)
                .HasPrecision(1)
                .HasColumnName("STATUS");

            entity.Property(e => e.UpdTime)
                .HasColumnType("DATE")
                .HasColumnName("UPD_TIME");

            entity.Property(e => e.UserId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("USER_ID");
        });
        modelBuilder.Entity<EmployPersonalDtl>(entity =>
        {
            entity.HasNoKey();

            entity.ToTable("EMPLOY_PERSONAL_DTL");

            entity.HasIndex(e => new { e.EmpCode, e.PermPin, e.PresPin }, "EMP_PERSONALDTL2");

            entity.Property(e => e.BirthDate)
                .HasColumnType("DATE")
                .HasColumnName("BIRTH_DATE");

            entity.Property(e => e.BloodId)
                .HasPrecision(2)
                .HasColumnName("BLOOD_ID");

            entity.Property(e => e.Caste)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("CASTE");

            entity.Property(e => e.ChildNumber)
                .HasPrecision(2)
                .HasColumnName("CHILD_NUMBER");

            entity.Property(e => e.ContPhone)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CONT_PHONE");

            entity.Property(e => e.EmpCode)
                .HasPrecision(8)
                .HasColumnName("EMP_CODE");

            entity.Property(e => e.EmpEmail)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("EMP_EMAIL");

            entity.Property(e => e.EmpName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("EMP_NAME");

            entity.Property(e => e.FatherName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("FATHER_NAME");

            entity.Property(e => e.IdProof)
                .HasPrecision(2)
                .HasColumnName("ID_PROOF");

            entity.Property(e => e.IdproofNumber)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("IDPROOF_NUMBER");

            entity.Property(e => e.Landmark)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("LANDMARK");

            entity.Property(e => e.MaritalStatus)
                .HasPrecision(2)
                .HasColumnName("MARITAL_STATUS");

            entity.Property(e => e.NearestBranch)
                .HasPrecision(5)
                .HasColumnName("NEAREST_BRANCH");

            entity.Property(e => e.PermAdd1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PERM_ADD1");

            entity.Property(e => e.PermPin)
                .HasPrecision(8)
                .HasColumnName("PERM_PIN");

            entity.Property(e => e.Pp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("PP");

            entity.Property(e => e.PresAdd1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRES_ADD1");

            entity.Property(e => e.PresPin)
                .HasPrecision(8)
                .HasColumnName("PRES_PIN");

            entity.Property(e => e.ReligionId)
                .HasPrecision(2)
                .HasColumnName("RELIGION_ID");

            entity.Property(e => e.Remarks)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARKS");

            entity.Property(e => e.ResPhone)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("RES_PHONE");

            entity.Property(e => e.Sex)
                .HasPrecision(2)
                .HasColumnName("SEX");

            entity.Property(e => e.SpouseName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SPOUSE_NAME");

            entity.Property(e => e.SslcNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SSLC_NO");

            entity.Property(e => e.SslcState)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("SSLC_STATE");

            entity.Property(e => e.SslcYr)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("SSLC_YR");

            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STATUS")
                .IsFixedLength();

            entity.Property(e => e.VerifiedBy)
                .HasPrecision(5)
                .HasColumnName("VERIFIED_BY");

            entity.Property(e => e.VerifiedDt)
                .HasColumnType("DATE")
                .HasColumnName("VERIFIED_DT");
        });
        modelBuilder.Entity<EmployeeLateDtl>(entity =>
        {
            entity.HasKey(e => e.EmpCode)
                .HasName("EMPLOYEE_LATE_DTL");

            entity.ToTable("EMPLOYEE_LATE_DTL");

            entity.Property(e => e.EmpCode)
                .HasPrecision(7)
                .ValueGeneratedNever()
                .HasColumnName("EMP_CODE");

            entity.Property(e => e.CooloffTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("COOLOFF_TIME");

            entity.Property(e => e.LateTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("LATE_TIME");
        });

        modelBuilder.Entity<Attend>(entity =>
        {
            entity.HasKey(e => new { e.CurrDate, e.BranchId, e.EmpCode, e.ShiftId })
                     .HasName("P_ATTEND");

            entity.ToTable("ATTEND");

            entity.HasIndex(e => e.EmpCode, "ATTEND_3");

            entity.HasIndex(e => new { e.CurrDate, e.PayId, e.EmpCode, e.BranchId }, "IDX$$_00010046");

            entity.HasIndex(e => new { e.EmpCode, e.BranchId }, "IDX$$_2D9F0004");

            entity.HasIndex(e => e.CurrDate, "I_ATTEND1");

            entity.HasIndex(e => e.BranchId, "I_ATTEND2");

            entity.HasIndex(e => e.MBranch, "I_ATTEND4");

            entity.HasIndex(e => e.EBranch, "I_ATTEND5");

            entity.Property(e => e.Block)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("BLOCK");

            entity.Property(e => e.BranchId)
                .HasPrecision(4)
                .HasColumnName("BRANCH_ID");

            entity.Property(e => e.Category)
                .HasPrecision(3)
                .HasColumnName("CATEGORY");

            entity.Property(e => e.CurrDate)
                .HasColumnType("DATE")
                .HasColumnName("CURR_DATE");

            entity.Property(e => e.EBranch)
                .HasPrecision(4)
                .HasColumnName("E_BRANCH");

            entity.Property(e => e.EShift)
                .HasPrecision(3)
                .HasColumnName("E_SHIFT");

            entity.Property(e => e.ETime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("E_TIME");

            entity.Property(e => e.EcTime)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("EC_TIME");

            entity.Property(e => e.EmpCode)
                .HasPrecision(7)
                .HasColumnName("EMP_CODE");

            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.GunStatus)
                .HasPrecision(3)
                .HasColumnName("GUN_STATUS");

            entity.Property(e => e.MBranch)
                .HasPrecision(4)
                .HasColumnName("M_BRANCH");

            entity.Property(e => e.MShift)
                .HasPrecision(3)
                .HasColumnName("M_SHIFT");

            entity.Property(e => e.MTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("M_TIME");

            entity.Property(e => e.McTime)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("MC_TIME");

            entity.Property(e => e.PayId)
                .HasPrecision(3)
                .HasColumnName("PAY_ID");

            entity.Property(e => e.ShiftId)
                .HasPrecision(3)
                .HasColumnName("SHIFT_ID");

            entity.Property(e => e.StatusId)
                .HasPrecision(3)
                .HasColumnName("STATUS_ID");
        });
        modelBuilder.Entity<BlockMaster1>(entity =>
        {
            entity.HasNoKey();

            entity.ToTable("BLOCK_MASTER_1");

            entity.Property(e => e.BlockCategory)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("BLOCK_CATEGORY")
                .IsFixedLength();

            entity.Property(e => e.BlockId)
                .HasPrecision(3)
                .HasColumnName("BLOCK_ID");

            entity.Property(e => e.BlockReason)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("BLOCK_REASON");

            entity.Property(e => e.BlockStatus)
                .HasPrecision(1)
                .HasColumnName("BLOCK_STATUS");

            entity.Property(e => e.Contactno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CONTACTNO");

            entity.Property(e => e.DepId)
                .HasPrecision(4)
                .HasColumnName("DEP_ID");

            entity.Property(e => e.Descp)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("DESCP");

            entity.Property(e => e.FromDate)
                .HasColumnType("DATE")
                .HasColumnName("FROM_DATE");

            entity.Property(e => e.Post)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("POST");

            entity.Property(e => e.RemoveDate)
                .HasColumnType("DATE")
                .HasColumnName("REMOVE_DATE");

            entity.Property(e => e.Team)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TEAM");
        });


        modelBuilder.Entity<TblRoledatum>(entity =>
        {
            entity.HasKey(e => e.EmpCode);

            entity.ToTable("TBL_ROLEDATA");

            entity.Property(e => e.EmpCode)
               .HasPrecision(6)
               .ValueGeneratedNever()
               .HasColumnName("EMP_CODE");

            entity.Property(e => e.PostId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("POST_ID");

            entity.Property(e => e.UserType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USER_TYPE");
        });
        modelBuilder.Entity<FirmMaster>(entity =>
        {
            entity.HasNoKey();

            entity.ToTable("FIRM_MASTER");

            entity.HasIndex(e => e.FirmId, "I_FIRM_MASTER_1");

            entity.HasIndex(e => e.FirmAbbr, "I_FIRM_MASTER_2");

            entity.Property(e => e.FirmAbbr)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FIRM_ABBR");

            entity.Property(e => e.FirmAddress)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("FIRM_ADDRESS");

            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.FirmName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FIRM_NAME");

            entity.Property(e => e.StatusId)
                .HasPrecision(8)
                .HasColumnName("STATUS_ID");
        });
        modelBuilder.Entity<TblPunchApplication>(entity =>
        {
            entity.HasKey(e => e.AppNo)
                .HasName("PK_PUNCH_APPLICATIONS");

            entity.ToTable("TBL_PUNCH_APPLICATIONS");

            entity.Property(e => e.AppNo)
                .HasPrecision(6)
                .ValueGeneratedNever()
                .HasColumnName("APP_NO");

            entity.Property(e => e.BuildDate)
                .HasColumnType("DATE")
                .HasColumnName("BUILD_DATE");

            entity.Property(e => e.DevelopedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEVELOPED_BY");

            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.VersionNo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("VERSION_NO");
        });
        //modelBuilder.Entity<TblBranchRegistration>(entity =>
        //{
        //    entity.HasKey(e => new { e.MacAddress, e.ComputerName, e.RequestedDate })
        //        .HasName("BRANCH_PKEY");

        //    entity.ToTable("TBL_BRANCH_REGISTRATION");

        //    entity.Property(e => e.MacAddress)
        //        .HasMaxLength(60)
        //        .IsUnicode(false)
        //        .HasColumnName("MAC_ADDRESS");

        //    entity.Property(e => e.ComputerName)
        //        .HasMaxLength(50)
        //        .IsUnicode(false)
        //        .HasColumnName("COMPUTER_NAME");

        //    entity.Property(e => e.RequestedDate)
        //        .HasColumnType("DATE")
        //        .HasColumnName("REQUESTED_DATE");

        //    entity.Property(e => e.ApprovarComment)
        //        .HasMaxLength(50)
        //        .IsUnicode(false)
        //        .HasColumnName("APPROVAR_COMMENT");

        //    entity.Property(e => e.ApprovedDate)
        //        .HasColumnType("DATE")
        //        .HasColumnName("APPROVED_DATE");

        //    entity.Property(e => e.ApprovedUser)
        //        .HasMaxLength(20)
        //        .IsUnicode(false)
        //        .HasColumnName("APPROVED_USER");

        //    entity.Property(e => e.BranchId)
        //        .HasColumnType("NUMBER(38)")
        //        .HasColumnName("BRANCH_ID");

        //    entity.Property(e => e.DeviceId)
        //        .HasMaxLength(50)
        //        .IsUnicode(false)
        //        .HasColumnName("DEVICE_ID");

        //    entity.Property(e => e.FirmId)
        //        .HasColumnType("NUMBER(38)")
        //        .HasColumnName("FIRM_ID");

        //    entity.Property(e => e.PrivateIp)
        //        .HasMaxLength(50)
        //        .IsUnicode(false)
        //        .HasColumnName("PRIVATE_IP");

        //    entity.Property(e => e.PublicIp)
        //        .HasMaxLength(50)
        //        .IsUnicode(false)
        //        .HasColumnName("PUBLIC_IP");

        //    entity.Property(e => e.Recommended)
        //        .HasColumnType("DATE")
        //        .HasColumnName("RECOMMENDED");

        //    entity.Property(e => e.RecommendedUser)
        //        .HasMaxLength(20)
        //        .IsUnicode(false)
        //        .HasColumnName("RECOMMENDED_USER");

        //    entity.Property(e => e.RecommenderComment)
        //        .HasMaxLength(50)
        //        .IsUnicode(false)
        //        .HasColumnName("RECOMMENDER_COMMENT");

        //    entity.Property(e => e.RequestedUser)
        //        .HasMaxLength(20)
        //        .IsUnicode(false)
        //        .HasColumnName("REQUESTED_USER");

        //    entity.Property(e => e.RequesterComment)
        //        .HasMaxLength(50)
        //        .IsUnicode(false)
        //        .HasColumnName("REQUESTER_COMMENT");

        //    entity.Property(e => e.Status)
        //        .HasColumnType("NUMBER(38)")
        //        .HasColumnName("STATUS");
        //});
        modelBuilder.Entity<BranchRegistrationSplash>(entity =>
        {
            entity.HasKey(e => new { e.DeviceId, e.EntryTime, e.MacAddress, e.ComputerName })
                .HasName("PK_BRANCH_REGISTARTION_SPLASH");

            entity.ToTable("BRANCH_REGISTRATION_SPLASH");

            entity.Property(e => e.DeviceId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEVICE_ID");

            entity.Property(e => e.EntryTime)
                .HasColumnType("DATE")
                .HasColumnName("ENTRY_TIME");

            entity.Property(e => e.MacAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAC_ADDRESS");

            entity.Property(e => e.ComputerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");

            entity.Property(e => e.ApplicationNumber)
                .HasPrecision(6)
                .HasColumnName("APPLICATION_NUMBER");

            entity.Property(e => e.BranchId)
                .HasPrecision(5)
                .HasColumnName("BRANCH_ID");

            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.PrivateIp)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRIVATE_IP");

            entity.Property(e => e.PublicIp)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PUBLIC_IP");

            entity.Property(e => e.WifiName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("WIFI_NAME");
        });
        modelBuilder.Entity<TblBranchRegistration>(entity =>
        {
            entity.HasKey(e => new { e.MacAddress, e.ComputerName, e.RequestedDate })
                .HasName("BRANCH_PKEY");

            entity.ToTable("TBL_BRANCH_REGISTRATION");

            entity.Property(e => e.MacAddress)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("MAC_ADDRESS");

            entity.Property(e => e.ComputerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");

            entity.Property(e => e.RequestedDate)
                .HasColumnType("DATE")
                .HasColumnName("REQUESTED_DATE");

            entity.Property(e => e.ApprovarComment)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("APPROVAR_COMMENT");

            entity.Property(e => e.ApprovedDate)
                .HasColumnType("DATE")
                .HasColumnName("APPROVED_DATE");

            entity.Property(e => e.ApprovedUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVED_USER");

            entity.Property(e => e.BranchId)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("BRANCH_ID");

            entity.Property(e => e.DeviceId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEVICE_ID");

            entity.Property(e => e.FirmId)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.PrivateIp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRIVATE_IP");

            entity.Property(e => e.PublicIp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PUBLIC_IP");

            entity.Property(e => e.Recommended)
                .HasColumnType("DATE")
                .HasColumnName("RECOMMENDED");

            entity.Property(e => e.RecommendedUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECOMMENDED_USER");

            entity.Property(e => e.RecommenderComment)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RECOMMENDER_COMMENT");

            entity.Property(e => e.RejectReason)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REJECT_REASON");

            entity.Property(e => e.RequestedUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUESTED_USER");

            entity.Property(e => e.RequesterComment)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REQUESTER_COMMENT");

            entity.Property(e => e.Status)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STATUS");

            entity.Property(e => e.Wifiname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WIFINAME");
        });

        modelBuilder.Entity<BranchMaster>(entity =>
        {
            entity.HasKey(e => e.BranchId)
                .HasName("P_BRANCH_MASTER");

            entity.ToTable("BRANCH_MASTER");

            entity.HasIndex(e => e.FirmId, "I_BRANCH_MASTER_1");

            entity.HasIndex(e => e.StateId, "I_BRANCH_MASTER_2");

            entity.Property(e => e.BranchId)
                .HasPrecision(5)
                .ValueGeneratedNever()
                .HasColumnName("BRANCH_ID");

            entity.Property(e => e.BranchAbbr)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("BRANCH_ABBR");

            entity.Property(e => e.BranchAdd1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("BRANCH_ADD1");

            entity.Property(e => e.BranchAdd2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("BRANCH_ADD2");

            entity.Property(e => e.BranchAdd3)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("BRANCH_ADD3");

            entity.Property(e => e.BranchAdd4)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("BRANCH_ADD4");

            entity.Property(e => e.BranchAdd5)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("BRANCH_ADD5");

            entity.Property(e => e.BranchAddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("BRANCH_ADDR");

            entity.Property(e => e.BranchCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("BRANCH_CODE");

            entity.Property(e => e.BranchName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BRANCH_NAME");

            entity.Property(e => e.BranchNo)
                .HasPrecision(5)
                .HasColumnName("BRANCH_NO");

            entity.Property(e => e.DistrictId)
                .HasPrecision(5)
                .HasColumnName("DISTRICT_ID");

            entity.Property(e => e.FirmId)
                .HasPrecision(3)
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.InaugurationDt)
                .HasColumnType("DATE")
                .HasColumnName("INAUGURATION_DT");

            entity.Property(e => e.IntWaiverApprd)
                .HasPrecision(1)
                .HasColumnName("INT_WAIVER_APPRD")
                .HasDefaultValueSql("0");

            entity.Property(e => e.LocalBody)
                .HasPrecision(1)
                .HasColumnName("LOCAL_BODY");

            entity.Property(e => e.Phone1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PHONE1");

            entity.Property(e => e.Phone2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PHONE2");

            entity.Property(e => e.Pincode)
                .HasPrecision(7)
                .HasColumnName("PINCODE");

            entity.Property(e => e.RegionId)
                .HasPrecision(2)
                .HasColumnName("REGION_ID");

            entity.Property(e => e.StateId)
                .HasPrecision(3)
                .HasColumnName("STATE_ID");

            entity.Property(e => e.StatusId)
                .HasPrecision(2)
                .HasColumnName("STATUS_ID");

            entity.Property(e => e.TraDt)
                .HasColumnType("DATE")
                .HasColumnName("TRA_DT");

            entity.Property(e => e.UptoDate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("UPTO_DATE")
                .IsFixedLength();
        });


        //modelBuilder.Entity<PunchingSplash>(entity =>
        //    {
        //        entity.HasKey(e => new { e.DeviceId, e.EntryTime });

        //        entity.ToTable("PUNCHING_SPLASH");

        //        entity.Property(e => e.DeviceId)
        //            .HasMaxLength(20)
        //            .IsUnicode(false)
        //            .HasColumnName("DEVICE_ID");

        //        entity.Property(e => e.EntryTime)
        //            .HasColumnType("DATE")
        //            .HasColumnName("ENTRY_TIME");

        //        entity.Property(e => e.ApplicationNumber)
        //            .HasPrecision(6)
        //            .HasColumnName("APPLICATION_NUMBER");

        //        entity.Property(e => e.DeviceDetail)
        //            .HasMaxLength(500)
        //            .IsUnicode(false)
        //            .HasColumnName("DEVICE_DETAIL");

        //        entity.Property(e => e.FirmId)
        //            .HasPrecision(2)
        //            .HasColumnName("FIRM_ID");
        //    });
        modelBuilder.Entity<PunchingSplash>(entity =>
        {
            entity.HasKey(e => new { e.DeviceId, e.EntryTime });

            entity.ToTable("PUNCHING_SPLASH");

            entity.Property(e => e.DeviceId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEVICE_ID");

            entity.Property(e => e.EntryTime)
                .HasColumnType("DATE")
                .HasColumnName("ENTRY_TIME");

            entity.Property(e => e.BranchId)
                .HasPrecision(5)
                .HasColumnName("BRANCH_ID");

            entity.Property(e => e.ComputerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");

            entity.Property(e => e.DeviceDetail)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DEVICE_DETAIL");

            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.MacAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAC_ADDRESS");
        });


        modelBuilder.Entity<DailyAttend>(entity =>
            {
                entity.HasKey(e => new { e.BranchId, e.FirmId, e.EmpCode, e.CurrDate })
                    .HasName("P_DAILY_ATTEND");

                entity.ToTable("DAILY_ATTEND");

                entity.HasIndex(e => new { e.EmpCode, e.BranchId }, "IDX$$_0001001E");

                entity.HasIndex(e => new { e.EmpCode, e.CurrDate }, "P_DAILYATT")
                    .IsUnique();

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(7)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.CurrDate)
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("CURR_DATE");

                entity.Property(e => e.Block)
                    .HasMaxLength(70)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("BLOCK");

                entity.Property(e => e.Category)
                    .HasPrecision(3)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("CATEGORY");

                entity.Property(e => e.EBranch)
                    .HasPrecision(4)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("E_BRANCH");

                entity.Property(e => e.EPhoto)
                    .HasColumnType("BLOB")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("E_PHOTO");

                entity.Property(e => e.EShift)
                    .HasPrecision(3)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("E_SHIFT");

                entity.Property(e => e.ETime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("E_TIME");

                entity.Property(e => e.EcTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("EC_TIME");

                entity.Property(e => e.GunStatus)
                    .HasPrecision(3)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("GUN_STATUS");

                entity.Property(e => e.MBranch)
                    .HasPrecision(4)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("M_BRANCH");

                entity.Property(e => e.MPhoto)
                    .HasColumnType("BLOB")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("M_PHOTO");

                entity.Property(e => e.MShift)
                    .HasPrecision(3)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("M_SHIFT");

                entity.Property(e => e.MTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("M_TIME");

                entity.Property(e => e.McTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("MC_TIME");

                entity.Property(e => e.PayId)
                    .HasPrecision(3)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("PAY_ID");

                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("SHIFT_ID");

                entity.Property(e => e.StatusId)
                    .HasPrecision(3)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("STATUS_ID");
            });
            modelBuilder.Entity<FamAssetAllocation>(entity =>
            {
                entity.HasKey(e => new { e.AssetId, e.AllocatedTo }).HasName("P_FAM_ASSET_ALLOCATION");

                entity.ToTable("FAM_ASSET_ALLOCATION");

                entity.Property(e => e.AllocatedBag)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATED_BAG");

                entity.Property(e => e.AllocatedBy)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("ALLOCATED_BY");

                entity.Property(e => e.AllocatedByEmpName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATED_BY_EMP_NAME");

                entity.Property(e => e.AllocatedMouse)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATED_MOUSE");

                entity.Property(e => e.AllocatedTo)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("ALLOCATED_TO");

                entity.Property(e => e.AllocatedToEmpDept)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATED_TO_EMP_DEPT");

                entity.Property(e => e.AllocatedToEmpDesignation)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATED_TO_EMP_DESIGNATION");

                entity.Property(e => e.AllocatedToEmpName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATED_TO_EMP_NAME");

                entity.Property(e => e.AllocationDate)
                    .HasColumnType("DATE")
                    .HasColumnName("ALLOCATION_DATE");

                entity.Property(e => e.AllocationId)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("ALLOCATION_ID");

                entity.Property(e => e.AllocationNo)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATION_NO");

                entity.Property(e => e.AssetComplaintStatus)
                    .HasColumnType("NUMBER")
                    .HasColumnName("ASSET_COMPLAINT_STATUS");

                entity.Property(e => e.AssetId)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("ASSET_ID");

                entity.Property(e => e.AssetStatus)
                    .HasColumnType("NUMBER")
                    .HasColumnName("ASSET_STATUS");

                entity.Property(e => e.AssetUpdationDate)
                    .HasColumnType("DATE")
                    .HasColumnName("ASSET_UPDATION_DATE");

                entity.Property(e => e.AssetUpdationLiveLocation)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ASSET_UPDATION_LIVE_LOCATION");

                entity.Property(e => e.AssetUpdationRemark)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ASSET_UPDATION_REMARK");

                entity.Property(e => e.Basicspec)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BASICSPEC");

                entity.Property(e => e.Billdate)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BILLDATE");

                entity.Property(e => e.CancelAllocationStatus)
                    .HasColumnType("NUMBER")
                    .HasColumnName("CANCEL_ALLOCATION_STATUS");

                entity.Property(e => e.CancelDate)
                    .HasColumnType("DATE")
                    .HasColumnName("CANCEL_DATE");

                entity.Property(e => e.CancelEmpcode)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("CANCEL_EMPCODE");

                entity.Property(e => e.ExtraComponents)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("EXTRA_COMPONENTS");

                entity.Property(e => e.ItemName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ITEM_NAME");

                entity.Property(e => e.Make)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MAKE");

                entity.Property(e => e.Model)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("MODEL");

                entity.Property(e => e.SerialNumber)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SERIAL_NUMBER");

                entity.Property(e => e.SurRequestDate)
                    .HasColumnType("DATE")
                    .HasColumnName("SUR_REQUEST_DATE");

                entity.Property(e => e.SurRequestDescription)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SUR_REQUEST_DESCRIPTION");

                entity.Property(e => e.SurRequestReson)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SUR_REQUEST_RESON");

                entity.Property(e => e.SurrenderBy)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("SURRENDER_BY");

                entity.Property(e => e.SurrenderByName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SURRENDER_BY_NAME");

                entity.Property(e => e.SurrenderDate)
                    .HasColumnType("DATE")
                    .HasColumnName("SURRENDER_DATE");

                entity.Property(e => e.SurrenderDescription)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SURRENDER_DESCRIPTION");

                entity.Property(e => e.SurrenderTo)
                    .HasColumnType("NUMBER(20)")
                    .HasColumnName("SURRENDER_TO");

                entity.Property(e => e.SurrenderToName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SURRENDER_TO_NAME");

                entity.Property(e => e.SurrenderedBag)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SURRENDERED_BAG");

                entity.Property(e => e.SurrenderedMouse)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SURRENDERED_MOUSE");

                entity.Property(e => e.Warrantydays)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WARRANTYDAYS");

                entity.Property(e => e.Warrantyends)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WARRANTYENDS");

                entity.Property(e => e.Warrantymonths)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WARRANTYMONTHS");

                entity.Property(e => e.Warrantystarts)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WARRANTYSTARTS");
            });


   

            modelBuilder.Entity<EmployeeBlockDtl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("EMPLOYEE_BLOCK_DTL");

                entity.Property(e => e.BlockDate)
                    .HasColumnType("DATE")
                    .HasColumnName("BLOCK_DATE");

                entity.Property(e => e.BlockId)
                    .HasPrecision(3)
                    .HasColumnName("BLOCK_ID");

                entity.Property(e => e.BlockStatus)
                    .HasPrecision(1)
                    .HasColumnName("BLOCK_STATUS");

                entity.Property(e => e.EmpCode)
                    .HasColumnType("NUMBER")
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.RemoveDate)
                    .HasColumnType("DATE")
                    .HasColumnName("REMOVE_DATE");

                entity.Property(e => e.RemovedBy)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("REMOVED_BY");
            });

           


            modelBuilder.Entity<PunchTblMacom>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("PUNCH_TBL_MACOM");

                entity.Property(e => e.ETime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("E_TIME");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(10)
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.MTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("M_TIME");

                entity.Property(e => e.Message)
                    .IsUnicode(false)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.PunchDay)
                    .HasColumnType("DATE")
                    .HasColumnName("PUNCH_DAY");
            });
            modelBuilder.Entity<TimeTab>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TIME_TAB");

                entity.HasIndex(e => e.ShiftId, "TIMETAB1");

                entity.HasIndex(e => new { e.ShiftId, e.InTime, e.OutTime }, "TIMETAB2");

                entity.Property(e => e.EarlyTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("EARLY_TIME");

                entity.Property(e => e.InTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("IN_TIME");

                entity.Property(e => e.LmtTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LMT_TIME");

                entity.Property(e => e.McryTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("MCRY_TIME");

                entity.Property(e => e.NcryTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("NCRY_TIME");

                entity.Property(e => e.OutTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("OUT_TIME");

                entity.Property(e => e.OvrTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("OVR_TIME");

                entity.Property(e => e.Shift)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SHIFT");

                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .HasColumnName("SHIFT_ID");

                entity.Property(e => e.StartTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("START_TIME");
            });
            modelBuilder.Entity<Dual>(entity =>
            {
                entity.HasKey(e => e.SysDate);
                //await _dbContext.Dual.FromSqlRaw("Select sysdate from dual;").ToListAsync();
            });

        modelBuilder.Entity<EmployeeMaster>(entity =>
        {
            entity.HasKey(e => e.EmpCode)
                .HasName("PK_EMP_MASTER");

            entity.ToTable("EMPLOYEE_MASTER");

            entity.Property(e => e.EmpCode)
                .HasPrecision(6)
                .ValueGeneratedNever()
                .HasColumnName("EMP_CODE");

            entity.Property(e => e.AccessId)
                .HasPrecision(4)
                .HasColumnName("ACCESS_ID");

            entity.Property(e => e.BranchId)
                .HasPrecision(5)
                .HasColumnName("BRANCH_ID");

            entity.Property(e => e.DepartmentId)
                .HasPrecision(3)
                .HasColumnName("DEPARTMENT_ID");

            entity.Property(e => e.DesignationId)
                .HasPrecision(3)
                .HasColumnName("DESIGNATION_ID");

            entity.Property(e => e.EmpName)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("EMP_NAME");

            entity.Property(e => e.EmpType)
                .HasPrecision(1)
                .HasColumnName("EMP_TYPE");

            entity.Property(e => e.FirmId)
                .HasPrecision(2)
                .HasColumnName("FIRM_ID");

            entity.Property(e => e.GradeId)
                .HasPrecision(2)
                .HasColumnName("GRADE_ID");

            entity.Property(e => e.JoinDt)
                .HasColumnType("DATE")
                .HasColumnName("JOIN_DT");

            entity.Property(e => e.Password).HasColumnName("PASSWORD");


            entity.Property(e => e.PostId)
                .HasPrecision(4)
                .HasColumnName("POST_ID");
            entity.Property(e => e.ShiftId)
               .HasPrecision(3)
               .HasColumnName("SHIFT_ID");

            entity.Property(e => e.StatusId)
                .HasPrecision(8)
                .HasColumnName("STATUS_ID");
        });









        modelBuilder.HasSequence("ACC_SEQ").IsCyclic();

            modelBuilder.HasSequence("CIRCULAR_SEQ").IsCyclic();

            modelBuilder.HasSequence("CLIENT_SEQ");

            modelBuilder.HasSequence("COLL_SEQ").IsCyclic();

            modelBuilder.HasSequence("CUST_CODE");

            modelBuilder.HasSequence("CUST_ID_INR");

            modelBuilder.HasSequence("DEBALLOTNO_SEQ");

            modelBuilder.HasSequence("DOOSTEP_CUSTID");

            modelBuilder.HasSequence("DOOSTEP_REQID");

            modelBuilder.HasSequence("EMAIL_SEQ");

            modelBuilder.HasSequence("J_LEAVE");

            modelBuilder.HasSequence("MAIL_CALENDAR_SEQUENCE").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQ").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQ_TEMP").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQUENCE").IsCyclic();

            modelBuilder.HasSequence("MICROSOFTSEQDTPROPERTIES");

            modelBuilder.HasSequence("ONE_SEQ");

            modelBuilder.HasSequence("ORACLESEQCOUNT");

            modelBuilder.HasSequence("PLEDGE_SEQ").IsCyclic();

            modelBuilder.HasSequence("PLSQL_PROFILER_RUNNUMBER");

            modelBuilder.HasSequence("PRECLOSURESERIES");

            modelBuilder.HasSequence("REGISTER_SEQ");

            modelBuilder.HasSequence("RENT_TDS_CERTIFICATE").IsCyclic();

            modelBuilder.HasSequence("REP_SEQ").IsCyclic();

            modelBuilder.HasSequence("SECURITY_MEM").IsCyclic();

            modelBuilder.HasSequence("SEQ_BUG_LOG_ID");

            modelBuilder.HasSequence("SEQ_BUG_TRACK_ID");

            modelBuilder.HasSequence("SEQ_BUG_TRACKING");

            modelBuilder.HasSequence("SEQ_CASH_P");

            modelBuilder.HasSequence("SEQ_CRB_APPID");

            modelBuilder.HasSequence("SEQ_CRB_ID");

            modelBuilder.HasSequence("SEQ_CRB_RECCOMID");

            modelBuilder.HasSequence("SEQ_D_A");

            modelBuilder.HasSequence("SEQ_DAILY_WORK_TRACK");

            modelBuilder.HasSequence("SEQ_DELAY_ID");

            modelBuilder.HasSequence("SEQ_ENQUIRY_ID");

            modelBuilder.HasSequence("SEQ_FEEDBACK_ID");

            modelBuilder.HasSequence("SEQ_FUND");

            modelBuilder.HasSequence("SEQ_INSU_COM_ID");

            modelBuilder.HasSequence("SEQ_IP_ID");

            modelBuilder.HasSequence("SEQ_ITEM_ID");

            modelBuilder.HasSequence("SEQ_ITPROJECT_ERRORID");

            modelBuilder.HasSequence("SEQ_NEW_FA");

            modelBuilder.HasSequence("SEQ_POLU_ID");

            modelBuilder.HasSequence("SEQ_PROJECT_ID");

            modelBuilder.HasSequence("SEQ_PWA_ID");

            modelBuilder.HasSequence("SEQ_QUESTION_ID");

            modelBuilder.HasSequence("SEQ_RENT_AGREE");

            modelBuilder.HasSequence("SEQ_SERVICE_DOC");

            modelBuilder.HasSequence("SEQ_SERVICE_ID");

            modelBuilder.HasSequence("SEQ_SUB_TASK");

            modelBuilder.HasSequence("SEQ_TRACKER_ID");

            modelBuilder.HasSequence("SEQ_TRANSACTION_ID");

            modelBuilder.HasSequence("SEQ_TSK");

            modelBuilder.HasSequence("SEQ_UNIQ_ID");

            modelBuilder.HasSequence("SEQ1").IsCyclic();

            modelBuilder.HasSequence("TDS_CERTIFICATE").IsCyclic();

            modelBuilder.HasSequence("TEMP_SEQ");

            modelBuilder.HasSequence("TESTSEQ");

            modelBuilder.HasSequence("TRUSTEESERIES");

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }

