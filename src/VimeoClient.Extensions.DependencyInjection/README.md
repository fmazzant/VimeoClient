# Mafesoft.VimeoClient.Extensions.DependencyInjection

[![NuGet](https://img.shields.io/nuget/v/Mafesoft.VimeoClient.Extensions.DependencyInjection?style=flat-square&label=nuget)](https://www.nuget.org/packages/Mafesoft.VimeoClient.Extensions.DependencyInjection)
[![Downloads](https://img.shields.io/nuget/dt/Mafesoft.VimeoClient.Extensions.DependencyInjection?style=flat-square&label=downloads)](https://www.nuget.org/packages/Mafesoft.VimeoClient.Extensions.DependencyInjection)
[![Build](https://img.shields.io/github/actions/workflow/status/fmazzant/VimeoClient/ci.yml?branch=main&style=flat-square&label=build)](https://github.com/fmazzant/VimeoClient/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue?style=flat-square)](https://github.com/fmazzant/VimeoClient/blob/main/LICENSE)

Registers [Mafesoft.VimeoClient](https://www.nuget.org/packages/Mafesoft.VimeoClient) in the `Microsoft.Extensions`
dependency injection (ASP.NET Core, worker services, MAUI).

Target frameworks: .NET 10, .NET 8, .NET Standard 2.0.

```
dotnet add package Mafesoft.VimeoClient.Extensions.DependencyInjection
```

```c#
// appsettings.json: { "Vimeo": { "AccessToken": "...", "MaxRetries": 3 } }
builder.Services.AddVimeoClient(builder.Configuration.GetSection("Vimeo"));

// or in code
builder.Services.AddVimeoClient(options => options.AccessToken = builder.Configuration["Vimeo:AccessToken"]);
```

```c#
public class VideoService(IVimeoVideos videos)          // or IVimeo for the whole client
{
    public Task<RestResult<Video>> GetAsync(int id) => videos.GetSpecificVideoAsync(id);
}
```

- `Vimeo`, `IVimeo` and `VimeoProperties` are singletons; every section has its interface (`IVimeoVideos`,
  `IVimeoUsers`, ...), registered too.
- The interfaces make the client easy to mock in the tests of the application.

See the [documentation](https://github.com/fmazzant/VimeoClient#dependency-injection) and the
[changelog](https://github.com/fmazzant/VimeoClient/blob/main/CHANGELOG.md).

Licensed under the [MIT License](https://github.com/fmazzant/VimeoClient/blob/main/LICENSE).
