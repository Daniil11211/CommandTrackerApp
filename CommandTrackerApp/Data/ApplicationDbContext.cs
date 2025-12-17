using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace CommandTrackerApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public virtual DbSet<ProjectItem> ProjectItems { get; set; }
        public virtual DbSet<Person> Persons { get; set; }
        public virtual DbSet<TaskItem> TaskItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ProjectItem>().HasData([
                new {
                    Id = 1,
                    Title = "Нахождение костного мозга",
                    Description = "Создание алгоритмического аппарата",
                    CreatedDate = DateTime.Now,
                    PrivateStatus = 1,
                    Status = 1
                },
                new {
                    Id = 2,
                    Title = "Создание сайта для накрутки",
                    Description = "Создание сайта для накрутки лайков и комменатриев",
                    CreatedDate = DateTime.Now,
                    PrivateStatus = 2,
                    Status = 1
                },
                new {
                    Id = 3,
                    Title = "Создание БПЛА-гида для туристов",
                    Description = "Создание управляемого квадрокоптера-гида",
                    CreatedDate = DateTime.Now,
                    PrivateStatus = 1,
                    Status = 2
                }
         ]);

            builder.Entity<Person>().HasData([
                // Участники проекта 1                
                new {
                    Id = 101,
                    FirstName = "Мария",
                    MiddleName = "Костьянова",
                    LastName = "Константиновна",
                    Position = "Team лидер",
                    ProjectItemId = 1  // ← ВНЕШНИЙ КЛЮЧ
                },
                new {
                    Id = 102,
                    FirstName = "Игорь",
                    MiddleName = "Петросянов",
                    LastName = "Харисович",
                    Position = "FrontEnd - разработчик",
                    ProjectItemId = 1  // ← ВНЕШНИЙ КЛЮЧ
                },
                
                // Участники проекта 2
                new {
                    Id = 201,
                    FirstName = "Евдокия",
                    MiddleName = "Маристина",
                    LastName = "Евгеньевна",
                    Position = "Веб - разработчик",
                    ProjectItemId = 2  // ← ВНЕШНИЙ КЛЮЧ
                },

                new {
                    Id = 202,
                    FirstName = "Константин",
                    MiddleName = "Михайлов",
                    LastName = "Васильевич",
                    Position = "SMM - специалист",
                    ProjectItemId = 2  // ← ВНЕШНИЙ КЛЮЧ
                },

                //Участники проекта 3
                new {
                    Id = 301,
                    FirstName = "Дарина",
                    MiddleName = "Уриеновна",
                    LastName = "Данииловна",
                    Position = "Инжинер",
                    ProjectItemId = 3  // ← ВНЕШНИЙ КЛЮЧ
                },

                new {
                    Id = 302,
                    FirstName = "Максим",
                    MiddleName = "Расторгуев",
                    LastName = "Данильевич",
                    Position = "Программист",
                    ProjectItemId = 3  // ← ВНЕШНИЙ КЛЮЧ
                },
         ]);

            builder.Entity<TaskItem>().HasData([
                // Задачи проекта 1
                new {
                    Id = 1001,
                    Name = "Распределение обязанностей",
                    Description = "Распределить задачи между всеми",
                    Status = 1,
                    StartedDate = DateTime.Now,
                    FinishedDate = DateTime.Now,
                    ProjectItemId = 1,      // ← Внешний ключ на проект
                    AssignedMemberId = 101  // ← Внешний ключ на участника
                },

                new {
                    Id = 1002,
                    Name = "Пиар продукта",
                    Description = "Написать сайт для рекламы бизнес-логики",
                    Status = 2,
                    StartedDate = DateTime.Now,
                    FinishedDate = DateTime.Now,
                    ProjectItemId = 1,      // ← Внешний ключ на проект
                    AssignedMemberId = 102  // ← Внешний ключ на участника
                },
                
                // Задачи проекта 2
                new {
                    Id = 2001,
                    Description = "Сверстать дизайн сайта",
                    Name = "Вёрстка сайта",
                    Status = 2,
                    StartedDate = DateTime.Now,
                    FinishedDate = DateTime.Now,
                    ProjectItemId = 2,      // ← Внешний ключ на проект
                    AssignedMemberId = 201  // ← Внешний ключ на участника
                },
                new {
                    Id = 2002,
                    Description = "Договориться о встрече с заказчиком",
                    Name = "Догвориться о встрече",
                    Status = 1,
                    StartedDate = DateTime.Now,
                    FinishedDate = DateTime.Now,
                    ProjectItemId = 2,      // ← Внешний ключ на проект
                    AssignedMemberId = 202  // ← Внешний ключ на участника
                },

                // Задачи проекта 3
                new {
                    Id = 3001,
                    Description = "Спаять плату контроллера датчика температуры",
                    Name = "Спаивание платы",
                    Status = 2,
                    StartedDate = DateTime.Now,
                    FinishedDate = DateTime.Now,
                    ProjectItemId = 3,      // ← Внешний ключ на проект
                    AssignedMemberId = 301  // ← Внешний ключ на участника
                },
                new {
                    Id = 3002,
                    Description = "Запрограммировать контроллер памяти речи",
                    Name = "Запрограммировать контроллер",
                    Status = 3,
                    StartedDate = DateTime.Now,
                    FinishedDate = DateTime.Now,
                    ProjectItemId = 3,      // ← Внешний ключ на проект
                    AssignedMemberId = 302  // ← Внешний ключ на участника
                },
            ]);
        }
    }
}
