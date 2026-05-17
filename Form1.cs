namespace _8._7_p._398
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int input1, input2, result; //변수 선언

            /* 입력값 변환(string->정수) */
            input1 = int.Parse(textBox1.Text);
            input2 = int.Parse(textBox2.Text);

            // 계산하기
            result = input1 + input2;

            /* 결과값 변환(정수->string) */
            textBox3.Text = result.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int input1, input2, result; //변수 선언

            /* 입력값 변환(string->정수) */
            input1 = int.Parse(textBox1.Text);
            input2 = int.Parse(textBox2.Text);

            // 계산하기
            result = input1 - input2;

            /* 결과값 변환(정수->string) */
            textBox3.Text = result.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int input1, input2, result; //변수 선언

            /* 입력값 변환(string->정수) */
            input1 = int.Parse(textBox1.Text);
            input2 = int.Parse(textBox2.Text);

            // 계산하기
            result = input1 * input2;

            /* 결과값 변환(정수->string) */
            textBox3.Text = result.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int input1, input2, result; //변수 선언

            /* 입력값 변환(string->정수) */
            input1 = int.Parse(textBox1.Text);
            input2 = int.Parse(textBox2.Text);

            // 계산하기
            result = input1 / input2;

            /* 결과값 변환(정수->string) */
            textBox3.Text = result.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int input1, input2, result; //변수 선언

            /* 입력값 변환(string->정수) */
            input1 = int.Parse(textBox1.Text);
            input2 = int.Parse(textBox2.Text);

            // 계산하기
            result = input1 % input2;

            /* 결과값 변환(정수->string) */
            textBox3.Text = result.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int decimalInput; // 10진수 입력값을 저장할 변수
            string binaryResult; // 2진수 변환 결과를 저장할 변수

            /* 입력값 변환 (string -> 10진수 정수) */
            decimalInput = int.Parse(textBox4.Text);

            /* 10진수 정수를 2진수 문자열로 변환 */
            binaryResult = Convert.ToString(decimalInput, 2);

            /* 결과값 출력 (텍스트박스5에 세팅) */
            textBox5.Text = binaryResult;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label3.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label3.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            label3.TextAlign = ContentAlignment.MiddleRight;
        }

        private void UpdateLabelStyle()
        {
            FontStyle style = FontStyle.Regular;

            if (checkBox1.Checked) style |= FontStyle.Bold;      // 굵게
            if (checkBox2.Checked) style |= FontStyle.Underline; // 밑줄
            if (checkBox3.Checked) style |= FontStyle.Italic;    // 이탤릭
            if (checkBox4.Checked) style |= FontStyle.Strikeout; // 취소선

            label3.Font = new Font(label3.Font, style);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabelStyle();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabelStyle();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabelStyle();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabelStyle();
        }
    }
}
