using Aspire.Hosting;
using Aspire.Hosting.MySql;

var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql")
    .WithImage("mysql:8.0")
    .WithDataVolume("mysql_data")
    .WithEnvironment("MYSQL_DATABASE", "app")
    .WithEnvironment("MYSQL_ROOT_HOST", "%");

var mysqldb = mysql.AddDatabase("app");
var api = builder.AddProject<Projects.ProjectTracker_Api>("api")
    .WithReference(mysql)
    .WaitFor(mysqldb)
    .WithExternalHttpEndpoints();

builder.Build().Run();
