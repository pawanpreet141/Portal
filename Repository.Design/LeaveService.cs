using Employee.Data.Models;
using Employee.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Employee.BusinessLogic
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly EmployeeDbContext _context;

        public LeaveService(
            ILeaveRepository leaveRepository,
            IEmployeeRepository employeeRepository,
            EmployeeDbContext context)
        {
            _leaveRepository = leaveRepository;
            _employeeRepository = employeeRepository;
            _context = context;
        }

        // DETERMINE WHO APPROVES EMPLOYEE LEAVE
        private string GetApproverRole(string department)
        {
            return department.Trim().ToLower() switch
            {
                "designer" => "HR",
                "development" => "HR",
                "sales" => "HR",
                "seo" => "HR",

                "system engineer" => "Technical",
                "devops" => "Technical",
                "devops engineer" => "Technical",

                _ => throw new Exception(
                    "Invalid employee department")
            };
        }

        // EMPLOYEE APPLIES FOR LEAVE
        public async Task<LeaveRequest> ApplyLeaveAsync(
            int loginUserId,
            string leaveType,
            DateTime fromDate,
            DateTime toDate,
            string reason)
        {
            var employee =
                await _employeeRepository
                    .GetEmployeeByLoginUserIdAsync(loginUserId);

            if (employee == null)
                throw new Exception("Employee profile not found");

            ValidateLeaveDetails(
                leaveType, fromDate, toDate, reason);

            string approverRole =
                GetApproverRole(employee.Department);

            int leaveDays = CalculateWorkingDays(
                fromDate, toDate);

            if (leaveDays <= 0)
                throw new Exception(
                    "Leave must include at least one working day.");

            var leaveRequest = new LeaveRequest
            {
                EmployeeId = employee.Id,
                ApplicantUserId = null,
                LeaveType = leaveType,
                FromDate = fromDate,
                ToDate = toDate,
                Reason = reason,
                AssignedToRole = approverRole,
                Status = "Pending",
                AppliedDate = DateTime.UtcNow,
                LeaveDays = leaveDays,
                LeaveYear = fromDate.Year
            };

            return await _leaveRepository.ApplyLeaveAsync(
                leaveRequest);
        }

        // HR AND TECHNICAL APPLY FOR LEAVE TO MANAGER
        public async Task<LeaveRequest> ApplyLeaveForManagerAsync(
            int loginUserId,
            string leaveType,
            DateTime fromDate,
            DateTime toDate,
            string reason)
        {
            var user =
                await _leaveRepository.GetUserByIdAsync(loginUserId);

            if (user == null)
                throw new Exception("User account not found");

            if (!string.Equals(user.Role, "HR",
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(user.Role, "Technical",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Only HR and Technical can apply through this endpoint");
            }

            ValidateLeaveDetails(
                leaveType, fromDate, toDate, reason);

            int leaveDays = CalculateWorkingDays(
                fromDate, toDate);

            if (leaveDays <= 0)
                throw new Exception(
                    "Leave must include at least one working day.");

            var leaveRequest = new LeaveRequest
            {
                EmployeeId = null,
                ApplicantUserId = user.Id,
                LeaveType = leaveType,
                FromDate = fromDate,
                ToDate = toDate,
                Reason = reason,
                AssignedToRole = "Manager",
                Status = "Pending",
                AppliedDate = DateTime.UtcNow,
                LeaveDays = leaveDays,
                LeaveYear = fromDate.Year
            };

            return await _leaveRepository.ApplyLeaveAsync(
                leaveRequest);
        }

        // MANAGER APPLIES FOR LEAVE TO ADMIN
        public async Task<LeaveRequest> ApplyLeaveForAdminAsync(
            int loginUserId,
            string leaveType,
            DateTime fromDate,
            DateTime toDate,
            string reason)
        {
            var user =
                await _leaveRepository.GetUserByIdAsync(loginUserId);

            if (user == null)
                throw new Exception("User account not found");

            if (!string.Equals(
                user.Role, "Manager",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Only Manager can apply for leave to Admin");
            }

            ValidateLeaveDetails(
                leaveType, fromDate, toDate, reason);

            int leaveDays = CalculateWorkingDays(
                fromDate, toDate);

            if (leaveDays <= 0)
                throw new Exception(
                    "Leave must include at least one working day.");

            var leaveRequest = new LeaveRequest
            {
                EmployeeId = null,
                ApplicantUserId = user.Id,
                LeaveType = leaveType,
                FromDate = fromDate,
                ToDate = toDate,
                Reason = reason,
                AssignedToRole = "Admin",
                Status = "Pending",
                AppliedDate = DateTime.UtcNow,
                LeaveDays = leaveDays,
                LeaveYear = fromDate.Year
            };

            return await _leaveRepository.ApplyLeaveAsync(
                leaveRequest);
        }

        // COMMON LEAVE VALIDATION
        private void ValidateLeaveDetails(
            string leaveType,
            DateTime fromDate,
            DateTime toDate,
            string reason)
        {
            if (fromDate.Date < DateTime.Today)
                throw new Exception(
                    "Leave date cannot be in the past");

            if (toDate.Date < fromDate.Date)
                throw new Exception(
                    "To date cannot be before From date");

            if (string.IsNullOrWhiteSpace(leaveType))
                throw new Exception(
                    "Leave type is required");

            if (string.IsNullOrWhiteSpace(reason))
                throw new Exception(
                    "Leave reason is required");
        }

        // CALCULATE WORKING DAYS (MONDAY TO FRIDAY)
        private int CalculateWorkingDays(
            DateTime fromDate,
            DateTime toDate)
        {
            int workingDays = 0;

            for (DateTime date = fromDate.Date;
                 date <= toDate.Date;
                 date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday &&
                    date.DayOfWeek != DayOfWeek.Sunday)
                {
                    workingDays++;
                }
            }

            return workingDays;
        }

        // VIEW OWN LEAVE HISTORY
        public async Task<List<LeaveRequest>> GetMyLeavesAsync(
            int loginUserId)
        {
            var employee =
                await _employeeRepository
                    .GetEmployeeByLoginUserIdAsync(loginUserId);

            if (employee != null)
            {
                return await _leaveRepository.GetMyLeavesAsync(
                    employee.Id);
            }

            var user =
                await _leaveRepository.GetUserByIdAsync(loginUserId);

            if (user == null)
                throw new Exception("User account not found.");

            if (user.Role == "HR" ||
                user.Role == "Technical" ||
                user.Role == "Manager")
            {
                return await _leaveRepository.GetMyLeavesByUserIdAsync(
                    loginUserId);
            }

            throw new Exception("User profile not found.");
        }

        // GET PENDING LEAVES
        public async Task<List<LeaveRequest>> GetPendingLeavesAsync(
            string approverRole)
        {
            if (!IsValidApproverRole(approverRole))
                throw new Exception("Invalid approver role");

            return await _leaveRepository.GetPendingLeavesAsync(
                approverRole);
        }

        // APPROVE OR REJECT LEAVE
        public async Task<bool> ReviewLeaveAsync(
            int leaveId,
            string approverRole,
            int reviewerId,
            string status,
            string? rejectionReason)
        {
            if (!IsValidApproverRole(approverRole))
                throw new Exception("Invalid approver role");

            var reviewer =
                await _leaveRepository.GetUserByIdAsync(reviewerId);

            if (reviewer == null ||
                !string.Equals(
                    reviewer.Role,
                    approverRole,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Invalid reviewer account");
            }

            bool isApproved = string.Equals(
                status, "Approved",
                StringComparison.OrdinalIgnoreCase);

            bool isRejected = string.Equals(
                status, "Rejected",
                StringComparison.OrdinalIgnoreCase);

            if (!isApproved && !isRejected)
                throw new Exception("Invalid leave status");

            if (isRejected &&
                string.IsNullOrWhiteSpace(rejectionReason))
            {
                throw new Exception(
                    "Rejection reason is required");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var leave =
                    await _leaveRepository.GetLeaveByIdAsync(leaveId);

                if (leave == null)
                    throw new Exception("Leave request not found");

                // CHECK APPROVER ROLE
                if (!string.Equals(
                    leave.AssignedToRole,
                    approverRole,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnauthorizedAccessException(
                        "You are not authorized to review this leave");
                }

                // PREVENT DUPLICATE APPROVAL
                if (!string.Equals(
                    leave.Status,
                    "Pending",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        "This leave has already been reviewed.");
                }

                // DEDUCT LEAVE ONLY AFTER APPROVAL
                if (isApproved)
                {
                    User? applicantUser = null;

                    if (leave.EmployeeId.HasValue)
                    {
                        var employee =
                            await _employeeRepository
                                .GetEmployeeForLeaveAsync(
                                    leave.EmployeeId.Value);

                        if (employee == null ||
                            !employee.LoginUserId.HasValue)
                        {
                            throw new Exception(
                                "Employee login account not found.");
                        }

                        applicantUser =
                            await _leaveRepository.GetUserByIdAsync(
                                employee.LoginUserId.Value);
                    }
                    else if (leave.ApplicantUserId.HasValue)
                    {
                        applicantUser =
                            await _leaveRepository.GetUserByIdAsync(
                                leave.ApplicantUserId.Value);
                    }

                    if (applicantUser == null)
                        throw new Exception(
                            "Applicant account not found.");

                    // CHECK LEAVE YEAR
                    if (applicantUser.LeaveYear != leave.LeaveYear)
                    {
                        throw new InvalidOperationException(
                            "Leave request year does not match leave balance year.");
                    }

                    decimal beforeLeave =
                        applicantUser.TotalLeaves;

                    decimal requestedDays =
                        leave.LeaveDays;

                    if (requestedDays > beforeLeave)
                    {
                        throw new Exception(
                            $"Insufficient leave balance. Available leaves: {beforeLeave}");
                    }

                    decimal afterLeave =
                        beforeLeave - requestedDays;

                    applicantUser.TotalLeaves = afterLeave;

                    leave.BeforeLeave = beforeLeave;
                    leave.AfterLeave = afterLeave;

                    await _leaveRepository.UpdateUserAsync(
                        applicantUser);
                }

                // UPDATE LEAVE STATUS
                leave.Status = isApproved
                    ? "Approved"
                    : "Rejected";

                leave.ReviewedBy = reviewerId;
                leave.ReviewedDate = DateTime.UtcNow;
                leave.ReviewedRole = approverRole;

                leave.RejectionReason = isRejected
                    ? rejectionReason
                    : null;

                await _leaveRepository.UpdateLeaveAsync(leave);

                // SAVE BOTH USER BALANCE AND LEAVE STATUS TO MYSQL
                await _context.SaveChangesAsync();


                // COMMIT TRANSACTION
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // VALIDATE APPROVER ROLES
        private bool IsValidApproverRole(string role)
        {
            return new[]
            {
                "HR",
                "Technical",
                "Manager",
                "Admin"
            }.Contains(
                role,
                StringComparer.OrdinalIgnoreCase);
        }


        public async Task<object> GetLeaveBalanceAsync(int loginUserId)
        {
            var user = await _leaveRepository.GetUserByIdAsync(loginUserId);

            if (user == null)
                throw new Exception("User account not found.");

            return new
            {
                TotalLeaves = user.TotalLeaves,
                LeaveYear = user.LeaveYear
            };
        }
    }
}

