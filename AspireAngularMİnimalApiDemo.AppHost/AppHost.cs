var builder = DistributedApplication.CreateBuilder(args);
/*
 ❌ Angular ile aynı portları kullanma
4200 ❌
4300 ❌
5000 ❌ (çoğu backend burada)
✔ Aspire için güvenli aralık:
5001+
7000+
dashboard default (18888)
 */

builder.AddNpmApp("AngularFrontEnd", "../AngularDemo")
      .WithHttpEndpoint(port: 0, targetPort: 4200, env: "PORT", name: "AngularPort")
       .WithExternalHttpEndpoints();
// .WithHttpEndpoint(env: "PORT", port: 4200);
//.WithExternalHttpEndpoints();

builder.Build().Run();
