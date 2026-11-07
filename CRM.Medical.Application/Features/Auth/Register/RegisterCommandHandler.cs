using System.Text.Json;
using CRM.Medical.Application.Auth;
using CRM.Medical.Application.Common.Time;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Application.Features.Users.Services;
using CRM.Medical.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CRM.Medical.Application.Features.Auth.Register;

public sealed class RegisterCommandHandler(
    UserManager<User> userManager,
    IDateTimeProvider dateTimeProvider,
    IEmailVerificationSender emailSender,
    IPhoneOtpService phoneOtpService)
    : IRequestHandler<RegisterCommand, RegisterResponse>
{
    public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        await phoneOtpService.EnsureVerifiedAsync(request.PhoneNumber, request.PhoneVerificationToken, cancellationToken);

        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            throw new ApplicationConflictException(
                $"An account with email '{request.Email}' already exists.");

        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            City = request.City,
            PhoneNumber = request.PhoneNumber,
            ProfileMetadata = BuildProfileMetadata(request),
            IsActive = true,
            EmailConfirmed = false, // requires email verification
            CreatedAt = dateTimeProvider.UtcNow
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
            throw new ApplicationBadRequestException(
                string.Join("; ", createResult.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(user, request.Role);

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        await emailSender.SendAsync(user.Email!, token, cancellationToken);

        return new RegisterResponse(
            "Registration successful. Please check your email to verify your account.");
    }

    private static JsonDocument? BuildProfileMetadata(RegisterCommand request)
    {
        object? profile = request.Role.ToLowerInvariant() switch
        {
            "patient" => new { patient = new { age = request.Age, gender = request.Gender } },
            "doctor" => new { doctor = new { specialization = request.Specialization } },
            "labpartner" => new { labPartner = new { labName = request.LabName } },
            _ => null
        };
        return profile is null ? null : JsonDocument.Parse(JsonSerializer.Serialize(profile));
    }
}
