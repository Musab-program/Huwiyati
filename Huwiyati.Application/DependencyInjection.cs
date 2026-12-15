using Huwiyati.Application.Authentication.Commands;
using Huwiyati.Application.Authentication.Queries;
using Huwiyati.Application.Chatbot.Commands;
using Huwiyati.Application.Chatbot.Queries;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Documents.BirthCertificate.Commands;
using Huwiyati.Application.Documents.BirthCertificate.Queries;
using Huwiyati.Application.Documents.DeathCertificate.Commands;
using Huwiyati.Application.Documents.DeathCertificate.Queries;
using Huwiyati.Application.Documents.NationalIdCard.Commands;
using Huwiyati.Application.Documents.NationalIdCard.Queries;
using Huwiyati.Application.Documents.Passport.Commands;
using Huwiyati.Application.Documents.Passport.Queries;
using Huwiyati.Application.Documents.Verification.Queries;
using Huwiyati.Application.Family.Commands;
using Huwiyati.Application.Family.Queries;
using Huwiyati.Application.Files.Commands;
using Huwiyati.Application.Notifications;
using Huwiyati.Application.Notifications.Commands;
using Huwiyati.Application.Notifications.Queries;
using Huwiyati.Application.Organizations.Admins.Commands;
using Huwiyati.Application.Organizations.Admins.Queries;
using Huwiyati.Application.Organizations.Branches.Commands;
using Huwiyati.Application.Organizations.Branches.Queries;
using Huwiyati.Application.Organizations.Employees.Commands;
using Huwiyati.Application.Organizations.Employees.Queries;
using Huwiyati.Application.Organizations.Queries;
using Huwiyati.Application.Requests.Commands;
using Huwiyati.Application.Requests.Queries;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;

namespace Huwiyati.Application
{
/// <summary>
/// Provides extension methods for registering application layer services and command/query handlers in the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers all application use case handlers, validators, and domain event handlers into the specified service collection.
    /// </summary>
    /// <param name="services">The service collection to populate.</param>
    /// <returns>The updated service collection instance.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
            // Register FluentValidation Validators
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            // Register Memory Cache
            services.AddMemoryCache();

            // Register Authentication Handlers
            services.AddScoped<RegisterHandler>();
            services.AddScoped<VerifyOTPHandler>();
            services.AddScoped<LoginHandler>();
            services.AddScoped<ForgotPasswordHandler>();
            services.AddScoped<VerifyResetHandler>();
            services.AddScoped<ResetPasswordHandler>();
            services.AddScoped<VerifyDeviceHandler>();
            services.AddScoped<GetUserDevicesHandler>();
            services.AddScoped<GetUserDeviceByIdHandler>();
            services.AddScoped<RemoveDeviceHandler>();
            services.AddScoped<DeactivateAccountHandler>();
            services.AddScoped<ReactivateAccountHandler>();
            services.AddScoped<RequestAccountOtpHandler>();
            services.AddScoped<GetCitizenProfileHandler>();
            services.AddScoped<GetCitizenAccountStatusHandler>();
            services.AddScoped<ActivateCitizenAccountHandler>();
            services.AddScoped<SuspendCitizenAccountHandler>();
            services.AddScoped<UnsuspendCitizenAccountHandler>();
            services.AddScoped<GetAllUserAccountsHandler>();
            services.AddScoped<RefreshTokenHandler>();
            services.AddScoped<ChangeEmailHandler>();
            services.AddScoped<ConfirmChangeEmailHandler>();
            services.AddScoped<ChangePhoneHandler>();
            services.AddScoped<ConfirmChangePhoneHandler>();

            // Register Civil Registry Handlers
            services.AddScoped<Huwiyati.Application.CivilRegistry.Queries.GetAllCitizensHandler>();

            // Register Organization Branch Handlers
            services.AddScoped<CreateBranchHandler>();
            services.AddScoped<UpdateBranchHandler>();
            services.AddScoped<DeleteBranchHandler>();
            services.AddScoped<RestoreBranchHandler>();
            services.AddScoped<GetOrganizationsQueryHandler>();
            services.AddScoped<GetBranchesQueryHandler>();
            services.AddScoped<GetBranchByIdHandler>();
            services.AddScoped<GetActiveBranchesByOrganizationHandler>();
            services.AddScoped<GetActiveBranchByIdHandler>();
            services.AddScoped<GetActivationCentersHandler>();

