using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitaptulam_organization
{
    public partial class OrganizationForm : Form
    {
        private OrganizationRepository repository;
        private int savedOrgId = -1;

        // Khai báo controls
        private Label lblOrgName;
        private TextBox txtOrgName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnSave;
        private Button btnBack;
        private Button btnDirector;

        public OrganizationForm()
        {
            InitializeComponent();
            InitializeCustomComponents();

            // Connection string
            string connectionString = "Server=.;Database=OrganizationDB;Trusted_Connection=True;";
            repository = new OrganizationRepository(connectionString);
        }

        private void InitializeCustomComponents()
        {
            // Thiết lập Form
            this.Text = "Organization Management";
            this.Size = new Size(550, 280);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Label Organization Name
            lblOrgName = new Label();
            lblOrgName.Text = "Organization Name *";
            lblOrgName.Location = new Point(20, 20);
            lblOrgName.Size = new Size(150, 20);
            lblOrgName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.Controls.Add(lblOrgName);

            // TextBox Organization Name
            txtOrgName = new TextBox();
            txtOrgName.Location = new Point(200, 18);
            txtOrgName.Size = new Size(300, 23);
            txtOrgName.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(txtOrgName);

            // Label Address
            lblAddress = new Label();
            lblAddress.Text = "Address";
            lblAddress.Location = new Point(20, 60);
            lblAddress.Size = new Size(150, 20);
            lblAddress.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(lblAddress);

            // TextBox Address
            txtAddress = new TextBox();
            txtAddress.Location = new Point(200, 58);
            txtAddress.Size = new Size(300, 23);
            txtAddress.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(txtAddress);

            // Label Phone
            lblPhone = new Label();
            lblPhone.Text = "Phone";
            lblPhone.Location = new Point(20, 100);
            lblPhone.Size = new Size(150, 20);
            lblPhone.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(lblPhone);

            // TextBox Phone
            txtPhone = new TextBox();
            txtPhone.Location = new Point(200, 98);
            txtPhone.Size = new Size(300, 23);
            txtPhone.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(txtPhone);

            // Label Email
            lblEmail = new Label();
            lblEmail.Text = "Email";
            lblEmail.Location = new Point(20, 140);
            lblEmail.Size = new Size(150, 20);
            lblEmail.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(lblEmail);

            // TextBox Email
            txtEmail = new TextBox();
            txtEmail.Location = new Point(200, 138);
            txtEmail.Size = new Size(300, 23);
            txtEmail.Font = new Font("Segoe UI", 9F);
            this.Controls.Add(txtEmail);

            // Button Save
            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(200, 180);
            btnSave.Size = new Size(90, 30);
            btnSave.Font = new Font("Segoe UI", 9F);
            btnSave.BackColor = Color.FromArgb(0, 120, 215);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += btnSave_Click;
            this.Controls.Add(btnSave);

            // Button Back
            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Location = new Point(300, 180);
            btnBack.Size = new Size(90, 30);
            btnBack.Font = new Font("Segoe UI", 9F);
            btnBack.BackColor = Color.Gray;
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += btnBack_Click;
            this.Controls.Add(btnBack);

            // Button Director
            btnDirector = new Button();
            btnDirector.Text = "Director";
            btnDirector.Location = new Point(400, 180);
            btnDirector.Size = new Size(90, 30);
            btnDirector.Font = new Font("Segoe UI", 9F);
            btnDirector.BackColor = Color.FromArgb(0, 150, 136);
            btnDirector.ForeColor = Color.White;
            btnDirector.FlatStyle = FlatStyle.Flat;
            btnDirector.Cursor = Cursors.Hand;
            btnDirector.Enabled = false; // Disable ban đầu
            btnDirector.Click += btnDirector_Click;
            this.Controls.Add(btnDirector);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate Organization Name
            string orgNameError = Organization.ValidateOrgName(txtOrgName.Text);
            if (orgNameError != null)
            {
                MessageBox.Show(orgNameError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtOrgName.Focus();
                return;
            }

            // Validate Email
            string emailError = Organization.ValidateEmail(txtEmail.Text);
            if (emailError != null)
            {
                MessageBox.Show(emailError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }

            // Validate Phone
            string phoneError = Organization.ValidatePhone(txtPhone.Text);
            if (phoneError != null)
            {
                MessageBox.Show(phoneError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhone.Focus();
                return;
            }

            // Check if OrgName already exists
            if (repository.IsOrgNameExists(txtOrgName.Text))
            {
                MessageBox.Show("Organization Name already exists", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtOrgName.Focus();
                return;
            }

            // Save to database
            try
            {
                Organization org = new Organization
                {
                    OrgName = txtOrgName.Text.Trim(),
                    Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                    Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
                };

                savedOrgId = repository.SaveOrganization(org);

                MessageBox.Show("Save successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Enable Director button
                btnDirector.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving organization: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDirector_Click(object sender, EventArgs e)
        {
            if (savedOrgId > 0)
            {
                MessageBox.Show($"Open Director Management for Organization ID: {savedOrgId}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // TODO: Mở form Director Management
                // DirectorForm directorForm = new DirectorForm(savedOrgId);
                // directorForm.Show();
            }
        }
    }
}
