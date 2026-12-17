
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int multiTotal = 0; // 儲存多杯飲料的總金額

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            {
                radioButton1.Checked = false; // 中杯預設不選取
                radioButton2.Checked = false; // 大杯預設不選取
                listBox1.Items.Clear(); // 程式開始時清空ListBox
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                int total = 0; // 宣告單杯總價變數
                string drink = ""; // 儲存飲料杯型和配料文字

                if (radioButton1.Checked) // 如果選擇中杯
                {
                    total = 40; // 中杯價格為40元
                    drink = "中杯"; // 記錄中杯
                }

                if (radioButton2.Checked) // 如果選擇大杯
                {
                    total = 50; // 大杯價格為50元
                    drink = "大杯"; // 記錄大杯
                }

                if (!radioButton1.Checked && !radioButton2.Checked) // 如果兩個杯型都沒選
                {
                    label1.Text = "請先選擇杯型"; // 顯示提醒訊息
                }
                else // 如果有選擇杯型
                {
                    if (checkBox1.Checked) // 如果有勾選珍珠
                    {
                        total = total + 10; // 珍珠加10元
                        drink = drink + "＋珍珠"; // 記錄珍珠
                    }

                    if (checkBox2.Checked) // 如果有勾選椰果
                    {
                        total = total + 10; // 椰果加10元
                        drink = drink + "＋椰果"; // 記錄椰果
                    }

                    if (checkBox3.Checked) // 如果有勾選布丁
                    {
                        total = total + 15; // 布丁加15元
                        drink = drink + "＋布丁"; // 記錄布丁
                    }

                    multiTotal = multiTotal + total; // 將這杯價格加入多杯總價

                    listBox1.Items.Add(drink + "，總價：" + total + " 元"); // 將這杯飲料記錄到ListBox

                    label1.Text = "總價：" + total + " 元"; // 顯示目前這杯價格
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                label1.Text = "多杯總價：" + multiTotal + " 元"; // 顯示所有飲料總金額
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            {
                multiTotal = 0; // 將多杯總價歸零

                listBox1.Items.Clear(); // 清除所有飲料紀錄

                label1.Text = "總價：0 元"; // 恢復Label初始文字

                radioButton1.Checked = false; // 取消中杯選取
                radioButton2.Checked = false; // 取消大杯選取

                checkBox1.Checked = false; // 取消珍珠選取
                checkBox2.Checked = false; // 取消椰果選取
                checkBox3.Checked = false; // 取消布丁選取
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "總價：" + "0" + " 元"; // 顯示初始價格
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "總價：" + "0" + " 元"; // 顯示初始價格
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "總價：" + "0" + " 元"; // 顯示初始價格

            radioButton1.Checked = false; // 取消中杯選取
            radioButton2.Checked = false; // 取消大杯選取

            checkBox1.Checked = false; // 取消珍珠選取
            checkBox2.Checked = false; // 取消椰果選取
            checkBox3.Checked = false; // 取消布丁選取
        }
    }
}
