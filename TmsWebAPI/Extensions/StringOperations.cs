using Verisoft.CommonModules.CommonTypes;

namespace Verisoft.Applications.BackOffice.Extensions
{
    public static class StringOperations
    { 
        public static byte[] PreparePermissionFromString(string[] permissions)
        {
            byte[] permission = { 0x00 };
            if (permissions != null)
            {
                foreach (var item in permissions)
                {
                    var perm = Encode.HexStringToByteArray(item, false)[0];
                    permission[0] ^= perm;
                }
            }
            return permission;
        }
    }
}