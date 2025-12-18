using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Stuart.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    // Servicio de Facturación
    serviceBuilder.AddService<FacturaService>();
    serviceBuilder.AddServiceEndpoint<FacturaService, IFacturaService>(new BasicHttpBinding(), "/FacturaService.svc");
});

// Habilitar el servicio de metadata
var serviceMetadata = app.Services.GetRequiredService<ServiceMetadataBehavior>();
serviceMetadata.HttpGetEnabled = true;

app.Run();
