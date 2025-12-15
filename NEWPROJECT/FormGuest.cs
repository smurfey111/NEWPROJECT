using NEWPROJECT;
using System;
using System.Windows.Forms;

namespace NEWPROJECT
{
    public partial class FormGuests : Form
    {
        public FormGuests()
        {
            InitializeComponent();
        }

        private void FormGuests_Load(object sender, EventArgs e)
        {
            dgvGuests.AllowUserToAddRows = false;
            dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
       
            if (txtGuestID.Text == "" ||
                txtFullName.Text == "" ||
                txtAddress.Text == "" ||
                txtContact.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            DataStore.Guests.Add(new Guest
            {
                GuestId = txtGuestID.Text,
                FullName = txtFullName.Text,
                Address = txtAddress.Text,
                ContactNo = txtContact.Text
            });

         
            dgvGuests.Rows.Add(
                txtGuestID.Text,
                txtFullName.Text,
                txtAddress.Text,
                txtContact.Text
            );

           
            ClearFields();
        }                   

       
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtGuestID.Clear();
            txtFullName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtGuestID.Focus();
        }

       
        private void btnGuestInfo_Click(object sender, EventArgs e)
        {
            FormGuests fg = new FormGuests();
            fg.Show();
            this.Hide();
        }

        private void btnRoomsType_Click(object sender, EventArgs e)
        {
            Rooms r = new Rooms();
            r.Show();
            this.Hide();
        }

        private void InitializeComponent()
        {
            label5 = new Label();
            btnClear = new Button();
            btnAdd = new Button();
            txtContact = new TextBox();
            txtAddress = new TextBox();
            txtFullName = new TextBox();
            txtGuestID = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnReservationHistory = new Button();
            btnRoomsType = new Button();
            btnGuestInfo = new Button();
            dgvGuests = new DataGridView();
            GuestID = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            Contact = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F);
            label5.Location = new Point(263, 57);
            label5.Name = "label5";
            label5.Size = new Size(372, 54);
            label5.TabIndex = 37;
            label5.Text = "Guest Management";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(617, 237);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(169, 57);
            btnClear.TabIndex = 36;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(617, 145);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(169, 60);
            btnAdd.TabIndex = 35;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(337, 267);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(247, 27);
            txtContact.TabIndex = 34;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(337, 225);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(247, 27);
            txtAddress.TabIndex = 33;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(337, 183);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(247, 27);
            txtFullName.TabIndex = 32;
            // 
            // txtGuestID
            // 
            txtGuestID.Location = new Point(337, 145);
            txtGuestID.Name = "txtGuestID";
            txtGuestID.Size = new Size(247, 27);
            txtGuestID.TabIndex = 31;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(237, 267);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 30;
            label4.Text = "Contact No.: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(263, 225);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 29;
            label3.Text = "Address:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(249, 183);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 28;
            label2.Text = "Full Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(260, 145);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 27;
            label1.Text = "Guest ID:";
            // 
            // btnReservationHistory
            // 
            btnReservationHistory.Location = new Point(29, 347);
            btnReservationHistory.Name = "btnReservationHistory";
            btnReservationHistory.Size = new Size(171, 70);
            btnReservationHistory.TabIndex = 40;
            btnReservationHistory.Text = "Reservation History";
            btnReservationHistory.UseVisualStyleBackColor = true;
            btnReservationHistory.Click += btnReservationHistory_Click;
            // 
            // btnRoomsType
            // 
            btnRoomsType.Location = new Point(29, 237);
            btnRoomsType.Name = "btnRoomsType";
            btnRoomsType.Size = new Size(171, 70);
            btnRoomsType.TabIndex = 39;
            btnRoomsType.Text = "See Rooms";
            btnRoomsType.UseVisualStyleBackColor = true;
            btnRoomsType.Click += btnRoomsType_Click;
            // 
            // btnGuestInfo
            // 
            btnGuestInfo.Location = new Point(29, 120);
            btnGuestInfo.Name = "btnGuestInfo";
            btnGuestInfo.Size = new Size(171, 77);
            btnGuestInfo.TabIndex = 38;
            btnGuestInfo.Text = "Check Guests";
            btnGuestInfo.UseVisualStyleBackColor = true;
            btnGuestInfo.Click += btnGuestInfo_Click;
            // 
            // dgvGuests
            // 
            dgvGuests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGuests.Columns.AddRange(new DataGridViewColumn[] { GuestID, FullName, Address, Contact });
            dgvGuests.Location = new Point(260, 300);
            dgvGuests.Name = "dgvGuests";
            dgvGuests.RowHeadersWidth = 51;
            dgvGuests.Size = new Size(549, 218);
            dgvGuests.TabIndex = 41;
            // 
            // GuestID
            // 
            GuestID.HeaderText = "Guest ID";
            GuestID.MinimumWidth = 6;
            GuestID.Name = "GuestID";
            GuestID.Width = 125;
            // 
            // FullName
            // 
            FullName.HeaderText = "Full Name";
            FullName.MinimumWidth = 6;
            FullName.Name = "FullName";
            FullName.Width = 125;
            // 
            // Address
            // 
            Address.HeaderText = "Address";
            Address.MinimumWidth = 6;
            Address.Name = "Address";
            Address.Width = 125;
            // 
            // Contact
            // 
            Contact.HeaderText = "Contact No";
            Contact.MinimumWidth = 6;
            Contact.Name = "Contact";
            Contact.Width = 125;
            // 
            // FormGuests
            // 
            ClientSize = new Size(977, 523);
            Controls.Add(dgvGuests);
            Controls.Add(btnReservationHistory);
            Controls.Add(btnRoomsType);
            Controls.Add(btnGuestInfo);
            Controls.Add(label5);
            Controls.Add(btnClear);
            Controls.Add(btnAdd);
            Controls.Add(txtContact);
            Controls.Add(txtAddress);
            Controls.Add(txtFullName);
            Controls.Add(txtGuestID);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormGuests";
            Load += FormGuests_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private void btnReservationHistory_Click(object sender, EventArgs e)
        {
            Reservation res = new Reservation();
            res.Show();
            this.Hide();
        }

        private void FormGuests_Load_1(object sender, EventArgs e)
        {

        }

        private Label label5;
        private Button btnClear;
        private Button btnAdd;
        private TextBox txtContact;
        private TextBox txtAddress;
        private TextBox txtFullName;
        private TextBox txtGuestID;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnReservationHistory;
        private Button btnRoomsType;
        private Button btnGuestInfo;
        private DataGridView dgvGuests;
        private DataGridViewTextBoxColumn GuestID;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Address;
        private DataGridViewTextBoxColumn Contact;
    }
}
    