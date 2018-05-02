using CommonTypes;
using Verisoft.EntityLibrary;
using System;
using Verisoft.Applications.BackOffice.Models.ContactInfo;
using Verisoft.CommonModules.CommonTypes;
using Verisoft.Modules.Services.UnitOfWork;
using Verisoft.EntityLibrary.Model;
using Verisoft.Applications.BackOffice.Extensions;

namespace TmsWebAPI.Extensions.ContactInfo
{
    public static class ContactInfoEditModelMappingExtensions
    { 
        public static Contactinfo ToEntity(this ContactInfoEditModel model)
        {
            var contactinfo = model.MapTo<ContactInfoEditModel, Contactinfo>();
            contactinfo.Insertdate = DateTime.Now;
            contactinfo.InsertuserId = UserProfile.Current.UserID;
            return contactinfo;
        }

        public static Contactinfo ToEntity(this ContactInfoEditModel model, Contactinfo destination)
        {
            var contactinfo = model.MapTo(destination);
            contactinfo.Lastupdatedate = DateTime.Now;
            contactinfo.LastupdateuserId = UserProfile.Current.UserID;
            return contactinfo;
        }

        public static void AddContactInfoToContactInfoRepository(IUnitOfWork unitOfWork, ContactInfoEditModel contactInfoEditModel, Enums.ObjectType objectType, Enums.ContactInfoType contactInfoType, int objectId)
        {
            if (contactInfoEditModel != null)
            {
                var contactInfo = contactInfoEditModel.ToEntity();
                contactInfo.ObjecttypeId = (int)objectType;
                contactInfo.ContactinfotypeId = (int)contactInfoType;
                contactInfo.ObjectId = objectId;
                unitOfWork.Repository<Contactinfo>().Add(contactInfo);
            }
        }

        public static void UpdateContactInfoToContactInfoRepository(IUnitOfWork unitOfWork, Contactinfo contactInfo, ContactInfoEditModel contactInfoEditModel, Enums.ObjectType objectType, Enums.ContactInfoType contactInfoType, int objectId)
        {
            if (contactInfoEditModel != null && contactInfo == null)
                AddContactInfoToContactInfoRepository(unitOfWork, contactInfoEditModel, objectType, contactInfoType, objectId);

            else if (contactInfoEditModel != null)
            {
                var contact = contactInfoEditModel.ToEntity(contactInfo);
                contact.ObjecttypeId = (int)objectType;
                contact.ObjectId = objectId;
                contact.ContactinfotypeId = (int)contactInfoType;
                unitOfWork.Repository<Contactinfo>().Edit(contact);
            }
        }
    }
}