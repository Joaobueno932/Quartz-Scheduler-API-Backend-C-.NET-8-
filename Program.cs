using Quartz;
using Quartz.Impl;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Quartz Scheduler API");
app.MapPost("/schedule", async (HttpContext ctx) =>
{
    var msg = ctx.Request.Query["msg"].ToString();
    var seconds = int.TryParse(ctx.Request.Query["delay"], out var d) ? d : 5;

    var sched = await StdSchedulerFactory.GetDefaultScheduler();
    await sched.Start();
    var job = JobBuilder.Create<PrintJob>().UsingJobData("msg", msg).WithIdentity(Guid.NewGuid().ToString()).Build();
    var trigger = TriggerBuilder.Create().StartAt(DateTimeOffset.UtcNow.AddSeconds(seconds)).Build();
    await sched.ScheduleJob(job, trigger);

    return Results.Ok(new { scheduled = true, msg, seconds });
});

app.Run();

public class PrintJob : IJob
{
    public Task Execute(IJobExecutionContext context)
    {
        var msg = context.MergedJobDataMap.GetString("msg") ?? "(sem mensagem)";
        Console.WriteLine($"[{DateTime.UtcNow:O}] JOB -> {msg}");
        return Task.CompletedTask;
    }
}
