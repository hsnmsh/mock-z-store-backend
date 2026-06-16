var builder = DistributedApplication.CreateBuilder(args);


builder.AddProject<Projects.MockZStore_StoreManagmentApi>("StoreManagmentApi");


builder.Build().Run();
