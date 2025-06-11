using Project.Application.Exceptions;
using Project.Application.Features.ProjectTasks.Commands.CreateProjectTask;
using Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask;
using Project.Domain.Common;
using System.Text.RegularExpressions;

namespace Project.Application.Exceptions.Validator
{
    public static class ProjectTaskValidator
    {
        public static void ValidateCreateProjectTask(CreateProjectTaskCommand command)
        {
            ValidateName(command.Name);
            ValidateUserId(command.UserId);
            ValidateNote(command.Note);
            command.Status = ValidateAndConvertStatus(command.Status); // Gán lại giá trị đã chuyển đổi
            ValidateDueDate(command.DueDate);
            ValidateExpireDate(command.ExpireDate, command.DueDate);
            ValidateProjectId(command.ProjectId);
        }

        public static void ValidateUpdateProjectTask(UpdateProjectTaskCommand command)
        {
            if (command.Name != null) ValidateName(command.Name);
            if (command.UserId != null) ValidateUserId(command.UserId);
            if (command.Note != null) ValidateNote(command.Note);
            if (command.Status != null) command.Status = ValidateAndConvertStatus(command.Status); // Gán lại giá trị đã chuyển đổi
            if (command.DueDate.HasValue) ValidateDueDate(command.DueDate);
            if (command.ExpireDate.HasValue) ValidateExpireDate(command.ExpireDate, command.DueDate);
        }
        /// <summary>
        /// Validates the specified name to ensure it meets the required criteria.
        /// </summary>
        /// <param name="name">The name to validate. Must not be null, empty, or consist only of whitespace.</param>
        /// <exception cref="BadRequestException">Thrown if the <paramref name="name"/> is null, empty, exceeds 100 characters, or contains invalid
        /// characters. Valid characters include letters, digits, spaces, underscores, and hyphens.</exception>
        public static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("Tên nhiệm vụ không được để trống.");

            if (name.Length > 100)
                throw new BadRequestException("Tên nhiệm vụ không được vượt quá 100 ký tự.");

            if (!Regex.IsMatch(name, @"^[a-zA-Z0-9 _-]+$"))
                throw new BadRequestException("Tên nhiệm vụ không được chứa ký tự đặc biệt.");
        }
        /// <summary>
        /// Validates the specified user ID to ensure it meets required criteria.
        /// </summary>
        /// <remarks>This method enforces the following validation rules for the <paramref
        /// name="userId"/>: <list type="bullet"> <item><description>It must not be null, empty, or consist only of
        /// whitespace.</description></item> <item><description>It must not exceed 50 characters in
        /// length.</description></item> <item><description>It must only contain alphanumeric characters, spaces,
        /// underscores, or hyphens.</description></item> </list> If any of these conditions are violated, a <see
        /// cref="BadRequestException"/> is thrown.</remarks>
        /// <param name="userId">The user ID to validate. Must not be null, empty, or consist only of whitespace.</param>
        /// <exception cref="BadRequestException">Thrown if <paramref name="userId"/> is null, empty, or consists only of whitespace; if its length exceeds 50
        /// characters; or if it contains invalid characters. Valid characters are letters, digits, spaces, underscores,
        /// and hyphens.</exception>
        public static void ValidateUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new BadRequestException("UserId không được để trống.");

            if (userId.Length > 50)
                throw new BadRequestException("UserId không được vượt quá 50 ký tự.");

