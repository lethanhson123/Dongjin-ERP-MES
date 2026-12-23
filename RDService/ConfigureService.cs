using Microsoft.Extensions.Configuration;

namespace RDService
{
    public static class ConfigureService
    {
        public static IServiceCollection AddJWTRD(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.SaveToken = true;

                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuer = false,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidAudience = configuration["Jwt:Audience"],
                        ValidIssuer = configuration["Jwt:Issuer"],

                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine("========== JWT ERROR ==========");
                            Console.WriteLine(context.Exception.ToString());
                            Console.WriteLine("===============================");

                            return Task.CompletedTask;
                        },

                        OnTokenValidated = context =>
                        {
                            return Task.CompletedTask;
                        },

                        OnChallenge = context =>
                        {
                            Console.WriteLine("========== JWT CHALLENGE ==========");
                            Console.WriteLine($"Error: {context.Error}");
                            Console.WriteLine($"Description: {context.ErrorDescription}");

                            return Task.CompletedTask;
                        }
                    };
                });

            return services;
        }
        public static IServiceCollection AddContextRD(this IServiceCollection services)
        {
            services.AddDbContext<RDContext.Context.Context>(opts => opts.UseMySql(GlobalHelper.RD_MariaDBConectionString, ServerVersion.AutoDetect(GlobalHelper.RD_MariaDBConectionString)));
            return services;
        }
        public static IServiceCollection AddServiceRD(this IServiceCollection services)
        {
            services.AddTransient<IHRMBangCongService, HRMBangCongService>();
            services.AddTransient<IAnnualLeaveBalanceService, AnnualLeaveBalanceService>();
            services.AddTransient<IAnnualLeaveBalanceHistoryService, AnnualLeaveBalanceHistoryService>();
            services.AddTransient<IAnnualLeaveOverviewService, AnnualLeaveOverviewService>();
            services.AddTransient<IAnnualLeaveActualWorkdaysService, AnnualLeaveActualWorkdaysService>();
            services.AddTransient<IAnnualLeaveDetailsService, AnnualLeaveDetailsService>();
            services.AddTransient<IAnnualLeaveRequestService, AnnualLeaveRequestService>();
            services.AddTransient<IAnnualLeaveWorkerRequestService, AnnualLeaveWorkerRequestService>();
            services.AddTransient<IAnnualLeaveWorkerEmailService, AnnualLeaveWorkerEmailService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<IAnnualLeaveTypeService, AnnualLeaveTypeService>();
            services.AddTransient<ILookupItemService, LookupItemService>();
            services.AddTransient<IContactPersonService, ContactPersonService>();
            services.AddTransient<IContactDepartmentService, ContactDepartmentService>();
            services.AddTransient<IContactDetailService, ContactDetailService>();
            services.AddTransient<ICarMarkerService, CarMarkerService>();
            services.AddTransient<IDrawingECNService, DrawingECNService>();
            services.AddTransient<IOEMService, OEMService>();
            services.AddTransient<IPartNoListService, PartNoListService>();
            services.AddTransient<ISubModelService, SubModelService>();
            services.AddTransient<IVehicleRegistrationService, VehicleRegistrationService>();
            services.AddScoped<IApprovalOvertimeService, ApprovalOvertimeService>();
            services.AddScoped<IApprovalOvertimeEmployeeService, ApprovalOvertimeEmployeeService>();
            services.AddScoped<IHrmDepartmentDisplayService, HrmDepartmentDisplayService>();
            services.AddScoped<IApprovalPartNoL1Service, ApprovalPartNoL1Service>();

            // EAM transfer: tra người giữ trong RAD, phiếu chờ duyệt và service chuyển tài sản.
            services.AddTransient<IContactPersonLookup, EfContactPersonLookup>();
            services.AddTransient<IEAMAssetTransferPendingLookup, EAMAssetTransferPendingLookup>();
            services.AddTransient<EAMTransferService>();
            services.AddTransient<EAMTransferApprovalService>();
            services.AddTransient<EAMTransferApplyService>();
            services.AddTransient<IEAMAssetStateUpdater, EfEAMAssetStateUpdater>();

            services.AddSingleton(HtmlEncoder.Create(allowedRanges: new[] { UnicodeRanges.All }));

            return services;
        }
        public static IServiceCollection AddRepositoryRD(this IServiceCollection services)
        {
            services.AddTransient<IAnnualLeaveBalanceRepository, AnnualLeaveBalanceRepository>();
            services.AddTransient<IAnnualLeaveBalanceFileRepository, AnnualLeaveBalanceFileRepository>();
            services.AddTransient<IAnnualLeaveBalanceHistoryRepository, AnnualLeaveBalanceHistoryRepository>();
            services.AddTransient<ILookupItemRepository, LookupItemRepository>();
            services.AddTransient<IAnnualLeaveDetailsRepository, AnnualLeaveDetailsRepository>();
            services.AddTransient<IAnnualLeaveRequestRepository, AnnualLeaveRequestRepository>();
            services.AddTransient<IAnnualLeaveWorkerRequestRepository, AnnualLeaveWorkerRequestRepository>();
            services.AddTransient<IAnnualLeaveWorkerDetailRepository, AnnualLeaveWorkerDetailRepository>();
            services.AddTransient<IApprovalRequestRepository, ApprovalRequestRepository>();
            services.AddTransient<IApprovalApproverRepository, ApprovalApproverRepository>();
            services.AddTransient<IApprovalViewerRepository, ApprovalViewerRepository>();
            services.AddTransient<IApprovalHistoryRepository, ApprovalHistoryRepository>();
            services.AddTransient<IApprovalFileUploadRepository, ApprovalFileUploadRepository>();
            services.AddTransient<IContactPersonRepository, ContactPersonRepository>();
            services.AddTransient<IContactDepartmentRepository, ContactDepartmentRepository>();
            services.AddTransient<IContactDetailRepository, ContactDetailRepository>();
            services.AddTransient<ICarMarkerRepository, CarMarkerRepository>();
            services.AddTransient<IDrawingECNRepository, DrawingECNRepository>();
            services.AddTransient<IOEMRepository, OEMRepository>();
            services.AddTransient<IPartNoListRepository, PartNoListRepository>();
            services.AddTransient<ISubModelRepository, SubModelRepository>();
            services.AddTransient<IVehicleRegistrationRepository, VehicleRegistrationRepository>();
            services.AddScoped<IApprovalOvertimeRepository, ApprovalOvertimeRepository>();
            services.AddScoped<IApprovalOvertimeEmployeeRepository, ApprovalOvertimeEmployeeRepository>();
            services.AddScoped<IApprovalPartNoL1Repository, ApprovalPartNoL1Repository>();

            return services;
        }      
    }
}

