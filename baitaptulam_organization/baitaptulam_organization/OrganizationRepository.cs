using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitaptulam_organization
{
    public class OrganizationRepository
    {
        private string connectionString;

        public OrganizationRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Kiểm tra OrgName đã tồn tại chưa
        public bool IsOrgNameExists(string orgName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM ORGANIZATION WHERE LOWER(OrgName) = LOWER(@OrgName)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrgName", orgName);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        // Lưu Organization vào database
        public int SaveOrganization(Organization org)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO ORGANIZATION (OrgName, Address, Phone, Email, CreatedDate) 
                                 VALUES (@OrgName, @Address, @Phone, @Email, GETDATE());
                                 SELECT CAST(SCOPE_IDENTITY() as int);";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrgName", org.OrgName);
                cmd.Parameters.AddWithValue("@Address", (object)org.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object)org.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)org.Email ?? DBNull.Value);

                conn.Open();
                int newOrgId = (int)cmd.ExecuteScalar();
                return newOrgId;
            }
        }

        // Lấy Organization theo ID
        public Organization GetOrganizationById(int orgId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM ORGANIZATION WHERE OrgID = @OrgID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrgID", orgId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Organization
                    {
                        OrgID = (int)reader["OrgID"],
                        OrgName = reader["OrgName"].ToString(),
                        Address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : null,
                        Phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : null,
                        Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : null,
                        CreatedDate = (DateTime)reader["CreatedDate"]
                    };
                }
                return null;
            }
        }
    }
}
