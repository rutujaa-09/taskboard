using TaskBoard.Api.Models;

namespace TaskBoard.Api.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (db.Projects.Any()) return;

        var now = DateTime.UtcNow;

        var projects = new List<Project>
        {
            new() { Name = "Website Redesign", Description = "Redesign the company website with new branding", CreatedAt = now.AddDays(-30) },
            new() { Name = "Mobile App v2", Description = "Second version of the mobile application", CreatedAt = now.AddDays(-20) },
            new() { Name = "API Integration", Description = "Integrate third-party payment and analytics APIs", CreatedAt = now.AddDays(-10) },
        };

        db.Projects.AddRange(projects);
        await db.SaveChangesAsync();

        var tasks = new List<TaskItem>
        {
            new() { ProjectId = projects[0].Id, Title = "Design mockups", Description = "Create Figma mockups for all pages", Priority = Priority.High, Status = Models.TaskStatus.Done, DueDate = now.AddDays(-5), CreatedAt = now.AddDays(-28), UpdatedAt = now.AddDays(-10) },
            new() { ProjectId = projects[0].Id, Title = "Implement home page", Description = "Build the new home page in React", Priority = Priority.High, Status = Models.TaskStatus.InProgress, DueDate = now.AddDays(5), CreatedAt = now.AddDays(-15), UpdatedAt = now.AddDays(-2) },
            new() { ProjectId = projects[0].Id, Title = "SEO optimization", Description = "Add meta tags and sitemap", Priority = Priority.Medium, Status = Models.TaskStatus.Todo, DueDate = now.AddDays(15), CreatedAt = now.AddDays(-10), UpdatedAt = now.AddDays(-10) },
            new() { ProjectId = projects[0].Id, Title = "Accessibility audit", Priority = Priority.Low, Status = Models.TaskStatus.Todo, DueDate = now.AddDays(20), CreatedAt = now.AddDays(-8), UpdatedAt = now.AddDays(-8) },

            new() { ProjectId = projects[1].Id, Title = "Setup React Native", Description = "Initialize project and configure navigation", Priority = Priority.Critical, Status = Models.TaskStatus.Done, CreatedAt = now.AddDays(-18), UpdatedAt = now.AddDays(-15) },
            new() { ProjectId = projects[1].Id, Title = "Auth flow", Description = "Implement login and registration screens", Priority = Priority.High, Status = Models.TaskStatus.Review, DueDate = now.AddDays(2), CreatedAt = now.AddDays(-14), UpdatedAt = now.AddDays(-1) },
            new() { ProjectId = projects[1].Id, Title = "Push notifications", Priority = Priority.Medium, Status = Models.TaskStatus.Todo, DueDate = now.AddDays(10), CreatedAt = now.AddDays(-5), UpdatedAt = now.AddDays(-5) },
            new() { ProjectId = projects[1].Id, Title = "Overdue task example", Priority = Priority.High, Status = Models.TaskStatus.InProgress, DueDate = now.AddDays(-3), CreatedAt = now.AddDays(-12), UpdatedAt = now.AddDays(-3) },

            new() { ProjectId = projects[2].Id, Title = "Stripe integration", Description = "Add payment processing with Stripe", Priority = Priority.Critical, Status = Models.TaskStatus.InProgress, DueDate = now.AddDays(7), CreatedAt = now.AddDays(-8), UpdatedAt = now.AddDays(-1) },
            new() { ProjectId = projects[2].Id, Title = "Analytics dashboard", Priority = Priority.Medium, Status = Models.TaskStatus.Todo, DueDate = now.AddDays(14), CreatedAt = now.AddDays(-6), UpdatedAt = now.AddDays(-6) },
        };

        db.Tasks.AddRange(tasks);
        await db.SaveChangesAsync();

        var comments = new List<Comment>
        {
            new() { TaskId = tasks[0].Id, Author = "Alice", Body = "Mockups look great! Just a few color tweaks needed.", CreatedAt = now.AddDays(-12) },
            new() { TaskId = tasks[0].Id, Author = "Bob", Body = "Approved. Moving to implementation.", CreatedAt = now.AddDays(-10) },
            new() { TaskId = tasks[1].Id, Author = "Alice", Body = "Started working on the hero section.", CreatedAt = now.AddDays(-3) },
            new() { TaskId = tasks[5].Id, Author = "Charlie", Body = "Auth screens are ready for review.", CreatedAt = now.AddDays(-2) },
            new() { TaskId = tasks[8].Id, Author = "Bob", Body = "Stripe test keys configured. Working on webhook handling.", CreatedAt = now.AddDays(-1) },
        };

        db.Comments.AddRange(comments);
        await db.SaveChangesAsync();
    }
}
