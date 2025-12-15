namespace NEWPROJECT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

 
        private void btnGuests_Click(object sender, EventArgs e)
        {
            FormGuests fg = new FormGuests();
            fg.Show();
            this.Hide();
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            Rooms r = new Rooms();
            r.Show();
            this.Hide();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            Reservation res = new Reservation();
            res.Show();
            this.Hide();
        }


        private void btnGuestInfo_Click(object sender, EventArgs e)
        {
            GuestInfo gi = new GuestInfo();
            gi.Show();
            this.Hide();
        }

        private void btnRoomsType_Click(object sender, EventArgs e)
        {
            RoomsType rt = new RoomsType();
            rt.Show();
            this.Hide();
        }

        private void btnReservationHistory_Click(object sender, EventArgs e)
        {
            ReservationHistory rh = new ReservationHistory();
            rh.Show();
            this.Hide();
        }
    }
}
