namespace PersonName
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PersonName p = new PersonName(textBox1.Text);
            textBox2.Text = p.title;
            textBox3.Text = p.firstName;
            textBox4.Text = p.lastName;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "นายภูริณัฐ สมศรี";
        }
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = "นางสาวสมหญิง ณ อยุธยา";
        }
        private void button4_Click_1(object sender, EventArgs e)
        {
            textBox1.Text = "นางสมหมาย หมายสม";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "ผศ.ดร.สมศักศรีดิ์ สมยานาม";

        }
    }
}
