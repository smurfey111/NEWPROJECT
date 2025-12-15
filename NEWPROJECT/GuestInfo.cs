using System;
using System.Windows.Forms;

namespace NEWPROJECT
{
    public partial class GuestInfo : Form
    {
        public GuestInfo()
        {
            InitializeComponent();
        }


        private void GuestInfo_Load(object sender, EventArgs e)
        {

            dgvGuests.Rows.Clear();


            foreach (var guest in DataStore.Guests)
            {
                dgvGuests.Rows.Add(guest.GuestId, guest.FullName, guest.Address, guest.ContactNo);
            }
        }


        private void btnGuestInfo_Click(object sender, EventArgs e) { }
        private void btnRoomsType_Click(object sender, EventArgs e)
        {
            new RoomsType().Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Form1().Show(); 
            this.Hide();       
        }


        private void InitializeComponent()
        {
            btnBack = new Button();
            btnReservationHistory = new Button();
            btnRoomsType = new Button();
            btnGuests = new Button();
            dgvGuests = new DataGridView();
            GuestID = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            Contact = new DataGridViewTextBoxColumn();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Location = new Point(548, 449);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(169, 50);
            btnBack.TabIndex = 43;
            btnBack.Text = "Back to Homepage";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnReservationHistory
            // 
            btnReservationHistory.Location = new Point(115, 351);
            btnReservationHistory.Name = "btnReservationHistory";
            btnReservationHistory.Size = new Size(169, 82);
            btnReservationHistory.TabIndex = 37;
            btnReservationHistory.Text = "Reservation History";
            btnReservationHistory.UseVisualStyleBackColor = true;
            btnReservationHistory.Click += btnReservationHistory_Click;
            // 
            // btnRoomsType
            // 
            btnRoomsType.Location = new Point(115, 218);
            btnRoomsType.Name = "btnRoomsType";
            btnRoomsType.Size = new Size(169, 82);
            btnRoomsType.TabIndex = 36;
            btnRoomsType.Text = "See Room";
            btnRoomsType.UseVisualStyleBackColor = true;
            btnRoomsType.Click += btnRoomsType_Click;
            // 
            // btnGuests
            // 
            btnGuests.Location = new Point(115, 81);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(169, 82);
            btnGuests.TabIndex = 35;
            btnGuests.Text = "Guest Infos";
            btnGuests.UseVisualStyleBackColor = true;
            btnGuests.Click += btnGuestInfo_Click;
            // 
            // dgvGuests
            // 
            dgvGuests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGuests.Columns.AddRange(new DataGridViewColumn[] { GuestID, FullName, Address, Contact });
            dgvGuests.Location = new Point(350, 81);
            dgvGuests.Name = "dgvGuests";
            dgvGuests.RowHeadersWidth = 51;
            dgvGuests.Size = new Size(549, 352);
            dgvGuests.TabIndex = 42;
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F);
            label5.Location = new Point(520, 9);
            label5.Name = "label5";
            label5.Size = new Size(223, 54);
            label5.TabIndex = 45;
            label5.Text = "Guests Info";
            // 
            // GuestInfo
            // 
            ClientSize = new Size(979, 511);
            Controls.Add(label5);
            Controls.Add(btnBack);
            Controls.Add(dgvGuests);
            Controls.Add(btnReservationHistory);
            Controls.Add(btnRoomsType);
            Controls.Add(btnGuests);
            Name = "GuestInfo";
            Load += GuestInfo_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnReservationHistory_Click(object sender, EventArgs e)
        {
            new ReservationHistory().Show();
            this.Hide();
        }

        private Button btnReservationHistory;
        private Button btnRoomsType;
        private DataGridView dgvGuests;
        private DataGridViewTextBoxColumn GuestID;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Address;
        private DataGridViewTextBoxColumn Contact;
        private Button btnGuests;
        private Label label5;
        private Button btnBack;

    }
}
                                                