using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitaptulam_organization
{
    public class Organization
    {
        public int OrgID { get; set; }
        public string OrgName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }

        // Validate Organization Name
        public static string ValidateOrgName(string orgName)
        {
            if (string.IsNullOrWhiteSpace(orgName))
                return "Organization Name is required";

            if (orgName.Length < 3 || orgName.Length > 255)
                return "Organization Name must be between 3 and 255 characters";

            return null; // Valid
        }

        // Validate Email
        public static string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null; // Email is optional

            // Simple email validation
            if (!email.Contains("@") || !email.Contains("."))
                return "Invalid email format";

            return null; // Valid
        }

        // Validate Phone
        public static string ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null; // Phone is optional

            // Check if contains only digits
            if (!phone.All(char.IsDigit))
                return "Phone must contain only digits";

            if (phone.Length < 9 || phone.Length > 12)
                return "Phone must be between 9 and 12 digits";

            return null; // Valid
        }
    }
}
