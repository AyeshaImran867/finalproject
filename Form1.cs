

namespace finalproject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)

        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Simple hardcoded login
            if (username == "admin" && password == "123")
            {
                MessageBox.Show("Login Successful!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open Library Form
                LibraryManagement lf = new LibraryManagement();
                lf.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

