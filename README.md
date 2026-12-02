# ASP.NET Core Template

Minimal ASP.NET Core API template for Adios, targeting .NET 10.

## Deploy

```sh
adios up
```

The template publishes the application during build and starts the published DLL
on `${PORT:-8080}` through `ASPNETCORE_URLS`.
