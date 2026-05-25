using ProjectTracker.Core.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Трекер учебных проектов: тест ООП-модели ===");
Console.WriteLine();

var project = new StudyProject
{
    Title = "Курсовой проект по C#",
    Description = "Разработка REST API и веб-интерфейса для трекера проектов.",
    StudentName = "Налбуш Адриан",
    Priority = "High",
    Deadline = DateTime.Now.AddMonths(2)
};

Console.WriteLine($"Создан проект: {project.Title}");
Console.WriteLine($"Студент: {project.StudentName}");
Console.WriteLine($"Статус: {project.Status}");
Console.WriteLine();

project.ChangeStatus(ProjectStatus.InProgress);
Console.WriteLine($"После ChangeStatus(InProgress): {project.Status}");
Console.WriteLine();

project.ChangeStatus(ProjectStatus.OnReview);
Console.WriteLine($"После ChangeStatus(OnReview): {project.Status}");
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Готово. Закройте окно или нажмите Enter.");
if (!Console.IsInputRedirected)
{
    Console.ReadLine();
}
