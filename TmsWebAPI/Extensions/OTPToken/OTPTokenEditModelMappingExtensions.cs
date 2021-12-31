using TmsWebAPI.Models.OTPToken;
using Verisoft.Applications.BackOffice.Extensions;

namespace TmsWebAPI.Extensions.OTPToken
{
    public static class OTPTokenEditModelMappingExtensions
    {
        public static OTPTokenEditModel ToModel(this Verisoft.EntityLibrary.Model.OTPToken entity)
        {
            if (entity == null)
                return null;

            var model = new OTPTokenEditModel();
            if (entity != null)
            {
                model.OtpTokenId = entity.OtpTokenId;
                model.Code = entity.Code;
                model.Expiry = entity.Expiry;
                model.Status = entity.Status;
            }

            return model;
        }

        public static Verisoft.EntityLibrary.Model.OTPToken ToEntity(this OTPTokenEditModel model)
        {
            var merchant = model.MapTo<OTPTokenEditModel, Verisoft.EntityLibrary.Model.OTPToken>();
            //merchant.Insertdate = DateTime.Now;
            //merchant.InsertuserId = UserProfile.Current.UserID;
            return merchant;
        }

    }
}