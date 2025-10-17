using GUI1.Model;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI1
{
    public partial class frmReport : Form
    {
         BookDBContext db = new BookDBContext();
        public frmReport()
        {
            InitializeComponent();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            try
            {
                // TẠM ẨN REPORTVIEWER
                reportViewer1.Visible = false;

                // LẤY DỮ LIỆU
                var listReport = db.Saches
                    .Select(s => new
                    {
                        s.MaSach,
                        s.TenSach,
                        s.NamXB,
                        TenLoai = s.LoaiSach.TenLoai
                    })
                    .OrderByDescending(s => s.NamXB)
                    .ToList();

                // TẠO DATATABLE
                DataTable dt = new DataTable();
                dt.Columns.Add("MaSach", typeof(string));
                dt.Columns.Add("TenSach", typeof(string));
                dt.Columns.Add("NamXB", typeof(int));
                dt.Columns.Add("TenLoai", typeof(string));

                foreach (var item in listReport)
                {
                    dt.Rows.Add(item.MaSach, item.TenSach, item.NamXB, item.TenLoai);
                }

                // THIẾT LẬP REPORT - KHÔNG DÙNG PARAMETERS
                reportViewer1.LocalReport.ReportEmbeddedResource = "GUI1.BaoCao.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsSach", dt));

                // XÓA HOÀN TOÀN PHẦN PARAMETERS
                // KHÔNG THÊM PARAMETERS NÀO CẢ

                // HIỆN VÀ REFRESH REPORTVIEWER
                reportViewer1.Visible = true;
                reportViewer1.RefreshReport();

                MessageBox.Show($"✅ Báo cáo thành công! {listReport.Count} sách", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Lỗi: {ex.Message}", "Lỗi Report");
            }
        }

        

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
