using System;
using FluentValidation;
using Verisoft.Applications.BackOffice.Models.User;
using Verisoft.Modules.Services.User;

namespace Verisoft.Applications.BackOffice.Validator.User
{
    public class UserEditModelValidator : AbstractValidator<UserEditModel>
    {
        public UserEditModelValidator()
        {
            //var userRepository = DependencyResolver.Current.GetService<IUserRepository>();

            RuleFor(r => r.NAME)
                .NotNull()
                .WithMessage("Name required.");

            RuleFor(r => r.NAME)
                .Length(0, 25)
                .WithMessage("You max enter 25 character for name.");

            RuleFor(r => r.SURNAME)
                .NotNull()
                .WithMessage("Surname required.");

            RuleFor(r => r.SURNAME)
                .Length(0, 25)
                .WithMessage("You max enter 25 character for surname.");

            RuleFor(r => r.USERNAME)
                .NotNull()
                .WithMessage("Username required.");

            RuleFor(r => r.USERNAME)
                .Length(0, 20)
                .WithMessage("You max enter 20 character for username.");

            //RuleFor(c => c.USERNAME)
            //    .Must((model, username) => IsValidUniqueUserName(model, userRepository))
            //    .WithMessage("This username already exists.");

            RuleFor(r => r.PASSWORD)
                .Length(0, 20)
                .WithMessage("You max enter 20 character for password.");

            RuleFor(r => r.EMAIL)
                .NotNull()
                .WithMessage("Email required.");

            RuleFor(r => r.EMAIL)
                .Length(0, 100)
                .WithMessage("You max enter 100 character for email.");

            RuleFor(r => r.EMAIL)
                .EmailAddress()
                .WithMessage("Please enter a valid email.");

            //RuleFor(c => c.EMAIL)
            //    .Must((model, username) => IsValidUniqueEmail(model, userRepository))
            //    .WithMessage("This email already exists.");

            RuleFor(r => r.USERTYPE_ID)
                .NotNull()
                .WithMessage("User Type required.");

            RuleFor(r => r.STATUS)
                .NotNull()
                .WithMessage("Status required.");
        }

        private bool IsValidUniqueUserName(UserEditModel model, IUserRepository userRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (userRepository == null)
                throw new ArgumentNullException(nameof(userRepository));

            var user = userRepository.FindFirstBy(r => r.Username == model.USERNAME && r.UserId != model.USER_ID);
            if (user == null)
                return true;

            return false;
        }

        private bool IsValidUniqueEmail(UserEditModel model, IUserRepository userRepository)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (userRepository == null)
                throw new ArgumentNullException(nameof(userRepository));

            var user = userRepository.FindFirstBy(r => r.Email == model.EMAIL && r.UserId != model.USER_ID);
            if (user == null)
                return true;

            return false;
        }
    }
}