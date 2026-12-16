using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PetFamily.Domain;
using PetFamily.Domain.Shared;

namespace PetFamily.infrastructure;

public sealed class VolunteerConfiguration : IEntityTypeConfiguration<Volunteer>
{
    public void Configure(EntityTypeBuilder<Volunteer> builder)
    {
        builder.ToTable("volunteers");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id)
            .HasColumnName("id")
            .ValueGeneratedNever(); // Id создаётся в домене, не БД
        
        builder.OwnsOne(v => v.FullName, fn =>
        {
            fn.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(Constants.MaxNameLength).IsRequired();
            fn.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(Constants.MaxNameLength).IsRequired();
            fn.Property(x => x.MiddleName).HasColumnName("middle_name").HasMaxLength(Constants.MaxNameLength);
        });
        builder.Navigation(v => v.FullName).IsRequired();

        builder.OwnsOne(v => v.Email, e =>
        {
            e.Property(x => x.Value).HasColumnName("email").HasMaxLength(Constants.MaxEmailLength).IsRequired();
        });
        builder.Navigation(v => v.Email).IsRequired();

        builder.OwnsOne(v => v.PhoneNumber, p =>
        {
            p.Property(x => x.Value)
                .HasColumnName("phone_number")
                .HasMaxLength(Constants.MaxPhoneNumberLength)
                .IsRequired();
        });

        builder.OwnsMany(v => v.SocialNetworks, sn =>
        {
            sn.ToJson("social_networks");
            sn.Property(x => x.Name).HasJsonPropertyName("name");
            sn.Property(x => x.Link).HasJsonPropertyName("link");
        });
        
        builder.Navigation(v => v.SocialNetworks)
            .HasField("_socialNetworks")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        
        builder.Property(v => v.ExperienceYears).HasColumnName("experience_years");
        builder.Property(v => v.Description).HasColumnName("description").HasMaxLength(Constants.MaxDescriptionLength); 

        builder.OwnsMany(v => v.Requisite, r =>
        {
            r.ToJson("requisite");
            r.Property(x => x.Name).HasJsonPropertyName("name");
            r.Property(x => x.Description).HasJsonPropertyName("description");
        });

        builder.Navigation(v => v.Requisite)
            .HasField("_requisite")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        
        builder.Property(v => v.IsDeleted).HasColumnName("is_deleted");
        builder.Property(v => v.DeletionDate).HasColumnName("deletion_date");
        builder.HasQueryFilter(v => !v.IsDeleted);   // обычные GET/PUT/DELETE видят только живых

        builder.Ignore(v => v.Pets); //оставил потому что иначе миграцию создать никак
        builder.Property<uint>("xmin").IsRowVersion();
    }
}