using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestWinFormsApp.Model;

namespace TestWinFormsApp.DAL
{
    internal class Repository
    {

        public string AddContact(Contact contact)
        {
            if (contact == null || string.IsNullOrWhiteSpace(contact.Name))
                return "Invalid contact: Name is required.";

            const string checkDuplicateQuery = "SELECT COUNT(1) FROM tblContact WHERE Name = @Name";
            const string insertQuery = @"
                INSERT INTO tblContact (Name, Address, Telephone, Mobile, Email, CountryID)
                VALUES (@Name, @Address, @Telephone, @Mobile, @Email, @CountryID);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                using var transaction = conn.BeginTransaction();

                // Check for duplicate name
                using (var cmdCheck = new SqlCommand(checkDuplicateQuery, conn, transaction))
                {
                    cmdCheck.Parameters.AddWithValue("@Name", contact.Name.Trim());
                    int existingCount = (int)cmdCheck.ExecuteScalar();
                    if (existingCount > 0)
                    {
                        transaction.Rollback();
                        return "A contact with this name already exists.";
                    }
                }

                // Insert
                using var cmdInsert = new SqlCommand(insertQuery, conn, transaction);
                cmdInsert.Parameters.AddWithValue("@Name", contact.Name.Trim());
                cmdInsert.Parameters.AddWithValue("@Address", contact.Address ?? (object)DBNull.Value);
                cmdInsert.Parameters.AddWithValue("@Telephone", contact.Telephone ?? (object)DBNull.Value);
                cmdInsert.Parameters.AddWithValue("@Mobile", contact.Mobile ?? (object)DBNull.Value);
                cmdInsert.Parameters.AddWithValue("@Email", contact.Email ?? (object)DBNull.Value);
                cmdInsert.Parameters.AddWithValue("@CountryID", contact.CountryID);

                int contactID = (int)cmdInsert.ExecuteScalar();

                if (contactID <= 0)
                {
                    transaction.Rollback();
                    return "Failed to create contact: No ID returned.";
                }

                transaction.Commit();
                return $"Success: Contact created with ID {contactID}.";
            }
            catch (Exception ex)
            {
                File.AppendAllText("error.log",
                    $"{DateTime.Now}: AddContact failed - {ex.Message}\n{ex.StackTrace}\n\n");
                return "An error occurred while adding the contact.";
            }
        }

