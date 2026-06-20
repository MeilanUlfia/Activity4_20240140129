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
    public partial class FormCetak : Form
    {
        // Memanggil class DAL (Menggantikan kode SqlConnection panjang Anda sebelumnya)
        DAL dbLogic = new DAL();

        // Pastikan nama CrystalReport1 ini sudah sesuai dengan file desain report Anda
        CrystalReport1 listMahasiswa = new CrystalReport1();

        // Deklarasi variabel
        string prodi;
        DateTime tglmasuk;


        public FormCetak(string Prodi, DateTime TglMasuk)
        {
            InitializeComponent();

            prodi = Prodi;
            tglmasuk = TglMasuk;

            try
            {
                // Mengambil data report dengan memanggil fungsi di DAL
                DataTable dtMahasiswa = dbLogic.getDataRekap(prodi, tglmasuk);

                // Mengirimkan data ke desain Crystal Report
                listMahasiswa.SetDataSource(dtMahasiswa);
                crystalReportViewer1.ReportSource = listMahasiswa;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                // dbLogic.InsertLog(ex.Message); // (Garis miring ini bisa dihapus jika ingin menggunakan fitur log)
                MessageBox.Show("Gagal load data: " + ex.Message);
            }
        }
    }
}