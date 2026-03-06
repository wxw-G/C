using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 大连市___
{
    public partial class Form2 : Form
    {
        private Form1 form1;
        public Form2(Form1 owner)
        {
            InitializeComponent();
            this.form1 = owner;
        }
        //public DataGridView uiDataGridView1;
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        public void uiDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
