using COFFE_SHARP.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace COFFE_SHARP.View
{
    public partial class Tunai : Form
    {
        public TextBox TextBoxNominal => textBoxNominal;
        Pembayaran pembayaran;
        UCTransaksi ucTransaksi;
        private int IDMetode;
        private bool isFormatting = false;

        public Tunai(int IDMetode, UCTransaksi ucTransaksi)
        {
            InitializeComponent();
            this.ucTransaksi = ucTransaksi;
            this.IDMetode = IDMetode;
            if (ucTransaksi != null)
            {
                labelTotalHarga.Text = "Rp. " + ucTransaksi.GetTotalHarga().ToString("N0", CultureInfo.CurrentCulture);
            }
            else
            {
                buttonLanjutkan.Enabled = false;
            }
            UpdateKembalian();
        }


        private void Tunai_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Ambil nilai nominal dari isi textbox tanpa peduli format ribuan
        /// ("Rp. 250.000", "250,000", "250000" semuanya jadi 250000).
        /// Null kalau tidak ada digit sama sekali.
        /// </summary>
        private static decimal? ParseNominal(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            StringBuilder digits = new StringBuilder();
            foreach (char c in text)
            {
                if (c >= '0' && c <= '9') digits.Append(c);
            }

            if (digits.Length == 0) return null;

            if (!decimal.TryParse(digits.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out decimal value))
                return null;

            return value;
        }

        private void buttonLanjutkan_Click_1(object sender, EventArgs e)
        {
            decimal? parsed = ParseNominal(TextBoxNominal.Text);
            if (parsed == null)
            {
                MessageBox.Show("Masukkan Nominal yang valid", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal jumlahPembayaran = parsed.Value;
            int totalHarga = ucTransaksi.GetTotalHarga();
            if (jumlahPembayaran < totalHarga)
            {
                decimal kurang = totalHarga - jumlahPembayaran;
                MessageBox.Show("Nominal kurang dari total harga! Kurang Rp. " + kurang.ToString("N0", CultureInfo.CurrentCulture), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Pembayaran Berhasil!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ucTransaksi.SimpanTransaksi(IDMetode, jumlahPembayaran);
            Struk struk = new Struk(pembayaran);
            struk.Show();
            Close();
        }

        private void textBoxNominal_TextChanged_1(object sender, EventArgs e)
        {
            if (isFormatting) return;

            isFormatting = true;
            try
            {
                int selectionStart = textBoxNominal.SelectionStart;
                int selectionLength = textBoxNominal.SelectionLength;

                // Hitung berapa digit yang ada di kiri caret supaya posisi caret
                // tetap di antara digit yang sama setelah diformat ulang.
                int digitsBeforeCaret = 0;
                for (int i = 0; i < selectionStart && i < textBoxNominal.Text.Length; i++)
                {
                    if (char.IsDigit(textBoxNominal.Text[i])) digitsBeforeCaret++;
                }

                decimal? parsed = ParseNominal(textBoxNominal.Text);
                if (parsed == null)
                {
                    textBoxNominal.Text = "";
                    textBoxNominal.SelectionStart = 0;
                    textBoxNominal.SelectionLength = 0;
                }
                else
                {
                    string formatted = parsed.Value.ToString("N0", CultureInfo.CurrentCulture);
                    textBoxNominal.Text = formatted;

                    int pos = 0;
                    int seenDigits = 0;
                    while (pos < formatted.Length && seenDigits < digitsBeforeCaret)
                    {
                        if (char.IsDigit(formatted[pos])) seenDigits++;
                        pos++;
                    }

                    textBoxNominal.SelectionStart = pos;
                    textBoxNominal.SelectionLength = 0;
                }
            }
            finally
            {
                isFormatting = false;
            }

            UpdateKembalian();
        }

        private void textBoxNominal_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Hanya izinkan digit dan tombol kontrol (backspace, delete, dll).
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void UpdateKembalian()
        {
            decimal? parsed = ParseNominal(textBoxNominal.Text);
            if (parsed != null && ucTransaksi != null)
            {
                int totalHarga = ucTransaksi.GetTotalHarga();
                decimal kembalian = parsed.Value - totalHarga;

                if (kembalian < 0)
                {
                    // Jangan tampilkan angka minus; beri tahu kekurangannya.
                    labelKembalian.Text = "Kurang Rp. " + (-kembalian).ToString("N0", CultureInfo.CurrentCulture);
                }
                else
                {
                    labelKembalian.Text = "Rp. " + kembalian.ToString("N0", CultureInfo.CurrentCulture);
                }
            }
            else
            {
                labelKembalian.Text = "Rp. 0";
            }
        }
    }
}
