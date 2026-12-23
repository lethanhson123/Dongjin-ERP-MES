using RDModels.Entities;

namespace RDContext.Context
{
    public partial class Context : DbContext
    {
        public Context()
        {
        }
        public Context(DbContextOptions<Context>
    options)
    : base(options)
        {
        }
        public virtual DbSet<AnnualLeaveDetails> AnnualLeaveDetails { get; set; }
        public virtual DbSet<AnnualLeaveRequest> AnnualLeaveRequest { get; set; }
        public virtual DbSet<AnnualLeaveWorkerRequest> AnnualLeaveWorkerRequests { get; set; }
        public virtual DbSet<AnnualLeaveWorkerDetail> AnnualLeaveWorkerDetails { get; set; }
        public virtual DbSet<AnnualLeaveBalance> AnnualLeaveBalance { get; set; }
        public virtual DbSet<AnnualLeaveBalanceFile> AnnualLeaveBalanceFile { get; set; }
        public virtual DbSet<AnnualLeaveBalanceHistory> AnnualLeaveBalanceHistory { get; set; }
        public virtual DbSet<AnnualLeaveApprover> AnnualLeaveApprover { get; set; }
        public virtual DbSet<AnnualLeaveViewer> AnnualLeaveViewer { get; set; }
        public virtual DbSet<ContactPerson> ContactPerson { get; set; }
        public virtual DbSet<RDData.Model.ContactSecretary> ContactSecretaries { get; set; }
        public virtual DbSet<ContactDepartment> ContactDepartment { get; set; }
        public virtual DbSet<ContactDetail> ContactDetail { get; set; }

        public virtual DbSet<CarMarker> CarMarker { get; set; }
        public virtual DbSet<DrawingECN> DrawingECN { get; set; }
        public virtual DbSet<OEM> OEM { get; set; }
        public virtual DbSet<PartNoList> PartNoList { get; set; }
        public virtual DbSet<SubModel> SubModel { get; set; }
        public virtual DbSet<VehicleRegistration> VehicleRegistration { get; set; }

        public virtual DbSet<ApprovalRequest> ApprovalRequests { get; set; }
        public virtual DbSet<ApprovalApprover> ApprovalApprovers { get; set; }
        public virtual DbSet<ApprovalHistory> ApprovalHistories { get; set; }

        public virtual DbSet<ApprovalOvertime> ApprovalOvertime { get; set; }
        public virtual DbSet<ApprovalOvertimeEmployee> ApprovalOvertimeEmployee { get; set; }
        public virtual DbSet<LookupItem> LookupItem { get; set; }
        public virtual DbSet<ApprovalFileUpload> ApprovalFileUpload { get; set; }
        public virtual DbSet<ApprovalAttachment> ApprovalAttachments { get; set; }
        public virtual DbSet<ApprovalViewer> ApprovalViewer { get; set; }

        public virtual DbSet<ApprovalPartNoL1> ApprovalPartNoL1 { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var decimalProps = modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetProperties()).Where(p => (System.Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType) == typeof(decimal));
            foreach (var property in decimalProps)
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }

            modelBuilder.Entity<AnnualLeaveBalanceHistory>()
                .Property(history => history.CompanyId).HasColumnName("CompanyID");

            modelBuilder.Entity<AnnualLeaveBalance>()
                .Property(balance => balance.CompanyId).HasColumnName("CompanyID");

            modelBuilder.Entity<AnnualLeaveBalanceFile>(entity =>
            {
                entity.ToTable("AnnualLeaveBalanceFile");
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.Property(e => e.Id).HasColumnType("int(11)").ValueGeneratedOnAdd();
                entity.Property(e => e.CompanyId).HasColumnName("CompanyID").HasColumnType("bigint(20)");
                entity.Property(e => e.OriginalFileName).HasMaxLength(255).IsRequired();
                entity.Property(e => e.StoredFileName).HasMaxLength(255).IsRequired();
                entity.Property(e => e.FilePath).HasMaxLength(1000).IsRequired();
                entity.Property(e => e.FileUrl).HasMaxLength(2048).IsRequired();
                entity.Property(e => e.FileSize).HasColumnType("bigint(20)");
                entity.Property(e => e.UploadedByEmployeeCode).HasMaxLength(20);
                entity.Property(e => e.UploadedByMembershipId).HasColumnName("UploadedByMembershipID").HasColumnType("bigint(20)");
                entity.Property(e => e.UploadedDate).HasColumnType("datetime").HasDefaultValueSql("current_timestamp()");
            });

