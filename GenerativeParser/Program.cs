using API.Features.ParseContent;
using API.Features.ParseContent.GetContentTypes;
using Infrastructure;
using Infrastructure.ParseContent.DataBaseContext;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddMassTransit(configure =>
{
	configure.AddConsumer<ContentTypesChangedConsumer>();

	configure.AddEntityFrameworkOutbox<ParseContentDbContext>(outbox =>
	{
		outbox.UsePostgres();
		outbox.UseBusOutbox();
		outbox.QueryDelay = TimeSpan.FromSeconds(1);
		outbox.DuplicateDetectionWindow = TimeSpan.FromMinutes(30);
	});

	configure.AddConfigureEndpointsCallback((context, name, cfg) =>
	{
		cfg.UseMessageRetry(retry =>
		{
			retry.Exponential(
				retryLimit: 3,
				minInterval: TimeSpan.FromMilliseconds(200),
				maxInterval: TimeSpan.FromSeconds(5),
				intervalDelta: TimeSpan.FromMilliseconds(250));
		});

		// Outbox applies only for consumers that persist to ParseContentDbContext
		if (!name.Contains("ContentTypesChanged", StringComparison.OrdinalIgnoreCase))
		{
			cfg.UseEntityFrameworkOutbox<ParseContentDbContext>(context);
		}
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


builder.Services.AddParseContentFeature();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapParseContentEndpoints();

app.Run();
