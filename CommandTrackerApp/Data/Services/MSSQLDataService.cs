using CommandTrackerApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CommandTrackerApp.Data.Services
{
    public class MSSQLDataService(ApplicationDbContext context) : IDataService
    {
        public async Task DeleteProjectAsync(int id)
        {
            var projectItem = await context.ProjectItems
        .Include(p => p.Members)   // Загружаем связанных участников
        .Include(p => p.Tasks)     // Загружаем связанные задачи
        .FirstOrDefaultAsync(x => x.Id == id);

            if (projectItem != null)
            {
                if (projectItem.Tasks != null)
                    context.TaskItems.RemoveRange(projectItem.Tasks);

                if (projectItem.Members != null)
                    context.Persons.RemoveRange(projectItem.Members);

                context.ProjectItems.Remove(projectItem);
                await context.SaveChangesAsync();
            }
        }

        public async Task<ProjectItem> GetProjectAsync(int id)
        {
            // Получаем проект
            var project = await context.ProjectItems
                .Include(p => p.Members)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (project != null)
            {
                // Получаем все задачи для этого проекта
                var tasks = await context.TaskItems
                    .Where(t => t.ProjectItemId == id)  // Фильтруем по ID проекта
                    .Include(t => t.AssignedMember)     // Загружаем ответственных
                    .ToListAsync();

                // Присваиваем задачи проекту
                project.Tasks = tasks;
            }

            return project ?? new ProjectItem();
        }

        public async Task<IEnumerable<ProjectItem>> GetAllProjectsAsync()
        {
            return await context.ProjectItems
                .Include(p => p.Members)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.AssignedMember)
                .AsNoTracking()
                .ToArrayAsync();
        }

        public async Task SaveProjectAsync(ProjectItem project)
        {
            if (project.Id == 0)
            {
                // Создание нового проекта
                project.Description ??= "Отсутствует";
                await context.ProjectItems.AddAsync(project);
            }
            else
            {
                // Обновление существующего проекта
                var existingProject = await context.ProjectItems
                    .FirstOrDefaultAsync(x => x.Id == project.Id);

                if (existingProject != null)
                {
                    // Обновляем только простые поля, не трогая навигационные свойства
                    existingProject.Title = project.Title;
                    existingProject.Description = project.Description;
                    existingProject.Status = project.Status;
                    existingProject.PrivateStatus = project.PrivateStatus;
                    // CreatedDate не меняем - это дата создания

                    context.ProjectItems.Update(existingProject);
                }
                else
                {
                    throw new ArgumentException($"Project with ID {project.Id} not found");
                }
            }
            await context.SaveChangesAsync();
        }




        public async Task DeleteTaskAsync(ProjectItem project)
        {
            var task = await context.TaskItems
                .FirstOrDefaultAsync(x => x.ProjectItemId == project.Id);


            if (task != null)
            {
                context.TaskItems.Remove(task);
                await context.SaveChangesAsync();
            }
        }


        public async Task<TaskItem> GetTaskAsync(int id)
        {
            return await context.TaskItems.FirstAsync(x => x.Id == id);
        }

        

        public async Task SaveTaskAsync(TaskItem task, int projectId)
        {
            if (task.Id == 0)
            {
                task.Description ??= "Отсутствует";
                task.StartedDate ??= DateTime.Now;
                task.ProjectItemId = projectId;
                await context.TaskItems.AddAsync(task);
            }
            else
            {
                var existingTask = await context.TaskItems
                    .FirstOrDefaultAsync(x => x.Id == task.Id);

                if (existingTask != null)
                {
                    existingTask.Name = task.Name;
                    existingTask.Description = task.Description;
                    existingTask.Status = task.Status;
                    existingTask.StartedDate = task.StartedDate;
                    existingTask.FinishedDate = task.FinishedDate;
                    existingTask.AssignedMemberId = task.AssignedMemberId;

                    context.TaskItems.Update(existingTask);
                }
            }
            await context.SaveChangesAsync();
        }
















        public async Task<Person?> GetPersonAsync(int id)
        {
            return await context.Persons
                .Include(p => p.AssignedTasks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task SavePersonAsync(Person person, int projectId)
        {
            if (person.Id == 0)
            {
                person.Position = "Не указано";
                person.ProjectItemId = projectId;
                await context.Persons.AddAsync(person);

            }
            else
            {
                context.Persons.Update(person);
            }
            await context.SaveChangesAsync();
        }

        public async Task DeletePersonAsync(int id)
        {
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                // 1. Сначала обнуляем AssignedMemberId во всех задачах
                var tasks = await context.TaskItems
                    .Where(t => t.AssignedMemberId == id)
                    .ToListAsync();

                foreach (var task in tasks)
                {
                    task.AssignedMemberId = null;
                    task.AssignedMember = null;
                }

                // 2. Удаляем участника из всех проектов
                var projectsWithMember = await context.ProjectItems
                    .Include(p => p.Members)
                    .Where(p => p.Members.Any(m => m.Id == id))
                    .ToListAsync();

                foreach (var project in projectsWithMember)
                {
                    var memberToRemove = project.Members.FirstOrDefault(m => m.Id == id);
                    if (memberToRemove != null)
                    {
                        project.Members.Remove(memberToRemove);
                    }
                }

                // 3. Удаляем самого участника
                var person = await context.Persons.FindAsync(id);
                if (person != null)
                {
                    context.Persons.Remove(person);
                }

                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Person>> GetPersonsAsync(int projectId)
        {
            var project = await context.ProjectItems
                .Include(p => p.Members)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            return project?.Members ?? new List<Person>();
        }
    }
}
