using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace kodZavsrnaaplikacija
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

          private void btnSave_Click(object sender, EventArgs e)
            {
                Person p = new Person
                {
                    Name = txtName.Text,
                    Surname = txtSurname.Text,
                    Email = txtEmail.Text,
                    OIB = txtOIB.Text
                };

                FileHelper.Save(p);

            LoadData();

                MessageBox.Show("Spremljeno!");
            }

        private void dataGrindVieW1(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void LoadData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = FileHelper.Load();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string oib = dataGridView1.CurrentRow.Cells["OIB"].Value.ToString();

                FileHelper.Delete(oib);

                LoadData();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var data = FileHelper.Load();

            File.WriteAllLines("export.csv", data.Select(p => p.ToString()));

            MessageBox.Show("Exportano!");
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (File.Exists("export.csv"))
            {
                var lines = File.ReadAllLines("export.csv");
                File.AppendAllLines("data.csv", lines);

                LoadData();
            }
        }

        private void btnOpenForm2_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }

        private void btnOpenForm3_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.Show();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
          
        }
    }
        }
    

