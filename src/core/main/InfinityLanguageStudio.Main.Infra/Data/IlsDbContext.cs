using InfinityLanguageStudio.Host.Shared;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Infra.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Infra.Base.Data;
using Shyryi.Infra.Base.EFCore.Converters.Value;
using Shyryi.Infra.Base.EFCore.Utils;
using Shyryi.Infra.Base.IData;

namespace InfinityLanguageStudio.Main.Infra.Data;

public class IlsDbContext :
    IdentityDbContext<AppUser, AppRole, Guid>,
    IShyryiDbContext
{
    public IDbSchemaNaming DbSchemaNaming { get; } = new DefaultDbSchemaNaming();

    public IlsDbContext(DbContextOptions<IlsDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var converter = new UtcDateTimeConverter();

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(converter);
                }
            }
        }

        base.OnModelCreating(builder);

        builder.Entity<AppPerson>(person =>
        {
            person.HasOne(p => p.User)
                  .WithOne(u => u.Person)
                  .HasForeignKey<AppPerson>(p => p.UserId);
        });

        builder.Entity<LearningGroup>(community =>
        {
            community.HasMany(entity => entity.Students)
                     .WithMany()
                     .UsingEntity<Dictionary<string, object>>(
                         "ManyToMany_LearningGroupStudent",
                         right => right.HasOne<Person>()
                                       .WithMany()
                                       .HasForeignKey("StudentId"),
                         left => left.HasOne<LearningGroup>()
                                     .WithMany()
                                     .HasForeignKey("LearningGroupId")
                     );

            community.HasMany(entity => entity.Teachers)
                     .WithMany()
                     .UsingEntity<Dictionary<string, object>>(
                         "ManyToMany_LearningGroupTeacher",
                         right => right.HasOne<Person>()
                                       .WithMany()
                                       .HasForeignKey("TeacherId"),
                         left => left.HasOne<LearningGroup>()
                                     .WithMany()
                                     .HasForeignKey("LearningGroupId")
                     );
        });

        builder.Entity<Lesson>(lesson =>
        {
            lesson.HasOne(entity => entity.Owner)
                  .WithMany()
                  .HasForeignKey(entity => entity.OwnerId);

            lesson.HasOne(entity => entity.Template)
                  .WithMany()
                  .HasForeignKey(entity => entity.TemplateId);

            lesson.HasMany(entity => entity.Students)
                  .WithMany()
                  .UsingEntity<Dictionary<string, object>>(
                      "ManyToMany_LessonStudent",
                      right => right.HasOne<Person>()
                                    .WithMany()
                                    .HasForeignKey("StudentId"),
                      left => left.HasOne<Lesson>()
                                  .WithMany()
                                  .HasForeignKey("LessonId")
                  );

            lesson.HasMany(entity => entity.Teachers)
                  .WithMany()
                  .UsingEntity<Dictionary<string, object>>(
                      "ManyToMany_LessonTeacher",
                      right => right.HasOne<Person>()
                                    .WithMany()
                                    .HasForeignKey("TeacherId"),
                      left => left.HasOne<Lesson>()
                                  .WithMany()
                                  .HasForeignKey("LessonId")
                  );

            lesson.HasMany(entity => entity.LearningGroups)
                  .WithMany()
                  .UsingEntity<Dictionary<string, object>>(
                      "ManyToMany_LessonLearningGroup",
                      right => right.HasOne<LearningGroup>()
                                    .WithMany()
                                    .HasForeignKey("LearningGroupId"),
                      left => left.HasOne<Lesson>()
                                  .WithMany()
                                  .HasForeignKey("LessonId")
                  );
        });

        builder.Entity<LessonTemplate>(template =>
        {
            template.HasOne(entity => entity.Owner)
                    .WithMany()
                    .HasForeignKey(entity => entity.OwnerId);

            template.HasMany(entity => entity.DefaultStudents)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "ManyToMany_LessonTemplateStudent",
                        right => right.HasOne<Person>()
                                      .WithMany()
                                      .HasForeignKey("StudentId"),
                        left => left.HasOne<LessonTemplate>()
                                    .WithMany()
                                    .HasForeignKey("TemplateId")
                    );

            template.HasMany(entity => entity.DefaultTeachers)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "ManyToMany_LessonTemplateTeacher",
                        right => right.HasOne<Person>()
                                      .WithMany()
                                      .HasForeignKey("TeacherId"),
                        left => left.HasOne<LessonTemplate>()
                                    .WithMany()
                                    .HasForeignKey("TemplateId")
                    );

            template.HasMany(entity => entity.DefaultLearningGroups)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "ManyToMany_LessonTemplateLearningGroup",
                        right => right.HasOne<LearningGroup>()
                                      .WithMany()
                                      .HasForeignKey("LearningGroupId"),
                        left => left.HasOne<LessonTemplate>()
                                    .WithMany()
                                    .HasForeignKey("LessonTemplateId")
                    );
        });

        var adminUserId = Guid.NewGuid();
        var adminPersonId = Guid.NewGuid();

        var adminRoleId = Guid.NewGuid();
        var teacherRoleId = Guid.NewGuid();
        var studentRoleId = Guid.NewGuid();
        var guestRoleId = Guid.NewGuid();

        builder.Entity<AppRole>()
               .HasData(
               new AppRole
               {
                   Id = adminRoleId,
                   Name = AppRole.Administrator,
                   NormalizedName = AppRole.Administrator.ToUpper(),
                   ConcurrencyStamp = Guid.NewGuid().ToString(),
               },
               new AppRole
               {
                   Id = teacherRoleId,
                   Name = AppRole.Teacher,
                   NormalizedName = AppRole.Teacher.ToUpper(),
                   ConcurrencyStamp = Guid.NewGuid().ToString(),
               },
               new AppRole
               {
                   Id = studentRoleId,
                   Name = AppRole.Student,
                   NormalizedName = AppRole.Student.ToUpper(),
                   ConcurrencyStamp = Guid.NewGuid().ToString(),
               },
               new AppRole
               {
                   Id = guestRoleId,
                   Name = AppRole.Guest,
                   NormalizedName = AppRole.Guest.ToUpper(),
                   ConcurrencyStamp = Guid.NewGuid().ToString(),
               });

        var userNameText = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.WebApiAdmin.UserName.EnvVarName);
        var passwordText = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.WebApiAdmin.Password.EnvVarName);
        var emailText = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.WebApiAdmin.Email.EnvVarName);

        if (userNameText.IsNullOrWhiteSpace() || passwordText.IsNullOrWhiteSpace())
        {
            throw new ArgumentNullException($@"Environment variables ""{HostConfig.Environment.Variable.WebApiAdmin.UserName.EnvVarName}"" or ""{HostConfig.Environment.Variable.WebApiAdmin.Password.EnvVarName}"" is not set");
        }

        var passwordHasher = new PasswordHasher<AppUser>();
        var adminUser = new AppUser
        {
            Id = adminUserId,
            UserName = userNameText,
            NormalizedUserName = userNameText.ToUpper(),
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
        };

        if (emailText.NotNullNorWhiteSpace())
        {
            adminUser.Email = emailText;
            adminUser.NormalizedEmail = emailText.ToUpper();
        }

        var adminPerson = new AppPerson
        {
            Id = adminPersonId,
            FirstName = "Bohdan",
            LastName = "Shyryi",
            PatronymicName = "Ihorovych",
            UserId = adminUser.Id,
        };

        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, passwordText);

        builder.Entity<AppUser>()
               .HasData(adminUser);

        builder.Entity<AppPerson>()
               .HasData(adminPerson);

        builder.Entity<IdentityUserRole<Guid>>()
               .HasData(new IdentityUserRole<Guid>
               {
                   UserId = adminUserId,
                   RoleId = adminRoleId
               });

        builder.Entity<Publication>()
               .HasData(new Publication
               {
                   Id = Guid.NewGuid(),
                   Name =
                   """
                   We are on Web
                   """,
                   Description =
                   """
                   ## What's New?
                   ---
                   Hi!
                   Today we hosted our first ever website.

                   Here you can register as user and monitor your assigned lessons
                   """,
                   PublishedDateTime = DateTime.Now.AddHours(-1),
               });

        EFCoreDbContextUtil.ConfigureModel(builder, DbSchemaNaming);
    }

    #region Db Sets

    public DbSet<AppPerson> AppPeople { get; set; }

    public DbSet<Person> People { get; set; }

    public DbSet<AppUser> AppUsers { get; set; }

    public DbSet<AppRole> AppRoles { get; set; }

    public DbSet<LearningGroup> LearningGroups { get; set; }

    public DbSet<Lesson> Lessons { get; set; }

    public DbSet<LessonTemplate> LessonTemplates { get; set; }

    public DbSet<CalendarLesson> CalendarLessons { get; set; }

    public DbSet<DailyCalendarLesson> DailyCalendarLessons { get; set; }

    public DbSet<WeeklyCalendarLesson> WeeklyCalendarLessons { get; set; }

    public DbSet<WeekDay> WeekDays { get; set; }

    public DbSet<MonthlyCalendarLesson> MonthlyCalendarLessons { get; set; }

    public DbSet<YearMonth> YearMonths { get; set; }

    public DbSet<CustomCalendarLesson> CustomCalendarLessons { get; set; }

    public DbSet<LessonSchedule> LessonSchedules { get; set; }

    public DbSet<Message> Messages { get; set; }

    public DbSet<Publication> Publications { get; set; }

    #endregion
}
