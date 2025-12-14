namespace Act1kaycee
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

        private void processButton_Click(object sender, EventArgs e)
        {
            labelAge.Text = "";
            labelPass.Text = "";
            labelCodes.Text = "";

            int yearBirth = int.Parse(yearBirth.Text);
            int age = 2025 - yearBirth;

            if (yearBirth > 2025 || yearBirth < 1900)
            {
                labelAge.Text = "Invalid Birth Year!";
            }

            else
            {
                labelAge.Text = "Age = " + age;
            }


            if (passText.Text != passConfirm.Text)
            {
                labelPass.Text = "DENIED!";
            }

            else
            {
                labelPass.Text = "ACCEPTED!";
            }


            if (groupCode.Text == "UCC2025" && inviteCode.Text == "INVITE2025")
            {
                labelCodes.Text = "ACCEPTED!";
            }
            else
            {
                labelCodes.Text = "DENIED!";
            }
        }

        private void nameText(object sender, EventArgs e)
        {

        }

        private void yearBirth(object sender, EventArgs e)
        {

        }

        private void passText(object sender, EventArgs e)
        {

        }

        private void passConfirm(object sender, EventArgs e)
        {

        }

        private void groupCode(object sender, EventArgs e)
        {

        }

        private void inviteCode(object sender, EventArgs e)
        {

        }

        private void labelAge(object sender, EventArgs e)
        {

        }

        private void labelPass(object sender, EventArgs e)
        {

        }

        private void labelCodes(object sender, EventArgs e)
        {

        }
    }
}
