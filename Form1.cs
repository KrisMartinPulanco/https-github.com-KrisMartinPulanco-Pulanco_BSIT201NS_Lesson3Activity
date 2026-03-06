namespace pulanco_lesson3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("BS Information Technology");
            comboBox1.Items.Add("BS Computer Engineering");
            comboBox1.Items.Add("BS Electrical Engineering");
            comboBox1.Items.Add("BS Computer Science");
            comboBox1.Items.Add("BS Mechanical Engineering");
            comboBox1.Items.Add("BS Industrial Engineering");
        }

        private void Computefee_Click(object sender, EventArgs e)
        {
            // Assuming textBox1 through textBox7 are the credit units for each course
            int total = int.Parse(textBox1.Text) + int.Parse(textBox2.Text) + int.Parse(textBox3.Text);
            // Add more boxes as needed
            textBox8.Text = total.ToString();
        }

        private void Clearschedule_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }

        private void Clearstudent_Click(object sender, EventArgs e)
        {
            textBox9.Clear();  // Student Name
            textBox10.Clear(); // Student No
            comboBox1.SelectedIndex = -1; // Resets Program dropdown
            dateTimePicker1.Value = DateTime.Now; // Resets Date
        }
    }
}