            // Register Organization Admin Handlers
            services.AddScoped<AssignAdminHandler>();
            services.AddScoped<GetAdminsHandler>();
            services.AddScoped<GetAdminByIdHandler>();
            services.AddScoped<UpdateAdminHandler>();
            services.AddScoped<RemoveAdminHandler>();
            services.AddScoped<DismissAdminHandler>();
            services.AddScoped<RestoreAdminHandler>();
            services.AddScoped<RequestTransferSuperAdminHandler>();
            services.AddScoped<ConfirmTransferSuperAdminHandler>();

            // Register Organization Employee Handlers
            services.AddScoped<AssignEmployeeHandler>();
            services.AddScoped<UpdateEmployeeHandler>();
            services.AddScoped<GetEmployeesHandler>();
            services.AddScoped<GetEmployeeByIdHandler>();
            services.AddScoped<DeactivateEmployeeHandler>();
            services.AddScoped<ActivateEmployeeHandler>();

            // Register National ID Card Handlers
            services.AddScoped<IssueNationalIdCardHandler>();
            services.AddScoped<RenewNationalIdCardHandler>();
            services.AddScoped<UpdatePersonDataHandler>();
            services.AddScoped<GetNationalIdCardsHandler>();
            services.AddScoped<GetNationalIdCardByIdHandler>();
            services.AddScoped<GetPersonNationalIdCardHistoryHandler>();
            services.AddScoped<GetActiveNationalIdCardByPersonIdHandler>();

            // Register Birth Certificate Handlers
            services.AddScoped<IssueBirthCertificateHandler>();
            services.AddScoped<UpdateChildDataHandler>();
            services.AddScoped<GetBirthCertificateByIdHandler>();
            services.AddScoped<GetBirthCertificatesByFatherNationalNumberHandler>();
            services.AddScoped<GetAllBirthCertificatesHandler>();

            // Register Death Certificate Handlers
            services.AddScoped<IssueDeathCertificateHandler>();
            services.AddScoped<UpdateDeathCertificateHandler>();
            services.AddScoped<GetAllDeathCertificatesHandler>();
            services.AddScoped<GetDeathCertificateByIdHandler>();
            services.AddScoped<GetDeathCertificateForCitizenHandler>();
            services.AddScoped<GetCitizenFamilyDeathCertificatesHandler>();

            // Register Family Handlers
            services.AddScoped<CreateFamilyCardHandler>();
            services.AddScoped<RenewFamilyCardHandler>();
            services.AddScoped<AddWifeHandler>();
            services.AddScoped<UpdateFamilyMemberStatusHandler>();
            services.AddScoped<GetActiveFamiliesHandler>();
            services.AddScoped<GetFamilyByIdHandler>();
            services.AddScoped<GetFamilyHistoryByFamilyNumberHandler>();
            services.AddScoped<GetCitizenFamilyCardsHandler>();

            // Register Document Verification Handler
            services.AddScoped<VerifyDocumentByQrPayloadQueryHandler>();

            // Register Passport Handlers
            services.AddScoped<IssuePassportHandler>();
            services.AddScoped<RenewPassportHandler>();
            services.AddScoped<GetActivePassportsHandler>();
            services.AddScoped<GetPassportByIdHandler>();
            services.AddScoped<GetPersonPassportHistoryHandler>();
            services.AddScoped<GetActivePassportByPersonIdHandler>();
            services.AddScoped<AddTravelRecordHandler>();
            services.AddScoped<GetPassportTravelRecordsHandler>();
            services.AddScoped<GetTravelRecordByIdHandler>();
            services.AddScoped<GetPersonTravelHistoryHandler>();

            // Register Notification Event Handlers
            services.AddNotificationEventHandlers();
            services.AddScoped<GetUserNotificationsHandler>();
            services.AddScoped<MarkNotificationsAsReadHandler>();

            // Register Service Requests Handlers
            services.AddScoped<CreateServiceRequestHandler>();
            services.AddScoped<ChangeServiceRequestStatusHandler>();
            services.AddScoped<CancelServiceRequestHandler>();
            services.AddScoped<GetCitizenServiceRequestsHandler>();
            services.AddScoped<GetBranchServiceRequestsHandler>();
            services.AddScoped<GetServiceRequestByIdHandler>();
            services.AddScoped<GetServiceTypesHandler>();

            // Register File Storage Handlers
            services.AddScoped<UploadPhotoHandler>();

            // Register Chatbot Handlers
            services.AddScoped<SendChatMessageHandler>();
            services.AddScoped<GetConversationMessagesHandler>();

            return services;
        }
    }
}
