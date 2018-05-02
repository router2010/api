using FluentValidation;
using Verisoft.Applications.BackOffice.Models.ContactInfo; 

namespace Verisoft.Applications.BackOffice.Validator.ContactInfo
{
    public class ContactInfoEditModelValidator : AbstractValidator<ContactInfoEditModel>
    {
        public ContactInfoEditModelValidator()
        {
            RuleFor(r => r.COUNTRY)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for country.");

            RuleFor(r => r.CITY)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for city.");

            RuleFor(r => r.STATE)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for town.");

            RuleFor(r => r.ADDRESS)
                .Length(0, 240)
                .WithMessage("You max enter 240 character for street address.");

            RuleFor(r => r.ADDRESS2)
                .Length(0, 240)
                .WithMessage("You max enter 240 character for address 2.");

            RuleFor(r => r.POSTCODE)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for post code.");

            RuleFor(r => r.PHONE)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for phone.");

            RuleFor(r => r.MOBILE)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for mobile.");

            RuleFor(r => r.FAX)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for fax.");

            RuleFor(r => r.EMAIL)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for email.");

            RuleFor(r => r.EMAIL)
                .EmailAddress()
                .WithMessage("Please enter a valid email.");

            RuleFor(r => r.WEB)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for web.");

            //RuleFor(r => r.WEB)
            //    .WebSite()
            //    .WithMessage("Please enter a valid web site address.");

            RuleFor(r => r.TAXOFFICE)
                .Length(0, 20)
                .WithMessage("You max enter 20 character for tax info.");

            RuleFor(r => r.TAXNUMBER)
                .Length(0, 10)
                .WithMessage("You max enter 10 character for tax number.");

            RuleFor(r => r.SUFFIX)
                .Length(0, 25)
                .WithMessage("You max enter 25 character for suffix.");

            RuleFor(r => r.FIRSTNAME)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for first name.");

            RuleFor(r => r.LASTNAME)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for last name.");

            RuleFor(r => r.ALTERNATEEMAIL)
                .Length(0, 50)
                .WithMessage("You max enter 50 character for alternate email.");

            RuleFor(r => r.ALTERNATEEMAIL)
                .EmailAddress()
                .WithMessage("Please enter a valid alternate email.");

            RuleFor(r => r.ALTERNATEPHONE)
                .Length(0, 30)
                .WithMessage("You max enter 30 character for alternate phone.");
        }
    }
}