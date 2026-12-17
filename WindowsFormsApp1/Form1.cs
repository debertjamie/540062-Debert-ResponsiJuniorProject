using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        protected string connString = "Host=localhost;Username=postgres;Password=usti;Database=responsi;Port=5432";
        protected NpgsqlConnection conn;
        private static string sql;
        public Form1()
        {
            InitializeComponent();
            conn = new NpgsqlConnection(connString);
            conn.Open();

            sql = "SELECT nama_dev, status_kontrak, nama_proyek, fitur_selesai, jumlah_bug FROM public.developer JOIN public.proyek ON public.developer.id_proyek = public.proyek.id_proyek";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvTable.DataSource = dt;

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private string getProject(string projectName)
        {
            sql = "SELECT id_proyek FROM public.proyek WHERE nama_proyek = @nama_proyek";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nama_proyek", projectName);
            
            return cmd.ExecuteScalar()?.ToString() ?? string.Empty;
        }

        private string validateData(string status, string projectName)
        {
            if(status != "freelance" && status != "full time")
            {
                MessageBox.Show("Choose 'freelance' or 'full time' for status");
            }

            string data = getProject(projectName);
            if (data == string.Empty)
            {
                MessageBox.Show("Project ID not found");
            }
            return data;
        }

        private void buttonInsert_Click(object sender, EventArgs e)
        {
            string projectId = validateData(tbStatus.Text.ToString(), tbProject.Text.ToString());
            if (projectId == string.Empty) return;

            sql = "INSERT INTO public.developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug) VALUES (@id_proyek, @nama_dev, @status_kontrak, @fitur_selesai, @jumlah_bug)";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_proyek", projectId);
            cmd.Parameters.AddWithValue("@nama_dev", tbName.Text.ToString());
            cmd.Parameters.AddWithValue("@status_kontrak", tbStatus.Text.ToString());
            cmd.Parameters.AddWithValue("@fitur_selesai", int.Parse(tbFeature.Text));
            cmd.Parameters.AddWithValue("@jumlah_bug", int.Parse(tbBug.Text));

            int res = cmd.ExecuteNonQuery();
            if(res != -1)
            {
                MessageBox.Show("Data added");
            } else
            {
                MessageBox.Show("Error occured");
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            string projectId = getProject(tbProject.Text.ToString());
            sql = "UPDATE public.developer SET id_proyek = @id_proyek, status_kontrak = @status_kontrak, fitur_selesai = @fitur_selesai, jumlah_bug = @jumlah_bug WHERE nama_dev = @nama_dev";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_proyek", projectId);
            cmd.Parameters.AddWithValue("@status_kontrak", tbStatus.Text.ToString());
            cmd.Parameters.AddWithValue("@fitur_selesai", tbFeature.Text.ToString());
            cmd.Parameters.AddWithValue("@jumlah_bug", tbBug.Text.ToString());
            cmd.Parameters.AddWithValue("@nama_dev", tbName.Text.ToString());

            int res = cmd.ExecuteNonQuery();
            if(res != -1)
            {
                MessageBox.Show("Data updated");
            } else
            {
                MessageBox.Show("Error occured");
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete this data?", "Confirm Deletion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                sql = "DELETE FROM public.developer WHERE nama_dev = @nama_dev";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama_dev", tbName.Text.ToString());
                int res = cmd.ExecuteNonQuery();
                if (res != -1)
                {
                    MessageBox.Show("Data deleted");
                } else
                {
                    MessageBox.Show("Error occured");
                }
            }
        }
    }

    public class Worker
    {
        private int score { get; set; }
        private int pay { get; set; }

    }
}