        public string UpdateContact(Contact contact)
        {
            if (contact == null || contact.ContactID <= 0 || string.IsNullOrWhiteSpace(contact.Name))
                return "Invalid contact: Valid ContactID and Name are required.";

            const string checkDuplicateQuery = @"
                SELECT COUNT(1)
                FROM tblContact
                WHERE Name = @Name
                  AND ContactID != @ContactID";

            const string updateQuery = @"
                UPDATE tblContact
                SET Name = @Name,
                    Address = @Address,
                    Telephone = @Telephone,
                    Mobile = @Mobile,
                    Email = @Email,
                    CountryID = @CountryID
                WHERE ContactID = @ContactID";

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                using var transaction = conn.BeginTransaction();

                // Check for duplicate name (excluding current record)
                using (var cmdCheck = new SqlCommand(checkDuplicateQuery, conn, transaction))
                {
                    cmdCheck.Parameters.AddWithValue("@Name", contact.Name.Trim());
                    cmdCheck.Parameters.AddWithValue("@ContactID", contact.ContactID);
                    int duplicateCount = (int)cmdCheck.ExecuteScalar();
                    if (duplicateCount > 0)
                    {
                        transaction.Rollback();
                        return "Another contact with this name already exists.";
                    }
                }

                // Update
                using var cmdUpdate = new SqlCommand(updateQuery, conn, transaction);
                cmdUpdate.Parameters.AddWithValue("@Name", contact.Name.Trim());
                cmdUpdate.Parameters.AddWithValue("@Address", contact.Address ?? (object)DBNull.Value);
                cmdUpdate.Parameters.AddWithValue("@Telephone", contact.Telephone ?? (object)DBNull.Value);
                cmdUpdate.Parameters.AddWithValue("@Mobile", contact.Mobile ?? (object)DBNull.Value);
                cmdUpdate.Parameters.AddWithValue("@Email", contact.Email ?? (object)DBNull.Value);
                cmdUpdate.Parameters.AddWithValue("@CountryID", contact.CountryID);
                cmdUpdate.Parameters.AddWithValue("@ContactID", contact.ContactID);

                int rowsAffected = cmdUpdate.ExecuteNonQuery();
                if (rowsAffected == 0)
                {
                    transaction.Rollback();
                    return "Contact not found or no changes made.";
                }

                transaction.Commit();
                return $"Success: Contact {contact.ContactID} updated.";
            }
            catch (Exception ex)
            {
                File.AppendAllText("error.log",
                    $"{DateTime.Now}: UpdateContact failed (ID: {contact.ContactID}) - {ex.Message}\n{ex.StackTrace}\n\n");
                return "An error occurred while updating the contact.";
            }
        }

        public string DeleteContact(int contactID)
        {
            if (contactID <= 0)
                return "Invalid ContactID.";

            const string deleteQuery = @"
                DELETE FROM tblContact
                WHERE ContactID = @ContactID";

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                using var transaction = conn.BeginTransaction();

                using var cmd = new SqlCommand(deleteQuery, conn, transaction);
                cmd.Parameters.AddWithValue("@ContactID", contactID);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    transaction.Rollback();
                    return "Contact not found.";
                }

                transaction.Commit();
                return $"Success: Contact {contactID} deleted.";
            }
            catch (SqlException sqlEx)
            {
                File.AppendAllText("error.log",
                    $"{DateTime.Now}: DeleteContact failed (ID: {contactID}) - SQL Error {sqlEx.Number}: {sqlEx.Message}\n{sqlEx.StackTrace}\n\n");
                return "Database error while deleting contact";
            }
            catch (Exception ex)
            {
                File.AppendAllText("error.log",
                    $"{DateTime.Now}: DeleteContact failed (ID: {contactID}) - {ex.Message}\n{ex.StackTrace}\n\n");
                return "An error occurred while deleting the contact.";
            }
        }

        public List<Contact> GetAllContacts()
        {
            const string query = @"
                SELECT c.ContactID, c.Name, c.Address, c.Telephone, c.Mobile, c.Email, c.CountryID, ct.Country
                FROM tblContact c
                INNER JOIN tblCountry ct ON c.CountryID = ct.CountryID
                ORDER BY c.Name";

            var contacts = new List<Contact>();
            try
            {
                var dt = DbHelper.GetDataTable(query, CommandType.Text);
                foreach (DataRow row in dt.Rows)
                {
                    contacts.Add(new Contact
                    {
                        ContactID = Convert.ToInt32(row["ContactID"]),
                        Name = row["Name"]?.ToString(),
                        Address = row["Address"]?.ToString(),
                        Telephone = row["Telephone"]?.ToString(),
                        Mobile = row["Mobile"]?.ToString(),
                        Email = row["Email"]?.ToString(),
                        CountryID = Convert.ToInt32(row["CountryID"]),
                        Country = row["Country"]?.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("error.log", $"{DateTime.Now}: GetAllContacts failed - {ex.Message}\n{ex.StackTrace}\n\n");
            }
            return contacts;
        }

        public List<Country> GetAllCountries()
        {
            const string query = "SELECT CountryID, Country FROM tblCountry ORDER BY Country";
            var countries = new List<Country>();
            try
            {
                var dt = DbHelper.GetDataTable(query, CommandType.Text);
                foreach (DataRow row in dt.Rows)
                {
                    countries.Add(new Country
                    {
                        CountryID = Convert.ToInt32(row["CountryID"]),
                        CountryName = row["Country"]?.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("error.log", $"{DateTime.Now}: GetAllCountries failed - {ex.Message}\n{ex.StackTrace}\n\n");
            }
            return countries;
        }

        public Contact GetContactById(int contactID)
        {
            if (contactID <= 0)
                return null;

            const string query = @"
                    SELECT  c.ContactID, 
                            c.Name, 
                            c.Address, 
                            c.Telephone, 
                            c.Mobile, 
                            c.Email, 
                            c.CountryID, 
                            ct.Country
                    FROM tblContact c
                    INNER JOIN tblCountry ct ON c.CountryID = ct.CountryID
                    WHERE c.ContactID = @ContactID";

            try
            {
                using var conn = DbHelper.GetConnection();
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ContactID", contactID);

                conn.Open();
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Contact
                    {
                        ContactID = contactID,
                        Name = reader["Name"]?.ToString()?.Trim(),
                        Address = reader["Address"]?.ToString()?.Trim(),
                        Telephone = reader["Telephone"]?.ToString(),
                        Mobile = reader["Mobile"]?.ToString(),
                        Email = reader["Email"]?.ToString()?.Trim(),
                        CountryID = Convert.ToInt32(reader["CountryID"]),
                        Country = reader["Country"]?.ToString()
                    };
                }
            }
            catch (Exception ex)
            {
                // Log error for debugging
                System.IO.File.AppendAllText("error.log",
                    $"{DateTime.Now}: GetContactById failed (ID: {contactID}) - {ex.Message}\n{ex.StackTrace}\n\n");
            }

            return null; // Return null if not found or error occurred
        }
    }
}
