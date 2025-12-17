using CommandTrackerApp.Data.Interfaces;

namespace CommandTrackerApp.Data.Services
{
    public class MemoryDataService : IDataService
    {
        private IEnumerable<ProjectItem> projects { get; } = [
            new () { Id = 1, Title = "Нахождение костного мозга", Description = "Создание алгоритмического аппарата", CreatedDate = DateTime.Now, PrivateStatus = 1, Status = 1, Members = members1, Tasks = tasks1 },
            new () { Id = 2, Title = "Создание сайта для накрутки", Description = "Создание сайта для накрутки лайков и комменатриев в социальных сетях", CreatedDate = DateTime.Now, PrivateStatus = 2, Status = 1, Members = members2, Tasks = tasks2 },
            new () { Id = 3, Title = "Создание БПЛА-гида для туристов", Description = "Создание управляемого квадрокоптера-гида", CreatedDate = DateTime.Now, PrivateStatus = 1, Status = 2, Members = members3, Tasks = tasks3 }
        ];


        private static List<Person> members1 = new List<Person>
        {
            new Person { Id = 1, FirstName = "Мария", MiddleName = "Костьянова", LastName = "Константиновна", Position = "Team лидер" },
            new Person { Id = 2, FirstName = "Игорь", MiddleName = "Петросянов", LastName = "Харисович", Position = "FrontEnd - разработчик" }

        };

        private static List<TaskItem> tasks1 = new List<TaskItem>
        {
            new TaskItem {Id = 1, AssignedMember = members1[0], Description = "Распределить задачи между всеми", Name = "Распределение обязанностей", Status = 1, StartedDate = DateTime.Now, FinishedDate = DateTime.Now},
            new TaskItem {Id = 2, AssignedMember = members1[1], Description = "Напсиать сайт для рекламы бизнес-логики", Name = "Пиар продукта", Status = 2, StartedDate = DateTime.Now, FinishedDate = DateTime.Now},
        };




        private static List<Person> members2 = new List<Person>
        {
            new Person { Id = 1, FirstName = "Евдокия", MiddleName = "Маристина", LastName = "Евгеньевна", Position = "Веб - разработчик" },
            new Person { Id = 2, FirstName = "Константин", MiddleName = "Михайлов", LastName = "Васильевич", Position = "SMM - специалист" }

        };

        private static List<TaskItem> tasks2 = new List<TaskItem>
        {
            new TaskItem {Id = 1, AssignedMember = members2[0], Description = "Сверстать дизайн сайта", Name = "Вёрстка сайта", Status = 2, StartedDate = DateTime.Now, FinishedDate = DateTime.Now},
            new TaskItem {Id = 2, AssignedMember = members2[1], Description = "Договориться о встрече с заказчиком", Name = "Догвориться о встрече", Status = 1, StartedDate = DateTime.Now, FinishedDate = DateTime.Now},
        };




        private static List<Person> members3 = new List<Person>
        {
            new Person { Id = 1, FirstName = "Дарина", MiddleName = "Уриеновна", LastName = "Данииловна", Position = "Инжинер" },
            new Person { Id = 2, FirstName = "Максим", MiddleName = "Расторгуев", LastName = "Данильевич", Position = "Программист" }

        };

        private static List<TaskItem> tasks3 = new List<TaskItem>
        {
            new TaskItem {Id = 1, AssignedMember = members3[0], Description = "Спаять плату контроллера датчика температуры", Name = "Спаивание платы", Status = 2, StartedDate = DateTime.Now, FinishedDate = DateTime.Now},
            new TaskItem {Id = 2, AssignedMember = members3[1], Description = "Запрограммировать контроллер памяти речи", Name = "Запрограммировать контроллер", Status = 3, StartedDate = DateTime.Now, FinishedDate = DateTime.Now},
        };




        public async Task<IEnumerable<ProjectItem>> GetAllProjectsAsync()
        {
            return await Task.FromResult(projects);
        }

        public Task SaveProjectAsync(ProjectItem project)
        {
            throw new NotImplementedException();
        }

        public Task<ProjectItem> GetProjectAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProjectAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<TaskItem> GetTaskAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task SaveTaskAsync(TaskItem task, int projectId)
        {
            throw new NotImplementedException();
        }

        public Task DeleteTaskAsync(ProjectItem project)
        {
            throw new NotImplementedException();
        }

        public Task<Person?> GetPersonAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task DeletePersonAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Person>> GetPersonsAsync(int projectId)
        {
            throw new NotImplementedException();
        }

        public Task SavePersonAsync(Person person, int projectId)
        {
            throw new NotImplementedException();
        }
    }
}
