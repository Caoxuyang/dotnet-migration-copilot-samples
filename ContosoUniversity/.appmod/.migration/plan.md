# Migration Plan: Local File IO to Azure Blob Storage

## Project Context
- **Project**: ContosoUniversity
- **Current Framework**: .NET 8 (ASP.NET Core Web Application)
- **Current Storage**: Local file system for teaching material images
- **Target**: Azure Blob Storage with Managed Identity
- **Migration Branch**: appmod/dotnet-migration-localfiles-to-azureblob-20251014121032
- **Timestamp**: 20251014121032

## Current File Storage Implementation Analysis

### Files with File Operations:
1. `Controllers/CoursesController.cs` - Main file upload/download operations
   - Create action: File upload with validation (image files, 5MB limit)
   - Edit action: File replacement with old file deletion
   - Delete action: File deletion when course is deleted

### Current File Operations Pattern:
- **Upload Directory**: `~/Uploads/TeachingMaterials/`
- **File Types**: Image files (.jpg, .jpeg, .png, .gif, .bmp)
- **File Size Limit**: 5MB maximum
- **File Naming**: `course_{courseId}_{guid}{extension}`
- **Storage Path**: Stored as `~/Uploads/TeachingMaterials/{filename}` in database
- **File Operations**: Create directory, save file, delete old files

### Required Dependencies:
- **Azure.Storage.Blobs**: Version 12.24.0
- **Azure.Identity**: Version 1.14.0 (already present)

## Migration Strategy

This migration will replace local file system operations with Azure Blob Storage, maintaining the same functionality while adding cloud scalability and reliability.

### Key Changes:
1. **Storage Location**: Local file system → Azure Blob Storage container
2. **File Access**: Local file paths → Blob URLs or SAS tokens
3. **File Operations**: File.SaveAs → BlobClient.Upload, File.Delete → BlobClient.Delete
4. **Configuration**: Add Azure Storage configuration
5. **Service Layer**: Create blob storage service for file operations

## Migration Tasks

### Phase 1: Add Azure Blob Storage Dependencies
1. Add Azure.Storage.Blobs NuGet package
2. Add Azure Storage configuration

### Phase 2: Create Blob Storage Service
1. Create IBlobStorageService interface
2. Implement BlobStorageService with Azure Blob Storage operations
3. Configure dependency injection

### Phase 3: Update Configuration
1. Add Azure Storage Blob configuration to appsettings.json
2. Configure blob container settings

### Phase 4: Migrate File Operations
1. Replace file upload logic in CoursesController
2. Replace file deletion logic in CoursesController
3. Update file path handling to use blob URLs
4. Maintain validation and error handling

### Phase 5: Testing and Cleanup
1. Verify blob storage operations work correctly
2. Test file upload, update, and delete scenarios
3. Run CVE vulnerability checks
4. Remove local file handling code

## Blob Storage Architecture

### Container Structure:
- **Container Name**: `teaching-materials`
- **Blob Naming**: `course-{courseId}-{guid}.{extension}`
- **Access Level**: Private (requires authentication)
- **File Types**: Same image validation (.jpg, .jpeg, .png, .gif, .bmp)
- **Size Limits**: Same 5MB limit maintained