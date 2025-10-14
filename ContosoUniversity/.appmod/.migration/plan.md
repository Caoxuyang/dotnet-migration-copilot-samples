# Migration Plan: .NET Framework 4.8 to .NET 8

## Project Context
- **Project**: ContosoUniversity
- **Current Framework**: .NET Framework 4.8 (ASP.NET MVC Web Application)
- **Target Framework**: .NET 8 (ASP.NET Core Web Application)
- **Migration Branch**: appmod/dotnet-migration-netframework48-to-net8-20251014121032
- **Timestamp**: 20251014121032

## Current .NET Framework Implementation Analysis

### Project Type:
- **Legacy .csproj format**: Traditional MSBuild project with packages.config
- **ASP.NET MVC Framework**: Using System.Web.Mvc, System.Web routing
- **Entity Framework Core 3.1.32**: Already using EF Core (good for migration)
- **Authentication**: Currently using Windows Authentication (IIS configuration)

### Dependencies Analysis:
- **Web Framework**: ASP.NET MVC 5.2.9 → ASP.NET Core MVC
- **Configuration**: System.Configuration → Microsoft.Extensions.Configuration
- **Dependency Injection**: Manual → Built-in ASP.NET Core DI
- **Hosting**: IIS/System.Web → Kestrel/Generic Host
- **Static Files**: System.Web optimization → ASP.NET Core Static Files

## Migration Strategy

This migration will transform the ASP.NET MVC Framework application to ASP.NET Core 8, maintaining the same functionality while modernizing the architecture.

### Key Changes:
1. **Project File**: Convert from legacy .csproj + packages.config to modern SDK-style
2. **Startup**: Replace Global.asax with Program.cs and Startup.cs
3. **Controllers**: Minimal changes (ASP.NET Core MVC is similar)
4. **Views**: Update Razor syntax and layout structure
5. **Configuration**: Replace Web.config with appsettings.json
6. **Dependencies**: Update all packages to .NET 8 compatible versions

## Migration Tasks

### Phase 1: Project Structure Modernization
1. Create new .NET 8 SDK-style project file
2. Migrate packages.config dependencies to PackageReference format
3. Update target framework to net8.0
4. Add ASP.NET Core package references

### Phase 2: Configuration Migration
1. Replace Web.config with appsettings.json
2. Migrate connection strings and app settings
3. Configure services in Program.cs
4. Set up middleware pipeline

### Phase 3: Application Startup Migration
1. Replace Global.asax with Program.cs
2. Configure dependency injection
3. Set up routing and MVC services
4. Configure static files and bundling

### Phase 4: Controllers and Views Update
1. Update controller base classes and using statements
2. Migrate views to use ASP.NET Core layout structure
3. Update bundling and minification configuration
4. Fix any compatibility issues

### Phase 5: Services and Models Update
1. Update NotificationService (already using Azure Service Bus)
2. Verify Entity Framework Core compatibility
3. Update any System.Web dependencies
4. Fix authentication and authorization

### Phase 6: Final Testing and Cleanup
1. Remove old project files
2. Verify all functionality works
3. Test compilation and runtime
4. Run CVE vulnerability checks