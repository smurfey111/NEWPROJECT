using System;
using System.Windows.Forms;

namespace NEWPROJECT    
{
    public partial class Rooms : Form
    {
        public Rooms()
        {
            InitializeComponent();
        }

        private void Rooms_Load(object sender, EventArgs e)
        {
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

   
        private void btnAddRoom_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text) ||
                string.IsNullOrWhiteSpace(txtRoomType.Text) ||
                string.IsNullOrWhiteSpace(txtRate.Text) ||
                string.IsNullOrWhiteSpace(txtStatus.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

          
            if (!decimal.TryParse(txtRate.Text, out decimal rate))
            {
                MessageBox.Show("Rate must be a valid number.");
                return;
            }

           
            DataStore.Rooms.Add(new Room
            {
                Number = txtRoomNumber.Text,
                Type = txtRoomType.Text,
                Rate = rate,
                Status = txtStatus.Text
            });

          
            dgvRooms.Rows.Add(
                txtRoomNumber.Text,
                txtRoomType.Text,
                rate.ToString("F2"),
                txtStatus.Text
            );

            
            ClearFields();
        }
    

        private void ClearFields()
        {
            txtRoomNumber.Clear();
            txtRoomType.Clear();
            txtRate.Clear();
            txtStatus.Clear();
            txtRoomNumber.Focus();
        }

   
        private void btnGuestInfo_Click(object sender, EventArgs e)
        {
            FormGuests fg = new FormGuests();
            fg.Show();
            this.Hide();
        }

        private void btnRoomsType_Click(object sender, EventArgs e)
        {
            RoomsType rt = new RoomsType();
            rt.Show();
            this.Hide();
        }

        private void InitializeComponent()
        {
            txtStatus = new TextBox();
            txtRate = new TextBox();
            txtRoomType = new TextBox();
            txtRoomNumber = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label5 = new Label();
            btnReservationHistory = new Button();
            btnRoomsType = new Button();
            btnGuestInfo = new Button();
            label1 = new Label();
            btnAddRoom = new Button();
            dgvRooms = new DataGridView();
            Number = new DataGridViewTextBoxColumn();
            Type = new DataGridViewTextBoxColumn();
            Rate = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            SuspendLayout();
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(397, 223);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(299, 27);
            txtStatus.TabIndex = 42;
            // 
            // txtRate
            // 
            txtRate.Location = new Point(397, 181);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(299, 27);
            txtRate.TabIndex = 41;
            // 
            // txtRoomType
            // 
            txtRoomType.Location = new Point(397, 139);
            txtRoomType.Name = "txtRoomType";
            txtRoomType.Size = new Size(299, 27);
            txtRoomType.TabIndex = 40;
            // 
            // txtRoomNumber
            // 
            txtRoomNumber.Location = new Point(397, 101);
            txtRoomNumber.Name = "txtRoomNumber";
            txtRoomNumber.Size = new Size(299, 27);
            txtRoomNumber.TabIndex = 39;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(330, 226);
            label4.Name = "label4";
            label4.Size = new Size(56, 20);
            label4.TabIndex = 38;
            label4.Text = "Status: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(344, 184);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 37;
            label3.Text = "Rate:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(343, 146);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 36;
            label2.Text = "Type:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(320, 103);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 35;
            label5.Text = "Number:";
            // 
            // btnReservationHistory
            // 
            btnReservationHistory.Location = new Point(44, 342);
            btnReservationHistory.Name = "btnReservationHistory";
            btnReservationHistory.Size = new Size(169, 82);
            btnReservationHistory.TabIndex = 34;
            btnReservationHistory.Text = "Reservation History";
            btnReservationHistory.UseVisualStyleBackColor = true;
            btnReservationHistory.Click += btnReservationHistory_Click;
            // 
            // btnRoomsType
            // 
            btnRoomsType.Location = new Point(44, 209);
            btnRoomsType.Name = "btnRoomsType";
            btnRoomsType.Size = new Size(169, 82);
            btnRoomsType.TabIndex = 33;
            btnRoomsType.Text = "See Rooms";
            btnRoomsType.UseVisualStyleBackColor = true;
            btnRoomsType.Click += btnRoomsType_Click;
            // 
            // btnGuestInfo
            // 
            btnGuestInfo.Location = new Point(44, 72);
            btnGuestInfo.Name = "btnGuestInfo";
            btnGuestInfo.Size = new Size(169, 82);
            btnGuestInfo.TabIndex = 32;
            btnGuestInfo.Text = "Guest Infos";
            btnGuestInfo.UseVisualStyleBackColor = true;
            btnGuestInfo.Click += btnGuestInfo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F);
            label1.Location = new Point(299, 14);
            label1.Name = "label1";
            label1.Size = new Size(373, 54);
            label1.TabIndex = 31;
            label1.Text = "Room Management";
            // 
            // btnAddRoom
            // 
            btnAddRoom.Location = new Point(754, 139);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(198, 83);
            btnAddRoom.TabIndex = 30;
            btnAddRoom.Text = "Add Room";
            btnAddRoom.UseVisualStyleBackColor = true;
            btnAddRoom.Click += btnAddRoom_Click;
            // 
            // dgvRooms
            // 
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Columns.AddRange(new DataGridViewColumn[] { Number, Type, Rate, Status });
            dgvRooms.Location = new Point(320, 293);
            dgvRooms.Name = "dgvRooms";
            dgvRooms.RowHeadersWidth = 51;
            dgvRooms.Size = new Size(549, 218);
            dgvRooms.TabIndex = 43;
            // 
            // Number
            // 
            Number.HeaderText = "Number";
            Number.MinimumWidth = 6;
            Number.Name = "Number";
            Number.Width = 125;
            // 
            // Type
            // 
            Type.HeaderText = "Type";
            Type.MinimumWidth = 6;
            Type.Name = "Type";
            Type.Width = 125;
            // 
            // Rate
            // 
            Rate.HeaderText = "Rate";
            Rate.MinimumWidth = 6;
            Rate.Name = "Rate";
            Rate.Width = 125;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 125;
            // 
            // Rooms
            // 
            ClientSize = new Size(997, 523);
            Controls.Add(dgvRooms);
            Controls.Add(txtStatus);
            Controls.Add(txtRate);
            Controls.Add(txtRoomType);
            Controls.Add(txtRoomNumber);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label5);
            Controls.Add(btnReservationHistory);
            Controls.Add(btnRoomsType);
            Controls.Add(btnGuestInfo);
            Controls.Add(label1);
            Controls.Add(btnAddRoom);
            Name = "Rooms";
            Load += Rooms_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private void btnReservationHistory_Click(object sender, EventArgs e)
        {
            ReservationHistory rh = new ReservationHistory();
            rh.Show();
            this.Hide();
        }

        private void Rooms_Load_1(object sender, EventArgs e)
        {
                
        }
        private TextBox txtStatus;
        private TextBox txtRate;
        private TextBox txtRoomType;
        private TextBox txtRoomNumber;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label5;
        private Button btnReservationHistory;
        private Button btnRoomsType;
        private Button btnGuestInfo;
        private Label label1;
        private DataGridView dgvRooms;
        private DataGridViewTextBoxColumn Number;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Rate;
        private DataGridViewTextBoxColumn Status;
        private Button btnAddRoom;
    }
}
    