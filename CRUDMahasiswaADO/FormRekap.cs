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

        private void RekapDataMahasiswa_Load(object sender, EventArgs e)
        {
            dtpTanggalMasuk.Format = DateTimePickerFormat.Custom;
            dtpTanggalMasuk.CustomFormat = "yyyy";
            dtpTanggalMasuk.ShowUpDown = true;
            dtpTanggalMasuk.MinDate = new DateTime(2000, 1, 1);
            dtpTanggalMasuk.MaxDate = DateTime.Now;

            cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList;

            btnCetak.Enabled = false;

            try
            {
                // Mengambil daftar prodi secara instan lewat DAL (dbLogic)
                dtProdi = dbLogic.getProdi();

                cmbProdi.DataSource = dtProdi;
                cmbProdi.DisplayMember = "namaprodi";
                cmbProdi.ValueMember = "namaprodi";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load data prodi: " + ex.Message);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProdi.SelectedValue == null)
                {
                    return; // Mencegah proses jika belum ada prodi yang terpilih
                }

                string prodi = cmbProdi.SelectedValue.ToString();
                DateTime tglMasuk = dtpTanggalMasuk.Value;

                // Mengambil data rekap mahasiswa secara instan lewat DAL (dbLogic)
                dtMahasiswa = dbLogic.getDataRekap(prodi, tglMasuk);

                dataGridView1.DataSource = dtMahasiswa;

                // Jika datanya ada (lebih dari 0 baris), tombol cetak diaktifkan
                if (dtMahasiswa != null && dtMahasiswa.Rows.Count > 0)
                {
                    btnCetak.Enabled = true;
                }
                else
                {
                    btnCetak.Enabled = false;
                    MessageBox.Show("Data tidak ditemukan");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load data rekap: " + ex.Message);
            }
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            if (cmbProdi.SelectedValue == null)
            {
                MessageBox.Show("Silakan pilih Prodi terlebih dahulu!");
                return;
            }

            // Mengirim data Prodi dan Tanggal ke FormCetak (Untuk diproses Crystal Report di Langkah 16)
            FormCetak frm2 = new FormCetak(cmbProdi.SelectedValue.ToString(), dtpTanggalMasuk.Value);
            frm2.Show();
            this.Hide();
        }
    }
}