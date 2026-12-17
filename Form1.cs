namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            {
                radioButton1.Checked = false; // 中杯預設不選取
                radioButton2.Checked = false; // 大杯預設不選取
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            {
                int total = 0; // 宣告總價變數

                if (radioButton1.Checked) // 如果選擇中杯
                {
                    total = 40; // 中杯價格為 40 元
                    label1.Text = "總價：" + total + " 元"; // 顯示總價
                }
                if (radioButton2.Checked) // 如果選擇大杯
                {
                    total = 50; // 大杯價格為 50 元
                    label1.Text = "總價：" + total + " 元"; // 顯示總價
                }
                if (!radioButton1.Checked && !radioButton2.Checked) // 如果兩個杯型都沒選
                {
                    label1.Text = "請先選擇杯型"; // 顯示提醒訊息
                }
                else // 如果有選擇杯型
                {
                    if (checkBox1.Checked) // 如果有勾選珍珠
                    {
                        total = total + 10; // ★ 新增：珍珠加 10 元
                    }

                    if (checkBox2.Checked) // 如果有勾選椰果
                    {
                        total = total + 10; // ★ 新增：椰果加 10 元
                    }

                    if (checkBox3.Checked) // 如果有勾選布丁
                    {
                        total = total + 15; // ★ 新增：布丁加 15 元
                    }

                    label1.Text = "總價：" + total + " 元"; // 顯示最後總價
                }

            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "總價：" + "0" + " 元"; 
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "總價：" + "0" + " 元"; 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "總價：" + "0" + " 元";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
        }
    }
}
