using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EMPLOYEE_PUNCHING.Sakila1
{
    public partial class ModelContext : DbContext
    {
        public ModelContext()
        {
        }

        public ModelContext(DbContextOptions<ModelContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AttendPhoto> AttendPhotos { get; set; } = null!;

        //        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //        {
        //            if (!optionsBuilder.IsConfigured)
        //            {
        //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        //                optionsBuilder.UseOracle("User Id=MACDMS;Password=pass#1234;Data Source=10.192.5.15:1521/macuat");
        //            }
        //        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            var A5 = System.Configuration.ConfigurationManager.AppSettings["photo"];
            // var encryptedText = EncryptPlainTextToCipherText(A4);    
            var decryptedText = DecryptCipherTextToPlainText(A5);
            Console.WriteLine("Passed Text = " + A5);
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
            modelBuilder.HasDefaultSchema("MACDMS");

            modelBuilder.Entity<AttendPhoto>(entity =>
            {
                entity.HasKey(e => new { e.CurrDate, e.EmpCode })
                     .HasName("P_ATTEND_PHOTO");

                entity.ToTable("ATTEND_PHOTO");

                entity.Property(e => e.CurrDate)
                    .HasColumnType("DATE")
                    .HasColumnName("CURR_DATE");

                entity.Property(e => e.EPhoto)
                    .HasColumnType("BLOB")
                    .HasColumnName("E_PHOTO");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(6)
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.MPhoto)
                    .HasColumnType("BLOB")
                    .HasColumnName("M_PHOTO");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
