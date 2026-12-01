using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class CustomerAccess : ICustomerAccess
    {
        private readonly string? _connectionString;

        public CustomerAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("JustTickItConnection");
        }

        //henter alle kunder ved at joine customer og User tabeller
        public IEnumerable<Customer>? GetCustomerAll()
        {
            List<Customer>? foundCustomers = null;
            Customer readCustomer;
            string queryString = "SELECT c.customerId, u.name, u.email, u.phoneNo " +
                "FROM Customer c INNER JOIN[User] u ON c.customerId = u.userId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                con.Open();
                //Udføre read 
                SqlDataReader customerReader = readCommand.ExecuteReader();
                // Collect data
                foundCustomers = new List<Customer>();
                while (customerReader.Read())
                {
                    readCustomer = GetCustomerFromReader(customerReader);
                    foundCustomers.Add(readCustomer);
                }
            }
            return foundCustomers;
        }

        // opretter en ny kunde ved først at indsætte en User og derefter en Customer
        public int CreateCustomer(Customer customerToAdd)
        {
            int newId = -1;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();

                // opretter en user
                string insertUserSql =
                    "INSERT INTO [User] (name, email, phoneNo) " +
                    "OUTPUT INSERTED.userId " +
                    "VALUES (@Name, @Mail, @Phone)";

                using (SqlCommand createUserCmd = new SqlCommand(insertUserSql, con))
                {
                    createUserCmd.Parameters.Add(new SqlParameter("@Name", customerToAdd.Name));
                    createUserCmd.Parameters.Add(new SqlParameter("@Mail", (object?)customerToAdd.Mail ?? DBNull.Value));
                    createUserCmd.Parameters.Add(new SqlParameter("@Phone", (object?)customerToAdd.Phone ?? DBNull.Value));

                    object? result = createUserCmd.ExecuteScalar();
                    if (result != null)
                    {
                        newId = Convert.ToInt32(result);
                    }
                }

                // opretter en customer
                string insertCustomerSql = "INSERT INTO Customer (customerId) VALUES (@Id)";

                using (SqlCommand createCustomerCmd = new SqlCommand(insertCustomerSql, con))
                {
                    createCustomerCmd.Parameters.Add(new SqlParameter("@Id", newId));
                    createCustomerCmd.ExecuteNonQuery();
                }
            }
            return newId;
        }


        // Henter en kunde baseret på customerId via join mellem Customer og User.
        public Customer? GetCustomerById(int targetId)
        {
            Customer? foundCustomer = null;
            string queryString = @" 
                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; 
                SELECT c.customerId, u.name, u.email, u.phoneNo 
                FROM Customer c 
                INNER JOIN[User] u ON c.customerId = u.userId 
                WHERE c.customerId = @Id";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                //Forbereder SQL
                SqlParameter idParam = new SqlParameter("@Id", targetId);
                readCommand.Parameters.Add(idParam); 
                con.Open();
                // Execute 
                SqlDataReader customerReader = readCommand.ExecuteReader();
                if (customerReader.Read())
                {
                    foundCustomer = GetCustomerFromReader(customerReader);
                }
            }
            return foundCustomer;
        }


       
        //mapper data fra sqlDataReader til et customer objekt 
        private Customer GetCustomerFromReader(SqlDataReader customerReader)
        {
            int tempId;
            string? tempMail;
            string? tempPhone;
            string tempName;

            tempName = customerReader.GetString(customerReader.GetOrdinal("name"));
            tempMail = customerReader.IsDBNull(customerReader.GetOrdinal("email")) ? null :
                customerReader.GetString(customerReader.GetOrdinal("email"));
            tempPhone = customerReader.IsDBNull(customerReader.GetOrdinal("phoneNo")) ? null :
                customerReader.GetString(customerReader.GetOrdinal("phoneNo"));
            tempId = customerReader.GetInt32(customerReader.GetOrdinal("customerId"));
            Customer foundCustomer;
            foundCustomer = new(tempId, tempName, tempMail, tempPhone);
            return foundCustomer;
        }

        // Ikke implementerede metoder under
        public bool DeleteCustomerById(int id)
        {
            throw new NotImplementedException();
        }
        public bool UpdateCustomer(Customer customerToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
