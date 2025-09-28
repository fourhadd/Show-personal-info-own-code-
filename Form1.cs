namespace lesson1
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

        private void button1_Click(object sender, EventArgs e)
        {
            string output = "";

            output += "Ad: " + ad.Text + "\n";
            output += "Soyad: " + soyad.Text + "\n";
            output += "Yaş: " + yas.Text + "\n";
            if (kisi.Checked)
                output += "Cinsi: Kişi" + "\n";
            if (qadin.Checked)
                output += "Cinsi: Qadin" + "\n";
            output += "Hobbi: ";
            if (futbol.Checked)
                output += "Futbol " ;
            if (musiqi.Checked)
                output += "Musiqi " ;
            if (reading.Checked)
                output += "Kitab oxumaq";
            output += "\n";
            output +="Şəhər: " + seher.SelectedItem.ToString() + "\n";
            output += "Ixtisas: " + ixtisas.SelectedItem.ToString() + "\n";


            MessageBox.Show(output);

        }
    }
}
