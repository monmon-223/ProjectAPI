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
            ValidateStatus(command.Status);
            ValidateDueDate(command.DueDate);
            ValidateExpireDate(command.ExpireDate, command.DueDate);
            ValidateProjectId(command.ProjectId);
        }

        public static void ValidateUpdateProjectTask(UpdateProjectTaskCommand command)
        {
            if (command.Name != null) ValidateName(command.Name);
            if (command.UserId != null) ValidateUserId(command.UserId);
            if (command.Note != null) ValidateNote(command.Note);
            if (command.Status.HasValue) ValidateStatus(command.Status);
            if (command.DueDate.HasValue) ValidateDueDate(command.DueDate);
            if (command.ExpireDate.HasValue) ValidateExpireDate(command.ExpireDate, command.DueDate);
        }

        public static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("Tên nhiệm vụ không được để trống.");

            if (name.Length > 100)
                throw new BadRequestException("Tên nhiệm vụ không được vượt quá 100 ký tự.");

            if (!Regex.IsMatch(name, @"^[a-zA-Z0-9 _-]+$"))
                throw new BadRequestException("Tên nhiệm vụ không được chứa ký tự đặc biệt.");
        }

        public static void ValidateUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new BadRequestException("UserId không được để trống.");

            if (userId.Length > 50)
                throw new BadRequestException("UserId không được vượt quá 50 ký tự.");

            if (!Regex.IsMatch(userId, @"^[a-zA-Z0-9 _-]+$"))
                throw new BadRequestException("UserId không được chứa ký tự đặc biệt.");
        }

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

        public static void ValidateStatus(ProjectTaskStatus? status)
        {
            if (!status.HasValue)
                throw new BadRequestException("Trạng thái không được để trống.");
        }

        public static void ValidateDueDate(DateOnly? dueDate)
        {
            if (dueDate.HasValue && dueDate.Value < DateOnly.FromDateTime(DateTime.Today))
                throw new BadRequestException("Ngày đến hạn không được nhỏ hơn ngày hiện tại.");
        }

        public static void ValidateExpireDate(DateOnly? expireDate, DateOnly? dueDate)
        {
            if (expireDate.HasValue && expireDate.Value < DateOnly.FromDateTime(DateTime.Today))
                throw new BadRequestException("Ngày hết hạn không được nhỏ hơn ngày hiện tại.");

            if (expireDate.HasValue && dueDate.HasValue && expireDate.Value < dueDate.Value)
                throw new BadRequestException("Ngày hết hạn không được nhỏ hơn ngày đến hạn.");
        }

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