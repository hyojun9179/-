using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//프로젝트의 이름 공간
namespace 카운트_앱
{
    public partial class Form1 : Form
    {

        int count = 0; //카운트 변수 선언 및 초기화

        //생성자 (앱 시작할 때 실행)
        public Form1()
        {
            InitializeComponent();
        }

        //폼이 로드될 때 실행되는 이벤트 핸들러
        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "0"; //카운트 초기값을 0으로 설정
        }

        private void button1_Click(object sender, EventArgs e)
        {
            count++;
            label1.Text = count.ToString(); //카운트 값을 문자열로 변환하여 레이블에 표시
        }

        private void button2_Click(object sender, EventArgs e)
        {
            count--;
            label1.Text = count.ToString(); //카운트 값을 문자열로 변환하여 레이블에 표시
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
