using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace app10
{
    public partial class Form1 : Form
    {
        MySqlConnection connection = new MySqlConnection();
        DataSet myDS = new DataSet();
        MySqlDataAdapter myDA;
        int recPOS;
        int recCount;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
        }

        private void getAllRecoreds()
        {
            String getAllSQL = "SELECT * FROM studenttbl";
            myDA = new MySqlDataAdapter(getAllSQL, connection);
            myDS.Tables.Clear();
            myDA.Fill(myDS, "myTBL");
            recCount = myDS.Tables["myTBL"].Rows.Count;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            string connectionString = @"server=localhost;user id=root;password=;database=studentdb";
            connection = new MySqlConnection(connectionString);
            connection.Open();
            //MessageBox.Show(connection.State.ToString());
            this.getAllRecoreds();
            
            textBox1.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
            connection.Close();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if(connection.State == ConnectionState.Closed)
            {
                connection.Open();
                string insertSQL = "INSERT INTO studenttbl VALUES(" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "','"
                    + textBox4.Text + "','" + textBox5.Text + "')";

                MySqlCommand sqlcmd = new MySqlCommand(insertSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("New Record Added!");
                this.getAllRecords();
                this.calltoDGV();

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
            }
            else
            {

            }
        }

        public void recordallFormDB()
        {
            textBox1.Text = myDS.Tables["myTBL"].Rows[recPOS][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[recPOS][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[recPOS][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[recPOS][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[recPOS][4].ToString();
        }


        private void btnnext_Click(object sender, EventArgs e)
        {
            recPOS++;
            if(recPOS<=recCount-1)
            {
                this.recordallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the last record.\nDo you want to move to first record?"
                    , "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if(respond==DialogResult.Yes)
                {
                    recPOS = 0;
                    this.recordallFormDB();
                }
                else
                {

                }
            }

        }

        private void btnpre_Click(object sender, EventArgs e)
        {

            recPOS--;
            if (recPOS >= 0)
            {
                this.recordallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the First record.\nDo you want to move to Last record?"
                  , "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    recPOS = recCount - 1;
                    this.recordallFormDB();
                }
                else
                {

                }

            }
        }

        public void getAllRecords()
        {
            textBox1.Text = myDS.Tables["myTBL"].Rows[recPOS][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[recPOS][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[recPOS][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[recPOS][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[recPOS][4].ToString();
        }
        public void Clear()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }
        private void btnupdate_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to update SUCCSESFULLY this selected record","Update",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if(DialogResult==DialogResult.Yes)
            {
                if(connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                string updateSQL = "UPDATE studenttbl SET StudentName ='" + textBox2.Text.Trim() + "',StudentBatch = '" + textBox3.Text.Trim() +
                    "',StudentCourse ='" + textBox4.Text.Trim() + "',StudentAddress='" + textBox5.Text.Trim()
                    + "'WHERE StudentID='" + int.Parse(textBox1.Text.Trim()) + "'";

                MessageBox.Show(updateSQL);
                MySqlCommand sqlcmd = new MySqlCommand(updateSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("Record updates successfully!");
                this.Clear();
                getAllRecoreds();
                this.getAllRecords();
                this.calltoDGV();

                if(connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }
                
            }
        }

        private void btnfirst_Click(object sender, EventArgs e)
        {
            textBox1.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to delete this selected record", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                string deleteSQL = "DELETE FROM studenttbl WHERE StudentID='" + int.Parse(textBox1.Text.Trim()) + "'";

                
                MySqlCommand sqlcmd = new MySqlCommand(deleteSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("Record Deleted Successfully!");
                this.Clear();
                this.getAllRecords();
                this.calltoDGV();

                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }

            }
        }

        private void calltoDGV()
        {
            dgv.DataSource = myDS.Tables["myTBL"];

            dgv.Columns[1].HeaderText = "Student ID";
            dgv.Columns[2].HeaderText = "Student Name";
            dgv.Columns[3].HeaderText = "Batch No";
            dgv.Columns[4].HeaderText = "Course Name";
            dgv.Columns[5].HeaderText = "Address";

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btngrid_Click(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            dgv.Refresh();
            this.calltoDGV();
            
            connection.Close();
            
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            textBox1.Text = dgv.Rows[rowid].Cells[1].Value.ToString();
            textBox2.Text = dgv.Rows[rowid].Cells[2].Value.ToString();
            textBox3.Text = dgv.Rows[rowid].Cells[3].Value.ToString();
            textBox4.Text = dgv.Rows[rowid].Cells[4].Value.ToString();
            textBox5.Text = dgv.Rows[rowid].Cells[5].Value.ToString();
        }

        private void btnselected_Click(object sender, EventArgs e)
        {
            for(int x =0; x<=dgv.Rows.Count-1;x++)
            {
                bool val = Convert.ToBoolean(dgv.Rows[x].Cells[0].Value);
                if(val)
                {
                    MessageBox.Show(dgv.Rows[x].Cells[1].Value.ToString());
                }
            }
        }
    }
}
