# Custom Validation Attributes

This folder contains custom validation attributes that have been moved from the Fasel project to VuexyBase.Domain for reuse across VuexyBase projects.

## Available Validation Attributes

### 1. ValidSaudiPhoneAttribute
Validates Saudi phone numbers with support for local and international formats.

```csharp
[ValidSaudiPhone] // Required, accepts local or international
[ValidSaudiPhone("no")] // Optional, accepts local or international  
[ValidSaudiPhone(1)] // Required, local only (5XXXXXXXX or 05XXXXXXXX)
[ValidSaudiPhone(1, "no")] // Optional, local only
```

### 2. ValidEmailAttribute
Validates email addresses with proper format checking.

```csharp
[ValidEmail] // Required email
[ValidEmail("no")] // Optional email
```

### 3. TextValidAttribute
Validates text length with min/max constraints.

```csharp
[TextValid(5, 100)] // Between 5 and 100 characters
[TextValid(50)] // Maximum 50 characters
```

### 4. ValidNumberAttribute
Validates numbers with range constraints and format options.

```csharp
[ValidNumber(0, 100)] // Between 0 and 100
[ValidNumber(100)] // Maximum 100
[ValidNumber(AllowSign = true)] // Allow negative numbers
[ValidNumber(AllowDecimal = true)] // Allow decimal numbers
```

### 5. ValidPasswordAttribute
Validates password strength with minimum length.

```csharp
[ValidPassword] // Minimum 6 characters
[ValidPassword(MinLength = 8)] // Minimum 8 characters
```

### 6. ValidImagesAttribute
Validates image file uploads with count and format constraints.

```csharp
[ValidImages(1, 5)] // Between 1 and 5 images
[ValidImages("jpg", "png")] // Only JPG and PNG files
[ValidImages(1, 3, "jpg", "png")] // 1-3 JPG/PNG files
```

### 7. RequireAttribute
Custom required field validation with Arabic/English messages.

```csharp
[Require("هذا الحقل مطلوب")] // Arabic message
[Require("هذا الحقل مطلوب", "This field is required")] // Both languages
```

### 8. ValidSaudiNationalIdAttribute
Validates Saudi National ID with Luhn algorithm check.

```csharp
[ValidSaudiNationalId] // Required Saudi National ID
[ValidSaudiNationalId("no")] // Optional Saudi National ID
```

### 9. ValidSaudiCommercialRegistrationAttribute
Validates Saudi Commercial Registration numbers.

```csharp
[ValidSaudiCommercialRegistration] // Required CR number
[ValidSaudiCommercialRegistration("no")] // Optional CR number
```

### 10. ValidLinkAttribute
Validates URLs and domains.

```csharp
[ValidLink] // Required valid URL or domain
[ValidLink("no")] // Optional valid URL or domain
```

### 11. ValidTaxNumberAttribute
Validates Saudi Tax Numbers (10 or 15 digits).

```csharp
[ValidTaxNumber] // Required tax number
[ValidTaxNumber("no")] // Optional tax number
```

### 12. LatAttribute / LngAttribute
Validates latitude and longitude coordinates.

```csharp
[Lat] // Required latitude (-90 to 90)
[Lng] // Required longitude (-180 to 180)
[Lat("no")] // Optional latitude
[Lng("no")] // Optional longitude
```

### 13. TodayAttribute
Validates dates that are today or in the future.

```csharp
[Today] // Required, must be today or future
[Today("no")] // Optional, must be today or future
```

### 14. CompareDateAttribute
Compares two date fields.

```csharp
[CompareDate("StartDate")] // Must be >= StartDate
[CompareDate("StartDate", AllowEqual = false)] // Must be > StartDate
```

### 15. ConfirmPasswordAttribute
Confirms password matches another field.

```csharp
[ConfirmPassword("Password")] // Must match Password field
[ConfirmPassword("Password", "no")] // Optional confirmation
```

### 16. ValidPdfFilesAttribute
Validates PDF file uploads.

```csharp
[ValidPdfFiles(1, 3)] // Between 1 and 3 PDF files
```

## Setup Instructions

### 1. Register the Validation Provider

In your `Program.cs` or `Startup.cs`, register the custom validation provider:

```csharp
builder.Services.AddSingleton<IValidationAttributeAdapterProvider, validationProvider>();
```

### 2. Configure Language Helper

Configure the LanguageHelper to detect the current language:

```csharp
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
// Then in your startup code:
LanguageHelper.Configure(serviceProvider.GetRequiredService<IHttpContextAccessor>());
```

### 3. Usage in ViewModels/DTOs

```csharp
public class UserRegistrationViewModel
{
    [ValidSaudiPhone]
    public string PhoneNumber { get; set; }
    
    [ValidEmail]
    public string Email { get; set; }
    
    [TextValid(6, 50)]
    public string FullName { get; set; }
    
    [ValidPassword(MinLength = 8)]
    public string Password { get; set; }
    
    [ConfirmPassword("Password")]
    public string ConfirmPassword { get; set; }
    
    [ValidSaudiNationalId]
    public string NationalId { get; set; }
}
```

## Features

- **Bilingual Support**: All validation messages support Arabic and English
- **Client-Side Validation**: All attributes support unobtrusive client-side validation
- **Flexible Configuration**: Most attributes support optional/required modes
- **Saudi-Specific Validations**: Specialized validators for Saudi phone numbers, National ID, Commercial Registration, etc.
- **File Upload Validation**: Support for image and PDF file validation with count and format constraints

## Dependencies

The validation attributes require the following NuGet packages (already included in VuexyBase.Domain):
- Microsoft.AspNetCore.Mvc.DataAnnotations
- Microsoft.AspNetCore.Mvc.Core  
- Microsoft.Extensions.Localization.Abstractions
- Microsoft.AspNetCore.Http.Features
