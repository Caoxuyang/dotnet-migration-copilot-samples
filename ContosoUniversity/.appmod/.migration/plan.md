# Migration Plan: Windows Authentication to Microsoft Entra ID

## Project Context
- **Project**: ContosoUniversity
- **Current Framework**: .NET 8 (ASP.NET Core Web Application)
- **Current Authentication**: No explicit authentication (anonymous access)
- **Target**: Microsoft Entra ID authentication with ASP.NET Core
- **Migration Branch**: appmod/dotnet-migration-windowsad-to-entraid-20251014121032
- **Timestamp**: 20251014121032

## Current Authentication Implementation Analysis

### Current State:
- **No Authentication**: Application currently allows anonymous access
- **No Authorization**: Controllers and actions are not protected
- **No User Context**: No user information is tracked or used

### Target Authentication:
- **Microsoft Entra ID**: Azure Active Directory authentication
- **OpenID Connect**: Standard protocol for authentication
- **Claims-based**: User information available through claims
- **Role/Group-based Authorization**: Optional group membership checks

## Migration Strategy

This migration will add Microsoft Entra ID authentication to the application, protecting controllers and enabling user context.

### Required Dependencies:
- **Microsoft.Identity.Web**: Version 3.14.1
- **Microsoft.Identity.Web.UI**: Version 3.14.1

### Key Changes:
1. **Configuration**: Add AzureAd section to appsettings.json
2. **Authentication Services**: Configure OpenID Connect in Program.cs
3. **Authorization**: Add [Authorize] attributes to controllers
4. **User Context**: Enable access to user claims and information
5. **Sign-in/Sign-out**: Add authentication UI components

## Migration Tasks

### Phase 1: Add Microsoft Entra ID Dependencies
1. Add Microsoft.Identity.Web NuGet packages
2. Update project configuration

### Phase 2: Configure Authentication
1. Add AzureAd configuration section to appsettings.json
2. Configure authentication services in Program.cs
3. Add authentication middleware

### Phase 3: Protect Controllers
1. Add [Authorize] attributes to controllers requiring authentication
2. Update base controller to handle user context
3. Add authentication-related navigation

### Phase 4: Add Sign-in/Sign-out UI
1. Update layout to include sign-in/sign-out links
2. Add authentication-related views
3. Test authentication flow

### Phase 5: Testing and Validation
1. Verify authentication configuration
2. Test sign-in/sign-out functionality
3. Ensure authorized access control works
4. Run CVE vulnerability checks