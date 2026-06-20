using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUDMahasiswaADO
{
    public partial class FormRekap : Form
    {
        // Langkah 15: Mendeklarasikan class DAL (Semua urusan database lewat sini)
        DAL dbLogic = new DAL();

        DataTable dtMahasiswa;
        DataTable dtProdi;

        public FormRekap()
        {
            InitializeComponent();
        }

        