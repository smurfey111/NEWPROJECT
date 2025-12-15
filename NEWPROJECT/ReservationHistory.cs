using System;
using System.Windows.Forms;

namespace NEWPROJECT
{
    public partial class ReservationHistory : Form
    {
        public ReservationHistory()
        {
            InitializeComponent();
        }

       
        private void ReservationHistory_Load(object sender, EventArgs e)
        {

            dgvReservations.Rows.Clear();

            foreach (var res in DataStore.Reservations)
            {
                dgvReservations.Rows.Add(res.Guest, res.Room, res.CheckIn.ToShortDateString(), res.CheckOut.ToShortDateString());
            }
        }

  
        private void btnGuestInfo_Click(object sender, EventArgs e)
        {
            new GuestInfo().Show();
            this.Hide();
        }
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
            dgvReservations = new DataGridView();
            GuestID = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            Contact = new DataGridViewTextBoxColumn();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Location = new Point(545, 456);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(169, 50);
            btnBack.TabIndex = 43;
            btnBack.Text = "Back to Homepage";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnReservationHistory
            // 
            btnReservationHistory.Location = new Point(97, 350);
            btnReservationHistory.Name = "btnReservationHistory";
            btnReservationHistory.Size = new Size(169, 82);
            btnReservationHistory.TabIndex = 40;
            btnReservationHistory.Text = "Reservation History";
            btnReservationHistory.UseVisualStyleBackColor = true;
            btnReservationHistory.Click += btnReservationHistory_Click;
            // 
            // btnRoomsType
            // 
            btnRoomsType.Location = new Point(97, 217);
            btnRoomsType.Name = "btnRoomsType";
            btnRoomsType.Size = new Size(169, 82);
            btnRoomsType.TabIndex = 39;
            btnRoomsType.Text = "See Rooms";
            btnRoomsType.UseVisualStyleBackColor = true;
            btnRoomsType.Click += btnRoomsType_Click;
            // 
            // btnGuests
            // 
            btnGuests.Location = new Point(97, 80);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(169, 82);
            btnGuests.TabIndex = 38;
            btnGuests.Text = "Guest Infos";
            btnGuests.UseVisualStyleBackColor = true;
            btnGuests.Click += btnGuestInfo_Click;
            // 
            // dgvReservations
            // 
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservations.Columns.AddRange(new DataGridViewColumn[] { GuestID, FullName, Address, Contact });
            dgvReservations.Location = new Point(342, 80);
            dgvReservations.Name = "dgvReservations";
            dgvReservations.RowHeadersWidth = 51;
            dgvReservations.Size = new Size(549, 352);
            dgvReservations.TabIndex = 42;
            // 
            // GuestID
            // 
            GuestID.HeaderText = "Guest";
            GuestID.MinimumWidth = 6;
            GuestID.Name = "GuestID";
            GuestID.Width = 125;
            // 
            // FullName
            // 
            FullName.HeaderText = "Room";
            FullName.MinimumWidth = 6;
            FullName.Name = "FullName";
            FullName.Width = 125;
            // 
            // Address
            // 
            Address.HeaderText = "Check-In";
            Address.MinimumWidth = 6;
            Address.Name = "Address";
            Address.Width = 125;
            // 
            // Contact
            // 
            Contact.HeaderText = "Check-out";
            Contact.MinimumWidth = 6;
            Contact.Name = "Contact";
            Contact.Width = 125;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F);
            label5.Location = new Point(450, 9);
            label5.Name = "label5";
            label5.Size = new Size(364, 54);
            label5.TabIndex = 44;
            label5.Text = "Reservation History";
            // 
            // ReservationHistory
            // 
            ClientSize = new Size(1000, 505);
            Controls.Add(label5);
            Controls.Add(btnBack);
            Controls.Add(dgvReservations);
            Controls.Add(btnReservationHistory);
            Controls.Add(btnRoomsType);
            Controls.Add(btnGuests);
            Name = "ReservationHistory";
            Load += ReservationHistory_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnReservationHistory_Click(object sender, EventArgs e) { }

        private Button btnReservationHistory;
        private Button btnRoomsType;
        private DataGridView dgvReservations;
        private DataGridViewTextBoxColumn GuestID;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Address;
        private DataGridViewTextBoxColumn Contact;
        private Button btnGuests;
        private Label label5;
        private Button btnBack;
    
    }
}
