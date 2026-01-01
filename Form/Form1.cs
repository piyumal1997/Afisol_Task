using System.Text.RegularExpressions;
using TestWinFormsApp.Model;
using TestWinFormsApp.BAL;
using TestWinFormsApp.DAL;
using System.Diagnostics;

namespace TestWinFormsApp
{
    public partial class Form1 : Form
    {
        private Service _service;
        private Contact currentContact = null;
        private List<Country> countries;
        private bool _allowSelectionLoad = false;

        public Form1()
        {
            InitializeComponent();
            _service = new Service();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //TestConnection();
            LoadCountries();
            RefreshGrid();
            _allowSelectionLoad = false; 
            ClearFields();               
            New_Click(null, null);   
            _allowSelectionLoad = true;
            ClearFields();  
            Names.Focus();
        }

        private void LoadCountries()
        {
            countries = _service.GetAllCountries();
            Country.DataSource = countries;
            Country.DisplayMember = "CountryName";
            Country.ValueMember = "CountryID";
            Country.SelectedIndex = -1;
        }

        private void New_Click(object sender, EventArgs e)
        {
            ClearFields();
            currentContact = null;
            _allowSelectionLoad = true;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            if (currentContact != null)
            {
                MessageBox.Show("Use 'Update' button to modify existing contact.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var contact = GetContactFromForm();
            string result = _service.AddContact(contact);

            if (result.StartsWith("Success"))
            {
                MessageBox.Show(result, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                RefreshGrid();
            }
            else
            {
                MessageBox.Show(result, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (currentContact == null)
            {
                MessageBox.Show("Please select a contact from the grid to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFields())
                return;

            var contact = GetContactFromForm();
            contact.ContactID = currentContact.ContactID;
            string result = _service.UpdateContact(contact);

            if (result.StartsWith("Success"))
            {
                MessageBox.Show(result, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                currentContact = null;
                RefreshGrid();
            }
            else
            {
                MessageBox.Show(result, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (currentContact == null)
            {
                MessageBox.Show("Please select a contact from the grid to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete contact: {currentContact.Name}?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string deleteResult = _service.DeleteContact(currentContact.ContactID);
                if (deleteResult.StartsWith("Success"))
                {
                    MessageBox.Show(deleteResult, "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    currentContact = null;
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(deleteResult, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateFields()
        {
            string name = Names.Text.Trim();
            string address = Address.Text.Trim();
            string mobile = Mobile.Text.Replace(" ", "").Replace("-", "").Replace("_", "");
            string telephone = Telephone.Text.Replace(" ", "").Replace("-", "").Replace("_", "");
            string email = Email.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Names.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Address.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(mobile))
            {
                MessageBox.Show("Mobile is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Mobile.Focus();
                return false;
            }

            if (mobile.Length != 10 || !Regex.IsMatch(mobile, @"^\d{10}$"))
            {
                MessageBox.Show("Mobile must contain exactly 10 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Mobile.Focus();
                return false;
            }

            if (!string.IsNullOrEmpty(telephone) && (telephone.Length != 10 || !Regex.IsMatch(telephone, @"^\d{10}$")))
            {
                MessageBox.Show("Telephone must contain exactly 10 digits if provided.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Telephone.Focus();
                return false;
            }

            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Email.Focus();
                return false;
            }

            if (Country.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a country.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Country.Focus();
                return false;
            }

            return true;
        }

        private Contact GetContactFromForm()
        {
            return new Contact
            {
                Name = Names.Text.Trim(),
                Address = Address.Text.Trim(),
                Telephone = Telephone.Text.Replace(" ", "").Replace("-", ""),
                Mobile = Mobile.Text.Replace(" ", "").Replace("-", ""),
                Email = Email.Text.Trim(),
                CountryID = (int)Country.SelectedValue
            };
        }

        private void ClearFields()
        {
            Names.Text = "";
            Address.Text = "";
            Telephone.Text = "";
            Mobile.Text = "";
            Email.Text = "";
            Country.SelectedIndex = -1;
            Names.Focus();
        }

        private void RefreshGrid()
        {
            dataGridView1.Rows.Clear();
            var contacts = _service.GetAllContacts();
            foreach (var contact in contacts)
            {
                dataGridView1.Rows.Add(
                    contact.ContactID,
                    contact.Name,
                    contact.Address,
                    contact.Telephone,
                    contact.Mobile,
                    contact.Email,
                    contact.Country
                );
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (!_allowSelectionLoad)
                return;

            if (dataGridView1.SelectedRows.Count == 0)
            {
                currentContact = null;
                return;
            }

            var selectedRow = dataGridView1.SelectedRows[0];

            var idCell = selectedRow.Cells[0].Value;

            if (idCell == null || !int.TryParse(idCell.ToString(), out int contactId))
                return;

            currentContact = _service.GetContactById(contactId);

            if (currentContact != null)
            {
                Names.Text = currentContact.Name ?? "";
                Address.Text = currentContact.Address ?? "";
                Telephone.Text = currentContact.Telephone ?? "";
                Mobile.Text = currentContact.Mobile ?? "";
                Email.Text = currentContact.Email ?? "";

                if (currentContact.CountryID > 0)
                    Country.SelectedValue = currentContact.CountryID;
                else
                    Country.SelectedIndex = -1;
            }
        }

        private void TestConnection()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MessageBox.Show("Database connected successfully!", "Success");
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection FAILED:\n" + ex.Message, "Connection Error");
            }
        }
    }
}