            if (!Regex.IsMatch(userId, @"^[a-zA-Z0-9 _-]+$"))
                throw new BadRequestException("UserId không được chứa ký tự đặc biệt.");
        }
        /// <summary>
        /// Validates the specified note to ensure it meets length and character requirements.
        /// </summary>
        /// <remarks>If the note is <see langword="null"/>, no validation is performed.</remarks>
        /// <param name="note">The note to validate. Can be <see langword="null"/>.</param>
        /// <exception cref="BadRequestException">Thrown if the note exceeds 100 characters or contains invalid characters. Valid characters include letters,
        /// digits, spaces, underscores, and hyphens.</exception>
        public static void ValidateNote(string? note)
        {
            if (note != null)
            {
                if (note.Length > 100)
                    throw new BadRequestException("Ghi chú không được vượt quá 100 ký tự.");

                if (!Regex.IsMatch(note, @"^[a-zA-Z0-9 _-]+$"))
                    throw new BadRequestException("Ghi chú không được chứa ký tự đặc biệt.");
            }
        }
        /// <summary>
        /// Validates and converts a task status value to its corresponding string representation.
        /// </summary>
        /// <remarks>This method supports both numeric and string representations of task statuses.
        /// Numeric values are mapped to their corresponding enum names, while string values are validated against the
        /// defined enum names. If the input is invalid, a <see cref="BadRequestException"/> is thrown with details
        /// about the valid values.</remarks>
        /// <param name="status">The status value to validate and convert. This can be a string representation of a status name (e.g.,
        /// "Preparing") or a numeric value (1-4) corresponding to a status.</param>
        /// <returns>The validated and converted status as a string. Returns <see langword="null"/> if the input is <see
        /// langword="null"/> or whitespace. If the input is a valid numeric value, it is converted to the corresponding
        /// status name. If the input is already a valid status name, it is returned as-is.</returns>
        /// <exception cref="BadRequestException">Thrown if the input <paramref name="status"/> is invalid. Valid values are: numeric values 1 (Preparing), 2
        /// (InProgress), 3 (Editing), 4 (Completed), or their corresponding status names.</exception>
        public static string? ValidateAndConvertStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return null; // Cho phép null hoặc trống, mặc định là "Preparing" trong handler

            // Kiểm tra nếu là số (1-4)
            if (int.TryParse(status, out int statusValue))
            {
                if (statusValue >= 1 && statusValue <= 4)
                {
                    // Ánh xạ số sang giá trị enum
                    Array values = Enum.GetValues(typeof(ProjectTaskStatus));
                    string? enumName = Enum.GetName(typeof(ProjectTaskStatus), statusValue - 1); // -1 vì enum bắt đầu từ 0
                    if (enumName == null)
                        throw new BadRequestException($"Giá trị Status '{statusValue}' không hợp lệ sau ánh xạ.");
                    return enumName;
                }
            }

            // Kiểm tra nếu là chuỗi
            if (!Enum.GetNames(typeof(ProjectTaskStatus)).Contains(status, StringComparer.OrdinalIgnoreCase))
            {
                throw new BadRequestException($"Giá trị Status '{status}' không hợp lệ. Các giá trị hợp lệ: {string.Join(", ", Enum.GetNames(typeof(ProjectTaskStatus)))} hoặc các số: 1 (Preparing), 2 (InProgress), 3 (Editing), 4 (Completed).");
            }

            return status; // Trả về chuỗi gốc nếu hợp lệ
        }
        /// <summary>
        /// Validates the specified due date to ensure it is not earlier than the current date.
        /// </summary>
        /// <param name="dueDate">The due date to validate. Can be <see langword="null"/>.</param>
        /// <exception cref="BadRequestException">Thrown if <paramref name="dueDate"/> is not <see langword="null"/> and is earlier than the current date.</exception>
        public static void ValidateDueDate(DateTime? dueDate)
        {
            if (dueDate.HasValue && dueDate.Value < DateTime.Today)
                throw new BadRequestException("Ngày đến hạn không được nhỏ hơn ngày hiện tại.");
        }
        /// <summary>
        /// Validates the specified expiration date against certain conditions.
        /// </summary>
        /// <remarks>This method ensures that the expiration date is not in the past and, if a due date is
        /// provided,  that the expiration date is not earlier than the due date.</remarks>
        /// <param name="expireDate">The expiration date to validate. Can be <see langword="null"/>.</param>
        /// <param name="dueDate">The due date to compare against. Can be <see langword="null"/>.</param>
        /// <exception cref="BadRequestException">Thrown if <paramref name="expireDate"/> is earlier than the current date,  or if <paramref
        /// name="expireDate"/> is earlier than <paramref name="dueDate"/> when both are provided.</exception>
        public static void ValidateExpireDate(DateTime? expireDate, DateTime? dueDate)
        {
            if (expireDate.HasValue && expireDate.Value < DateTime.Today)
                throw new BadRequestException("Ngày hết hạn không được nhỏ hơn ngày hiện tại.");

            if (expireDate.HasValue && dueDate.HasValue && expireDate.Value < dueDate.Value)
                throw new BadRequestException("Ngày hết hạn không được nhỏ hơn ngày đến hạn.");
        }
        /// <summary>
        /// Validates the specified project ID to ensure it meets required constraints.
        /// </summary>
        /// <remarks>If <paramref name="projectId"/> is <see langword="null"/>, no validation is
        /// performed.</remarks>
        /// <param name="projectId">The project ID to validate. Can be <see langword="null"/>.</param>
        /// <exception cref="BadRequestException">Thrown if <paramref name="projectId"/> is not <see langword="null"/> and: <list type="bullet">
        /// <item><description>Is empty or consists only of whitespace.</description></item> <item><description>Exceeds
        /// 50 characters in length.</description></item> <item><description>Contains characters other than letters,
        /// digits, spaces, underscores, or hyphens.</description></item> </list></exception>
        public static void ValidateProjectId(string? projectId)
        {
            if (projectId != null)
            {
                if (string.IsNullOrWhiteSpace(projectId))
                    throw new BadRequestException("ProjectId không được để trống.");

                if (projectId.Length > 50)
                    throw new BadRequestException("ProjectId không được vượt quá 50 ký tự.");

                if (!Regex.IsMatch(projectId, @"^[a-zA-Z0-9 _-]+$"))
                    throw new BadRequestException("ProjectId không được chứa ký tự đặc biệt.");
            }
        }
    }
}