using System;
using System.Windows.Forms;

namespace NEWPROJECT
{
    public partial class Reservation : Form
    {
        public Reservation()
        {
            InitializeComponent();
        }

        private void Reservation_Load(object sender, EventArgs e)
        {

            dtCheckIn.Value = DateTime.Today;
            dtCheckOut.Value = DateTime.Today.AddDays(1);
        }

      
        private void btnAdd_Click(object sender, EventArgs e)
        {
       
            if (string.IsNullOrWhiteSpace(txtGuest.Text) || string.IsNullOrWhiteSpace(txtRoom.Text))
            {
                MessageBox.Show("Please enter guest and room.");
                return;
            }

            if (dtCheckOut.Value <= dtCheckIn.Value)
            {
                MessageBox.Show("Check-out date must be after check-in date.");
                return;
            }

         
            DataStore.Reservations.Add(new ReservationData
            {
                Guest = txtGuest.Text,
                Room = txtRoom.Text,
                CheckIn = dtCheckIn.Value,
                CheckOut = dtCheckOut.Value
            });

        

         
            MessageBox.Show(
                $"Reservation Added!\n\n" +
                $"Guest: {txtGuest.Text}\n" +
                $"Room: {txtRoom.Text}\n" +
                $"Check-in: {dtCheckIn.Value:d}\n" +
                $"Check-out: {dtCheckOut.Value:d}",
                "Success"
            );

        
            ClearFields();
        }
    

        private void ClearFields()
        {
            txtGuest.Clear();
            txtRoom.Clear();
            dtCheckIn.Value = DateTime.Today;
            dtCheckOut.Value = DateTime.Today.AddDays(1);
            txtGuest.Focus();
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
            label4 = new Label();
            label3 = new Label();
            dtCheckOut = new DateTimePicker();
            dtCheckIn = new DateTimePicker();
            label5 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtRoom = new TextBox();
            txtGuest = new TextBox();
            btnAdd = new Button();
            btnReservationHistory = new Button();
            btnRoomsType = new Button();
            btnGuestInfo = new Button();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(299, 371);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 11;
            label4.Text = "Check-out";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(299, 306);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 10;
            label3.Text = "Check-in";
            // 
            // dtCheckOut
            // 
            dtCheckOut.Location = new Point(384, 366);
            dtCheckOut.Name = "dtCheckOut";
            dtCheckOut.Size = new Size(250, 27);
            dtCheckOut.TabIndex = 9;
            // 
            // dtCheckIn
            // 
            dtCheckIn.Location = new Point(384, 299);
            dtCheckIn.Name = "dtCheckIn";
            dtCheckIn.Size = new Size(250, 27);
            dtCheckIn.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F);
            label5.Location = new Point(230, 36);
            label5.Name = "label5";
            label5.Size = new Size(475, 54);
            label5.TabIndex = 16;
            label5.Text = "Reservation Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(329, 238);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 15;
            label2.Text = "Room";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(329, 166);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 14;
            label1.Text = "Guest";
            // 
            // txtRoom
            // 
            txtRoom.Location = new Point(384, 238);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(250, 27);
            txtRoom.TabIndex = 13;
            // 
            // txtGuest
            // 
            txtGuest.Location = new Point(381, 166);
            txtGuest.Name = "txtGuest";
            txtGuest.Size = new Size(253, 27);
            txtGuest.TabIndex = 12;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(686, 299);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(206, 94);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Add Reservation";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnReservationHistory
            // 
            btnReservationHistory.Location = new Point(61, 366);
            btnReservationHistory.Name = "btnReservationHistory";
            btnReservationHistory.Size = new Size(171, 70);
            btnReservationHistory.TabIndex = 43;
            btnReservationHistory.Text = "Reservation History";
            btnReservationHistory.UseVisualStyleBackColor = true;
            btnReservationHistory.Click += btnReservationHistory_Click;
            // 
            // btnRoomsType
            // 
            btnRoomsType.Location = new Point(61, 256);
            btnRoomsType.Name = "btnRoomsType";
            btnRoomsType.Size = new Size(171, 70);
            btnRoomsType.TabIndex = 42;
            btnRoomsType.Text = "See Rooms";
            btnRoomsType.UseVisualStyleBackColor = true;
            btnRoomsType.Click += btnRoomsType_Click;
            // 
            // btnGuestInfo
            // 
            btnGuestInfo.Location = new Point(61, 139);
            btnGuestInfo.Name = "btnGuestInfo";
            btnGuestInfo.Size = new Size(171, 77);
            btnGuestInfo.TabIndex = 41;
            btnGuestInfo.Text = "Guest Infos";
            btnGuestInfo.UseVisualStyleBackColor = true;
            btnGuestInfo.Click += btnGuestInfo_Click;
            // 
            // Reservation
            // 
            ClientSize = new Size(943, 550);
            Controls.Add(btnReservationHistory);
            Controls.Add(btnRoomsType);
            Controls.Add(btnGuestInfo);
            Controls.Add(btnAdd);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtRoom);
            Controls.Add(txtGuest);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtCheckOut);
            Controls.Add(dtCheckIn);
            Name = "Reservation";
            Load += Reservation_Load_1;
            ResumeLayout(false);
            PerformLayout();

        }

        private void btnReservationHistory_Click(object sender, EventArgs e)
        {
            ReservationHistory rh = new ReservationHistory();
            rh.Show();
            this.Hide();
        }

        private void Reservation_Load_1(object sender, EventArgs e)
        {

        }
        private Label label4;
        private Label label3;
        private DateTimePicker dtCheckOut;
        private DateTimePicker dtCheckIn;
        private Label label5;
        private Label label2;
        private Label label1;
        private TextBox txtRoom;
        private TextBox txtGuest;
        private Button btnReservationHistory;
        private Button btnRoomsType;
        private Button btnGuestInfo;
        private Button btnAdd;
    }
}
                                                                    