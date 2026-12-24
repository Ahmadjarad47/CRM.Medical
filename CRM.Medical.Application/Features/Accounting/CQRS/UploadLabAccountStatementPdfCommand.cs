using CRM.Medical.Application.Features.Accounting.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed record UploadLabAccountStatementPdfCommand(string LabClientId, DateTime From, DateTime To, IFormFile File, string? Notes) : IRequest<LabAccountStatementFileDto>;
