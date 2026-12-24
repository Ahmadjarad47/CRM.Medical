using CRM.Medical.Application.Features.Accounting.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Accounting.CQRS;

public sealed record SaveLabAccountPaymentCommand(int? Id, string LabClientId, decimal Amount, DateTime PaidAt, string PaymentMethod, string? ReferenceNumber, string? Notes) : IRequest<LabAccountPaymentDto>;
