
using Infrastructure.ParseContent.DataBaseContext;
using MassTransit;
using WorkerService;
using WorkerService.Features.ParseContent;
using WorkerService.Features.ParseContent.ContentTypesUpdate;
using WorkerService.Features.ParseContent.JobStatusUpdate;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddMassTransit(configure =>
{
	configure.AddConsumer<ParseContentConsumer>();

	configure.AddEntityFrameworkOutbox<ParseContentDbContext>(outbox =>
	{
		outbox.UsePostgres();
		outbox.UseBusOutbox();

		outbox.QueryDelay = TimeSpan.FromSeconds(1);
		outbox.DuplicateDetectionWindow = TimeSpan.FromMinutes(30);
	});

	configure.AddConfigureEndpointsCallback((context, name, cfg) =>
	{
		cfg.UseEntityFrameworkOutbox<ParseContentDbContext>(context);
		cfg.UseMessageRetry(retry =>
		{
			retry.Exponential(
				retryLimit: 3,
				minInterval: TimeSpan.FromMilliseconds(200),
				maxInterval: TimeSpan.FromSeconds(5),
				intervalDelta: TimeSpan.FromMilliseconds(250));
		});
	});

	configure.UsingRabbitMq((context, config) =>
	{
		config.Host(new Uri(builder.Configuration["RabbitMQ:Host"]!), h =>
		{
			h.Username(builder.Configuration["RabbitMQ:Username"]!);
			h.Password(builder.Configuration["RabbitMQ:Password"]!);
		});

		config.ConfigureEndpoints(context);
	});
});

builder.Services.AddScoped<ContentTypesPublisher>();
builder.Services.AddHostedService<ContentTypesStartupService>();
builder.Services.ConfigureParsers();
builder.Services.AddScoped<JobStatusUpdateHandler>();
builder.Services.AddSignalR();

//Add CORS
builder.Services.AddCors(options =>
{
	options.AddDefaultPolicy(policy =>
	{
		policy.WithOrigins("http://localhost:1111")
			  .SetIsOriginAllowed(_ => true)
			  .AllowAnyMethod()
			  .AllowAnyHeader()
			  .AllowCredentials();
	});
});

var app = builder.Build();

app.UseCors();

app.Run();
