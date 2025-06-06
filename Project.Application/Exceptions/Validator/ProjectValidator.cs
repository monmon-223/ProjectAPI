using Project.Application.Features.Projects.Commands.CreateProject;
using Project.Application.Features.Projects.Commands.UpdateProject;
using System.Text.RegularExpressions;

namespace Project.Application.Exceptions.Validator
{
    public class ProjectValidator
    {
        public static void ValidateCreateProject(CreateProjectCommand command)
        {
            ValidateName(command.Name);
            ValidateDueDate(command.DueDate);
            ValidateExpireDate(command.ExpireDate);
        }
        public static void ValidateUpdateProject(UpdateProjectCommand command)
        {
            ValidateId(command.Id);
            ValidateName(command.Name);
            ValidateDueDate(command.DueDate);
            ValidateExpireDate(command.ExpireDate);
        }
        public static void ValidateId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new BadRequestException("Id không được để trống.");
            }
        }
        public static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("Name không được để trống.");
            //Không dài quá 20 ký tự
            if (name.Length > 20)
                throw new BadRequestException("Name không được dài quá 20 ký tự.");
            //Không chứa ký tự đặc biệt
            if (!Regex.IsMatch(name, @"^[a-zA-Z0-9 _-]+$"))
                throw new BadRequestException("Name không được chứa ký tự đặc biệt.");
        }

        public static void ValidateDueDate(DateTimeOffset? dueDate)
        {
            if (dueDate.HasValue)
            {
                if (dueDate.Value <= DateTimeOffset.UtcNow)
                {
                    throw new BadRequestException("Ngày đến hạn phải là ngày trong tương lai.");
                }
            }
        }

        public static void ValidateExpireDate(DateTimeOffset? expireDate)
        {
            if (expireDate.HasValue)
            {
                if (expireDate.Value <= DateTimeOffset.UtcNow)
                {
                    throw new BadRequestException("Ngày hết hạn phải là ngày trong tương lai.");
                }
            }
        }
    }
}
