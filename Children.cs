using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
namespace project
{
    public partial class Children : Form
    {
      //  private string connctionString = ConfigurationManager.ConnectionStrings["project"].ConnectionString;
        private string connectionString = @"Data Source=ASUS\SQLEXPRESS;Initial Catalog=Project;Integrated Security=True";
        public Children()
        {
            InitializeComponent();
        }

        private void but_Upload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files |*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation  = ofd.FileName;
            }
        }

        private void but_Save_Click(object sender, EventArgs e)
        {
            try
            {
                using(SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO T_Children 
                                        (F_name ,L_name ,Age ,Gender ,HealthCondition,Photo ,Reason )
                                          VALUES
                                            (@F_name, @L_name, @Age, @Gender, @HealthCondition, @Photo, @Reason )";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@F_name", txt_Fname.Text);
                        command.Parameters.AddWithValue("@L_name", txt_Lname.Text);
                        command.Parameters.AddWithValue("@Age", Convert.ToInt32( txt_Age.Text));
                        command.Parameters.AddWithValue("@Gender", comboBox1.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@HealthCondition", txt_Health.Text);
                        command.Parameters.AddWithValue("@Reason", txt_Reason.Text);
                        if (pictureBox1.ImageLocation != null)
                        {
                            byte[] photoBytes = File.ReadAllBytes(pictureBox1.ImageLocation);
                            command.Parameters.AddWithValue("@Photo", photoBytes);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@Photo", DBNull.Value);
                        }
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Done!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }

        private void Children_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Male");
            comboBox1.Items.Add("Female");

        }
    }
}
