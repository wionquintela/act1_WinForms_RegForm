namespace act1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int birthYear = int.Parse(birthYearTextbox.Text);
            String password = passwordTextbox.Text;
            String confirmPassword = confirmPasswordTextbox.Text;
            String groupCode = groupCodeTextbox.Text;
            String inviteCode = inviteCodeTextbox.Text;

            if(birthYear > 2025 || birthYear < 1900)
            {
                ageLbl.Text = "Invalid year.";
            }
            else
            {
                int age = 2025 - birthYear;
                ageLbl.Text = "Age: " + age;
            }

            if (password == confirmPassword)
            {
                passwordLbl.Text = "Password matched";
            }
            else
            {
                passwordLbl.Text = "Passwords do not match.";
            }

            if (groupCode == "UCC2025")
            {
                codeLbl.Text = "Codes are valid.";
            }
            else
            {
                codeLbl.Text = "Invalid codes.";
            }

            if (inviteCode == "PROMO1225" || inviteCode == "PROMO2025")
            {
                codeLbl.Text = "ACCEPTED";
            }
            else
            {
                codeLbl.Text = "Invalid codes.";
            }
        }
    }
}
