using CIS.Models;
using System.Security.Claims;

namespace CIS.AppData
{
    public class BaseClass
    {
        public async Task<List<UserRoleDt>> ValidateMenuAccess(ClaimsPrincipal User)
        {
            var _context = new appContext();
            Guid? roleId;

            List<UserRoleDt> roleDetail = new List<UserRoleDt>();


            return roleDetail;
        }

        public string PasswordEncript(string pass)
        {
            try
            {
                byte[] toEncodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(pass);
                string returnValue = System.Convert.ToBase64String(toEncodeAsBytes);
                return returnValue;

            }
            catch (Exception)
            {

                throw;
            }
        }

        public string PasswordDecrypt(string pass)
        {
            try
            {
                byte[] encodedDataAsBytes = System.Convert.FromBase64String(pass);
                string returnValue = System.Text.ASCIIEncoding.ASCII.GetString(encodedDataAsBytes);
                return returnValue;

            }
            catch (Exception)
            {

                throw;
            }
        }

    }


}

