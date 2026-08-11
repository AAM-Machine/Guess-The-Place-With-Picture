using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Guess_The_Place
{
    public partial class Guess_to_place : Form
    {
        Random rnd = new Random();
        int currentIndex = -1;

        class Place
        {
            public Image Image { get; set; }
            public string Province { get; set; }

            public Place(Image img, string province)
            {
                Image = img;
                Province = province;
            }
        }

        List<Place> places = new List<Place>();

        public Guess_to_place()
        {
            InitializeComponent();
            InitializeGame();
            LoadRandomImage();
        }

        private void InitializeGame()
        {
            // اضافه کردن تصاویر از Resources
            places.Add(new Place(Properties.Resources.Eram_Garden_Shiraz_Iran, "Shiraz"));
            places.Add(new Place(Properties.Resources.Naqsh_e_Jahan_Square_in_Isfahan, "Isfahan"));
            places.Add(new Place(Properties.Resources.Persepolis_1024x683, "Shiraz"));
            places.Add(new Place(Properties.Resources.Si_o_Se_Pol_Bridge_Isfahan_Iran_1_1024x682, "Isfahan"));
            places.Add(new Place(Properties.Resources.Visiting_Psargadae_in_Shiraz_Iran_1, "Shiraz"));
            places.Add(new Place(Properties.Resources.Visiting_Tomb_of_Hafez_in_Shiraz_1, "Shiraz"));
            places.Add(new Place(Properties.Resources.Yazd_Historic_City_1024x683, "Yazd"));
        }

        private void LoadRandomImage()
        {
            int newIndex;

            do
            {
                newIndex = rnd.Next(places.Count);
            }
            while (newIndex == currentIndex);

            currentIndex = newIndex;

            picbox.Image = places[currentIndex].Image;

            ResetSelections();
        }

        private void ResetSelections()
        {
            // ریست استان‌ها
            Radiobtn_Shiraz.Checked = false;
            Radiobtn_Isfahan.Checked = false;
            Radiobtn_Yazd.Checked = false;
            Radiobtn_Tehran.Checked = false;
            Radiobtn_Tabriz.Checked = false;

            // نمایش همه لیبل‌ها
            lbl_num1.Visible = true;
            lbl_num2.Visible = true;
            lbl_num3.Visible = true;
            lbl_num4.Visible = true;
            lbl_num5.Visible = true;
            lbl_num6.Visible = true;
            lbl_num7.Visible = true;
            lbl_num8.Visible = true;
            lbl_num9.Visible = true;
        }


        // ======================
        // بررسی پاسخ
        // ======================

        private void Correct_answer_btn_Click(object sender, EventArgs e)
        {
            string selectedProvince = "";

            if (Radiobtn_Shiraz.Checked) selectedProvince = "Shiraz";
            else if (Radiobtn_Isfahan.Checked) selectedProvince = "Isfahan";
            else if (Radiobtn_Yazd.Checked) selectedProvince = "Yazd";
            else if (Radiobtn_Tehran.Checked) selectedProvince = "Tehran";
            else if (Radiobtn_Tabriz.Checked) selectedProvince = "Tabriz";

            if (selectedProvince == "")
            {
                MessageBox.Show("لطفاً یک استان انتخاب کن");
                return;
            }

            if (selectedProvince == places[currentIndex].Province)
                MessageBox.Show("✅ آفرین! درست گفتی");
            else
                MessageBox.Show("❌ اشتباه بود");
        }

        // ======================
        // تغییر تصویر
        // ======================

        private void Change_Picture_btn_Click(object sender, EventArgs e)
        {
            LoadRandomImage();
        }

        // ======================
        // خروج
        // ======================

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ======================
        // مخفی کردن بخش‌ها
        // ======================

        private void lbl_num1_DoubleClick(object sender, EventArgs e)
        {
            lbl_num1.Visible = false;
        }

        private void lbl_num2_DoubleClick(object sender, EventArgs e)
        {
            lbl_num2.Visible = false;
        }

        private void lbl_num3_DoubleClick(object sender, EventArgs e)
        {
            lbl_num3.Visible = false;
        }

        private void lbl_num4_DoubleClick(object sender, EventArgs e)
        {
            lbl_num4.Visible = false;
        }

        private void lbl_num5_DoubleClick(object sender, EventArgs e)
        {
            lbl_num5.Visible = false;
        }

        private void lbl_num6_DoubleClick(object sender, EventArgs e)
        {
            lbl_num6.Visible = false;
        }

        private void lbl_num7_DoubleClick(object sender, EventArgs e)
        {
            lbl_num7.Visible = false;
        }

        private void lbl_num8_DoubleClick(object sender, EventArgs e)
        {
            lbl_num8.Visible = false;
        }

        private void lbl_num9_DoubleClick(object sender, EventArgs e)
        {
            lbl_num9.Visible = false;
        }




    }
}