            modelBuilder.Entity<ApprovalAttachment>(entity =>
            {
                entity.ToTable("ApprovalAttachment");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FileName).HasMaxLength(255);
                entity.Property(e => e.OriginalFileName).HasMaxLength(500);
                entity.Property(e => e.FileExtension).HasMaxLength(10);
                entity.Property(e => e.FilePath).HasMaxLength(500);
                entity.Property(e => e.FileUrl).HasMaxLength(500);
            });

            modelBuilder.Entity<AnnualLeaveWorkerRequest>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.ToTable("AnnualLeaveWorkerRequest");
                entity.HasIndex(e => e.ApprovalRequestId, "UK_AnnualLeaveWorkerRequest_ApprovalRequestId").IsUnique();
                entity.HasIndex(e => e.CompanyId, "IX_AnnualLeaveWorkerRequest_CompanyID");
                entity.HasIndex(e => e.CreatedByDepartmentId, "IX_AnnualLeaveWorkerRequest_CreatedByDepartmentId");

                entity.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int(11)");
                entity.Property(e => e.ApprovalRequestId).HasColumnType("int(11)");
                entity.Property(e => e.CompanyId).HasColumnName("CompanyID").HasColumnType("bigint(20)");
                entity.Property(e => e.CreatedByDepartmentId).HasColumnType("bigint(20)");
                entity.Property(e => e.CreatedByDepartmentName).HasMaxLength(200).HasColumnType("varchar(200)");
                entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
                entity.Property(e => e.CreatedEmployeeCode).HasMaxLength(50).HasColumnType("varchar(50)");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("current_timestamp()").HasColumnType("datetime");
                entity.Property(e => e.UpdatedBy).HasColumnType("int(11)");
                entity.Property(e => e.UpdatedEmployeeCode).HasMaxLength(50).HasColumnType("varchar(50)");
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

                entity.HasOne(e => e.ApprovalRequest)
                    .WithMany()
                    .HasForeignKey(e => e.ApprovalRequestId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_AnnualLeaveWorkerRequest_ApprovalRequest");
            });

            modelBuilder.Entity<AnnualLeaveWorkerDetail>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.ToTable("AnnualLeaveWorkerDetails");
                entity.HasIndex(e => new { e.AnnualLeaveWorkerRequestId, e.SortOrder }, "IX_AnnualLeaveWorkerDetails_Request_SortOrder");
                entity.HasIndex(e => new { e.AnnualLeaveWorkerRequestId, e.MembershipId }, "IX_AnnualLeaveWorkerDetails_Request_Membership");
                entity.HasIndex(e => e.MembershipId, "IX_AnnualLeaveWorkerDetails_MembershipID");

                entity.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int(11)");
                entity.Property(e => e.AnnualLeaveWorkerRequestId).HasColumnType("int(11)");
                entity.Property(e => e.MembershipId).HasColumnName("MembershipID").HasColumnType("bigint(20)");
                entity.Property(e => e.EmployeeCode).IsRequired().HasColumnType("varchar(200)");
                entity.Property(e => e.EmployeeName).IsRequired().HasColumnType("varchar(200)");
                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID").HasColumnType("bigint(20)");
                entity.Property(e => e.DepartmentName).HasColumnType("varchar(200)");
                entity.Property(e => e.FromDate).HasColumnType("date");
                entity.Property(e => e.FromTime).HasColumnType("time");
                entity.Property(e => e.ToDate).HasColumnType("date");
                entity.Property(e => e.ToTime).HasColumnType("time");
                entity.Property(e => e.LeaveDays).HasColumnType("decimal(5,2)");
                entity.Property(e => e.LeaveType).HasColumnType("varchar(10)");
                entity.Property(e => e.LeaveReason).HasColumnType("longtext");
                entity.Property(e => e.SortOrder).HasColumnType("int(11)").HasDefaultValueSql("'1'");
                entity.Property(e => e.CreatedDate).HasColumnType("datetime").HasDefaultValueSql("current_timestamp()");

                entity.HasOne(e => e.AnnualLeaveWorkerRequest)
                    .WithMany(e => e.AnnualLeaveWorkerDetails)
                    .HasForeignKey(e => e.AnnualLeaveWorkerRequestId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_AnnualLeaveWorkerDetails_Request");
            });

            modelBuilder.Entity<ApprovalRequest>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.ToTable("ApprovalRequest");
                entity.HasIndex(e => e.CreatedBy, "IX_ApprovalRequest_CreatedBy");
                entity.HasIndex(e => e.IsDeleted, "IX_ApprovalRequest_IsDeleted");
                entity.HasIndex(e => e.Priority, "IX_ApprovalRequest_Priority");
                entity.HasIndex(e => new { e.RelatedModule, e.RelatedId }, "IX_ApprovalRequest_RelatedModule_RelatedId");
                entity.HasIndex(e => e.RelatedVehicleId, "IX_ApprovalRequest_RelatedVehicleId");
                entity.HasIndex(e => e.Status, "IX_ApprovalRequest_Status");
                entity.HasIndex(e => e.TemplateId, "IX_ApprovalRequest_TemplateId");
                entity.HasIndex(e => e.RequestCode, "UK_ApprovalRequest_RequestCode").IsUnique();

                entity.Property(e => e.Id).HasColumnType("int(11)");
                entity.Property(e => e.CompletedDate).HasColumnType("datetime");
                entity.Property(e => e.CreatedBy).HasColumnType("int(11)");
                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("current_timestamp()")
                    .HasColumnType("datetime");
                entity.Property(e => e.Department_Id).HasColumnType("int(11)");
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.DocumentTitle).HasMaxLength(255);
                entity.Property(e => e.DueDate).HasColumnType("datetime");
                entity.Property(e => e.Priority)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("'Normal'");
                entity.Property(e => e.RelatedId).HasColumnType("int(11)");
                entity.Property(e => e.RelatedModule).HasMaxLength(50);
                entity.Property(e => e.RelatedVehicleId).HasColumnType("int(11)");
                entity.Property(e => e.ProjectCode).HasMaxLength(50);
                entity.Property(e => e.PONumber).HasMaxLength(50);
                entity.Property(e => e.RequestCode).HasMaxLength(50);
                entity.Property(e => e.Status)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("'Draft'");
                entity.Property(e => e.StoragePeriod)
                    .HasDefaultValueSql("'5'")
                    .HasColumnType("int(11)");
                entity.Property(e => e.SubmitDate).HasColumnType("datetime");
                entity.Property(e => e.TemplateId).HasColumnType("int(11)");
                entity.Property(e => e.Title).HasMaxLength(200);
                entity.Property(e => e.Type).HasMaxLength(20);
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            });

            modelBuilder.Entity<ApprovalApprover>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.ToTable("ApprovalApprover");
                entity.HasIndex(e => e.ApprovalRequestId, "IX_ApprovalApprover_ApprovalRequestId");
                entity.HasIndex(e => e.ApproverId, "IX_ApprovalApprover_ApproverId");
                entity.HasIndex(e => e.Sequence, "IX_ApprovalApprover_Sequence");
                entity.HasIndex(e => e.Status, "IX_ApprovalApprover_Status");
                entity.HasIndex(e => new { e.ApprovalRequestId, e.ApproverId }, "UK_ApprovalApprover_Request_Approver").IsUnique();

                entity.Property(e => e.Id).HasColumnType("int(11)");
                entity.Property(e => e.ApprovalRequestId).HasColumnType("int(11)");
                entity.Property(e => e.ApprovedDate).HasColumnType("datetime");
                entity.Property(e => e.ApproverDepartmentID).HasColumnType("int(11)");
                entity.Property(e => e.ApproverId).HasColumnType("int(11)");
                entity.Property(e => e.ApproverRole).HasMaxLength(100);
                entity.Property(e => e.AssignedDate)
                    .HasDefaultValueSql("current_timestamp()")
                    .HasColumnType("datetime");
                entity.Property(e => e.DueDate).HasColumnType("datetime");
                entity.Property(e => e.Sequence)
                    .HasDefaultValueSql("'1'")
                    .HasColumnType("int(11)");
                entity.Property(e => e.SignatureImage).HasMaxLength(100);
                entity.Property(e => e.Status)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("'Pending'");
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

                entity.HasOne(d => d.ApprovalRequest).WithMany(p => p.ApprovalApprovers)
                    .HasForeignKey(d => d.ApprovalRequestId)
                    .HasConstraintName("FK_ApprovalApprover_ApprovalRequest");

            });

            modelBuilder.Entity<ApprovalHistory>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.ToTable("ApprovalHistory");
                entity.HasIndex(e => e.ActionDate, "IX_ApprovalHistory_ActionDate");
                entity.HasIndex(e => e.ApprovalRequestId, "IX_ApprovalHistory_ApprovalRequestId");
                entity.HasIndex(e => e.PerformedBy, "IX_ApprovalHistory_PerformedBy");

                entity.Property(e => e.Id).HasColumnType("int(11)");
                entity.Property(e => e.Action).HasMaxLength(50);
                entity.Property(e => e.ActionDate)
                    .HasDefaultValueSql("current_timestamp()")
                    .HasColumnType("datetime");
                entity.Property(e => e.ApprovalRequestId).HasColumnType("int(11)");
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.IpAddress).HasMaxLength(100);
                entity.Property(e => e.PerformedBy).HasColumnType("int(11)");
                entity.Property(e => e.PerformedByName).HasMaxLength(100);
                entity.Property(e => e.UserAgent).HasMaxLength(500);

                entity.HasOne(d => d.ApprovalRequest).WithMany(p => p.ApprovalHistories)
                    .HasForeignKey(d => d.ApprovalRequestId)
                    .HasConstraintName("FK_ApprovalHistory_ApprovalRequest");

            });

            modelBuilder.Entity<RDData.Model.ContactSecretary>(entity =>
            {
                entity.ToTable("ContactSecretary");
                entity.HasKey(assignment => new { assignment.BossId, assignment.SecretaryId });
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
