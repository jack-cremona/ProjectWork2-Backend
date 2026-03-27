using Microsoft.EntityFrameworkCore;

namespace PW2_Gruppo2.Data
{
    public class CRM_DbContext : DbContext
    {
        public CRM_DbContext() : base() { }
        public CRM_DbContext(DbContextOptions<CRM_DbContext> options) : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //CONTROLLO CONTACT     
            //controlla gli address 
            modelBuilder.Entity<Contact>()
                .HasOne(c => c.Address)
                .WithOne()
                .HasForeignKey<Contact>(c => c.IdAddress)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            //controlla le company
            modelBuilder.Entity<Contact>()
                .HasOne(c=>c.Company)
                .WithMany(co=>co.Contacts)
                .HasForeignKey(c => c.IdCompany)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            //controlla contact type
            modelBuilder.Entity<Contact>()
                .HasOne(c=>c.ContactType)
                .WithMany()
                .HasForeignKey(c=>c.IdContactType)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            //controllo mail address
            modelBuilder.Entity<MailAddress>()
                .HasOne(m => m.Contact)
                .WithMany(c => c.MailAddresses)
                .HasForeignKey(m => m.IdContact)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            //controllo phone number
            modelBuilder.Entity<PhoneNumber>()
                .HasOne(p=>p.Contact)
                .WithMany(c=>c.PhoneNumbers)
                .HasForeignKey(p=>p.IdContact)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            //CONTROLLO COMPANY
            //controllo address
            modelBuilder.Entity<Company>()
                .HasOne(c => c.Address)
                .WithOne()
                .HasForeignKey<Company>(c => c.IdAddress)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            //CONTROLLO PHONE NUMBER
            //controllo id type
            modelBuilder.Entity<PhoneNumber>()
                .HasOne(p => p.Type)
                .WithMany()
                .HasForeignKey(t => t.IdType)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            //CONTROLLO MAIL ADDRESS
            //controllo id type
            modelBuilder.Entity<MailAddress>()
                .HasOne(m => m.Type)
                .WithMany()
                .HasForeignKey(m => m.IdType)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

            //CONTROLLO GROUP
            //controllo id contact
            modelBuilder.Entity<Group>()
                .HasOne(g => g.Contact)
                .WithMany(c => c.Groups)
                .HasForeignKey(g => g.IdContact)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Cascade);

            //controllo id category
            modelBuilder.Entity<Group>()
                .HasOne(g => g.Category)
                .WithMany(c => c.Groups)
                .HasForeignKey(g => g.IdCategory)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);

                
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactType> ContactTypes { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<PhoneNumber> PhoneNumbers { get; set; }
        public DbSet<PhoneNumberType> PhoneNumbersTypes { get; set; }
        public DbSet<MailAddress> MailAddresses { get; set; }
        public DbSet<MailAddressType> MailAddressesTypes { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Address> Addresses { get; set; }
    }
}
