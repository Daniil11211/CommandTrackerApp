namespace CommandTrackerApp.Data.Interfaces
{
    public interface IDataService
    {
        Task<IEnumerable<ProjectItem>> GetAllProjectsAsync();
        Task SaveProjectAsync(ProjectItem project);
        Task<ProjectItem> GetProjectAsync(int id);
        Task DeleteProjectAsync(int id);
        Task SaveTaskAsync(TaskItem task, int projectId);
        Task DeleteTaskAsync(ProjectItem project);
        Task<TaskItem> GetTaskAsync(int id);
        Task<Person?> GetPersonAsync(int id);
        Task SavePersonAsync(Person person, int projectId);
        Task DeletePersonAsync(int id);
        Task<List<Person>> GetPersonsAsync(int projectId);
    }
}
