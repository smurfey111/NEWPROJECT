using System;
using System.Windows.Forms;

namespace NEWPROJECT
{
    public partial class RoomsType : Form
    {
        public RoomsType()
        {
            InitializeComponent();
        }

   
        private void RoomsType_Load(object sender, EventArgs e)
        {
      
            dgvRooms.Rows.Clear();

     
            foreach (var room in DataStore.Rooms)
            {
                dgvRooms.Rows.Add(room.Number, room.Type, room.Rate.ToString("F2"), room.Status);
            }
        }

    
        private void btnGuestInfo_Click(object sender, EventArgs e)
        {
            new GuestInfo().Show();
            this.Hide();
        }
        private void btnRoomsType_Click(object sender, EventArgs e) { }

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
            dgvRooms = new DataGridView();
            Number = new DataGridViewTextBoxColumn();
            Type = new DataGridViewTextBoxColumn();
            Rate = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Location = new Point(605, 501);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(169, 50);
            btnBack.TabIndex = 46;
            btnBack.Text = "Back to Homepage";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnReservationHistory
            // 
            btnReservationHistory.Location = new Point(115, 365);
            btnReservationHistory.Name = "btnReservationHistory";
            btnReservationHistory.Size = new Size(169, 82);
            btnReservationHistory.TabIndex = 44;
            btnReservationHistory.Text = "Reservation History";
            btnReservationHistory.UseVisualStyleBackColor = true;
            btnReservationHistory.Click += btnReservationHistory_Click;
            // 
            // btnRoomsType
            // 
            btnRoomsType.Location = new Point(115, 232);
            btnRoomsType.Name = "btnRoomsType";
            btnRoomsType.Size = new Size(169, 82);
            btnRoomsType.TabIndex = 43;
            btnRoomsType.Text = "See Rooms";
            btnRoomsType.UseVisualStyleBackColor = true;
            btnRoomsType.Click += btnRoomsType_Click;
            // 
            // btnGuests
            // 
            btnGuests.Location = new Point(115, 95);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(169, 82);
            btnGuests.TabIndex = 42;
            btnGuests.Text = "Guest Infos";
            btnGuests.UseVisualStyleBackColor = true;
            btnGuests.Click += btnGuestInfo_Click;
            // 
            // dgvRooms
            // 
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Columns.AddRange(new DataGridViewColumn[] { Number, Type, Rate, Status });
            dgvRooms.Location = new Point(386, 95);
            dgvRooms.Name = "dgvRooms";
            dgvRooms.RowHeadersWidth = 51;
            dgvRooms.Size = new Size(581, 400);
            dgvRooms.TabIndex = 45;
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F);
            label5.Location = new Point(525, 20);
            label5.Name = "label5";
            label5.Size = new Size(301, 54);
            label5.TabIndex = 47;
            label5.Text = "Types of Rooms";
            // 
            // RoomsType
            // 
            ClientSize = new Size(1025, 550);
            Controls.Add(label5);
            Controls.Add(btnBack);
            Controls.Add(dgvRooms);
            Controls.Add(btnReservationHistory);
            Controls.Add(btnRoomsType);
            Controls.Add(btnGuests);
            Name = "RoomsType";
            Load += RoomsType_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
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
        private DataGridView dgvRooms;
        private DataGridViewTextBoxColumn Number;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Rate;
        private DataGridViewTextBoxColumn Status;
        private Button btnGuests;
        private Label label5;
        private Button btnBack;

    }
}
