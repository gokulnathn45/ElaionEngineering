using System.Text.RegularExpressions;
using ElaionEngineering.Application.Common;
using ElaionEngineering.Application.DTOs;

namespace ElaionEngineering.Application.Validation;

public static class ContactEnquiryValidator
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex PhoneRegex = new(
        @"^[\+]?[(]?[0-9]{1,4}[)]?[-\s\./0-9]{4,20}$",
        RegexOptions.Compiled);

    public static Result Validate(ContactEnquiryDto enquiry)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(enquiry.Name))
        {
            errors.Add("Name is required.");
        }
        else if (enquiry.Name.Trim().Length > 100)
        {
            errors.Add("Name cannot exceed 100 characters.");
        }

        if (!string.IsNullOrWhiteSpace(enquiry.CompanyName) && enquiry.CompanyName.Trim().Length > 120)
        {
            errors.Add("Company Name cannot exceed 120 characters.");
        }

        if (string.IsNullOrWhiteSpace(enquiry.Email))
        {
            errors.Add("Email address is required.");
        }
        else if (enquiry.Email.Trim().Length > 150)
        {
            errors.Add("Email address cannot exceed 150 characters.");
        }
        else if (!EmailRegex.IsMatch(enquiry.Email.Trim()))
        {
            errors.Add("Please provide a valid email address.");
        }

        if (!string.IsNullOrWhiteSpace(enquiry.PhoneNumber))
        {
            var trimmedPhone = enquiry.PhoneNumber.Trim();
            if (trimmedPhone.Length > 30)
            {
                errors.Add("Phone number cannot exceed 30 characters.");
            }
            else if (!PhoneRegex.IsMatch(trimmedPhone))
            {
                errors.Add("Please provide a valid phone number format.");
            }
        }

        if (!string.IsNullOrWhiteSpace(enquiry.IndustryOrService) && enquiry.IndustryOrService.Trim().Length > 100)
        {
            errors.Add("Plant solution or service selection cannot exceed 100 characters.");
        }

        if (!string.IsNullOrWhiteSpace(enquiry.PlantCapacity) && enquiry.PlantCapacity.Trim().Length > 50)
        {
            errors.Add("Plant capacity cannot exceed 50 characters.");
        }

        if (!string.IsNullOrWhiteSpace(enquiry.ScopeOfWork) && enquiry.ScopeOfWork.Trim().Length > 100)
        {
            errors.Add("Scope of work selection cannot exceed 100 characters.");
        }

        if (!string.IsNullOrWhiteSpace(enquiry.ProjectLocation) && enquiry.ProjectLocation.Trim().Length > 150)
        {
            errors.Add("Project location cannot exceed 150 characters.");
        }

        if (string.IsNullOrWhiteSpace(enquiry.Message))
        {
            errors.Add("Project requirements or message is required.");
        }
        else
        {
            var trimmedMessage = enquiry.Message.Trim();
            if (trimmedMessage.Length < 10)
            {
                errors.Add("Message must be at least 10 characters long.");
            }
            else if (trimmedMessage.Length > 3000)
            {
                errors.Add("Message cannot exceed 3000 characters.");
            }
        }

        return errors.Count == 0 ? Result.Success() : Result.Failure(errors);
    }
}
