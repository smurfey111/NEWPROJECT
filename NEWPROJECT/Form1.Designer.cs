namespace NEWPROJECT
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnReservationHistory = new Button();
            btnRoomsType = new Button();
            btnGuestInfo = new Button();
            btnReservation = new Button();
            btnRooms = new Button();
            btnGuests = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F);
            label1.Location = new Point(88, 32);
            label1.Name = "label1";
            label1.Size = new Size(803, 54);
            label1.TabIndex = 13;
            label1.Text = "Welcome to Hotel Reservation Management";
            // 
            // btnReservationHistory
            // 
            btnReservationHistory.Location = new Point(174, 349);
            btnReservationHistory.Name = "btnReservationHistory";
            btnReservationHistory.Size = new Size(204, 71);
            btnReservationHistory.TabIndex = 12;
            btnReservationHistory.Text = "Reservation History";
            btnReservationHistory.UseVisualStyleBackColor = true;
            btnReservationHistory.Click += btnReservationHistory_Click;
            // 
            // btnRoomsType
            // 
            btnRoomsType.Location = new Point(174, 230);
            btnRoomsType.Name = "btnRoomsType";
            btnRoomsType.Size = new Size(204, 71);
            btnRoomsType.TabIndex = 11;
            btnRoomsType.Text = "See Rooms";
            btnRoomsType.UseVisualStyleBackColor = true;
            btnRoomsType.Click += btnRoomsType_Click;
            // 
            // btnGuestInfo
            // 
            btnGuestInfo.Location = new Point(174, 108);
            btnGuestInfo.Name = "btnGuestInfo";
            btnGuestInfo.Size = new Size(204, 71);
            btnGuestInfo.TabIndex = 10;
            btnGuestInfo.Text = " Check Guests";
            btnGuestInfo.UseVisualStyleBackColor = true;
            btnGuestInfo.Click += btnGuestInfo_Click;
            // 
            // btnReservation
            // 
            btnReservation.Location = new Point(525, 337);
            btnReservation.Name = "btnReservation";
            btnReservation.Size = new Size(265, 48);
            btnReservation.TabIndex = 9;
            btnReservation.Text = "Reservation Management";
            btnReservation.UseVisualStyleBackColor = true;
            btnReservation.Click += btnReservation_Click;
            // 
            // btnRooms
            // 
            btnRooms.Location = new Point(525, 242);
            btnRooms.Name = "btnRooms";
            btnRooms.Size = new Size(265, 47);
            btnRooms.TabIndex = 8;
            btnRooms.Text = "Room Management";
            btnRooms.UseVisualStyleBackColor = true;
            btnRooms.Click += btnRooms_Click;
            // 
            // btnGuests
            // 
            btnGuests.Location = new Point(525, 150);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(265, 47);
            btnGuests.TabIndex = 7;
            btnGuests.Text = "Guest Management";
            btnGuests.UseVisualStyleBackColor = true;
            btnGuests.Click += btnGuests_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(968, 509);
            Controls.Add(label1);
            Controls.Add(btnReservationHistory);
            Controls.Add(btnRoomsType);
            Controls.Add(btnGuestInfo);
            Controls.Add(btnReservation);
            Controls.Add(btnRooms);
            Controls.Add(btnGuests);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnReservationHistory;
        private Button btnRoomsType;
        private Button btnGuestInfo;
        private Button btnReservation;
        private Button btnRooms;
        private Button btnGuests;
    }
}
