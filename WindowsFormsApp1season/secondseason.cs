using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace WindowsFormsApp1season
{
    public partial class Form1 : Form
    {
       int n = 1234;
        int n2 = 2341;
        int n3 = 3412;
        int first ;
        int[] pfirst = new int[3]; //最初の数から一本増やしたらできる数
        int[] mfirst = new int[4];//最初の数から一本減らしたらできる数
        int[] pmfirst = new int[5];//最初の数の中で一本減らしたらできる数

        int second ;
        int[] psecond = new int[3];
        int[] msecond = new int[4];
        int[] pmsecond = new int[5];

        int third;
        int[] pthird = new int[3];
        int[] mthird = new int[4];
        int[] pmthird = new int[5];

        int a = -1;
        int b = 0;
        int[] answer1 = new int[0];
        int[] answer2 = new int[0];
        int[] answer3 = new int[0];
        bool[] answerp1 = new bool[0];
        bool[] answerp2 = new bool[0];
        bool[] hanbetu = new bool[0];

        int p = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
           // checkBox1.BackColor = checkBox1.Checked == true ? Color.Red : Color.White;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
           // checkBox2.BackColor = checkBox2.Checked == true ? Color.Red : Color.White;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
         //   checkBox3.BackColor = checkBox3.Checked == true ? Color.Red : Color.White;
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
          //  checkBox4.BackColor = checkBox4.Checked == true ? Color.Red : Color.White;
        }
        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
           // checkBox5.BackColor = checkBox5.Checked == true ? Color.Red : Color.White;
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
          //  checkBox6.BackColor = checkBox6.Checked == true ? Color.Red : Color.White;
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
          //  checkBox7.BackColor = checkBox7.Checked == true ? Color.Red : Color.White;
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.PaleTurquoise;

            //最初の数
            if (checkBox1.Checked == false && checkBox2.Checked == false && checkBox3.Checked == true && checkBox4.Checked == false && checkBox5.Checked == false && checkBox6.Checked == false && checkBox7.Checked == true && checkBox10.Checked == false) //1
            {
                first = 1;
                pfirst[0] = -1;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = n;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = n;
                pmfirst[1] = n;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == false && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == true && checkBox6.Checked == true && checkBox7.Checked == false && checkBox10.Checked == false)//2
            {
                first = 2;
                pfirst[0] = -2;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = n;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = 3;
                pmfirst[1] = n;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == false && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == false && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == false)//3
            {
                first = 3;
                pfirst[0] = -3;
                pfirst[1] = 9;
                pfirst[2] = n;
                mfirst[0] = n;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = 2;
                pmfirst[1] = 5;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == false && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == false && checkBox6.Checked == false && checkBox7.Checked == true && checkBox10.Checked == false)//4
            {
                first = 4;
                pfirst[0] = -4;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = n;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = 7;
                pmfirst[1] = 11;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == false && checkBox4.Checked == true && checkBox5.Checked == false && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == false)//5
            {
                first = 5;
                pfirst[0] = -5;
                pfirst[1] = 6;
                pfirst[2] = 9;
                mfirst[0] = n;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = 3;
                pmfirst[1] = n;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == false && checkBox4.Checked == true && checkBox5.Checked == true && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == false)//6
            {
                first = 6;
                pfirst[0] = -6;
                pfirst[1] = 8;
                pfirst[2] = n;
                mfirst[0] = 5;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = -5;
                pmfirst[1] = 9;
                pmfirst[2] = 0;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == false && checkBox5.Checked == false && checkBox6.Checked == false && checkBox7.Checked == true && checkBox10.Checked == false)//7
            {
                first = 7;
                pfirst[0] = -7;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = n;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = 4;
                pmfirst[1] = 11;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == true && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == false)//8
            {
                first = 8;
                pfirst[0] = -8;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = 0;
                mfirst[1] = 6;
                mfirst[2] = 9;
                mfirst[3] = n;
                pmfirst[0] = 0;
                pmfirst[1] = -6;
                pmfirst[2] = -9;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == false && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == false)//9
            {
                first = 9;
                pfirst[0] = -9;
                pfirst[1] = 8;
                pfirst[2] = 5;
                mfirst[0] = 5;
                mfirst[1] = 3;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = 0;
                pmfirst[1] = 6;
                pmfirst[2] = -5;
                pmfirst[3] = -3;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == false && checkBox5.Checked == true && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == false)//0
            {
                first = 0;
                pfirst[0] = 0;
                pfirst[1] = 8;
                pfirst[2] = n;
                mfirst[0] = n;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = 6;
                pmfirst[1] = 9;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            //最初マイナス
           else if (checkBox1.Checked == false && checkBox2.Checked == false && checkBox3.Checked == true && checkBox4.Checked == false && checkBox5.Checked == false && checkBox6.Checked == false && checkBox7.Checked == true && checkBox10.Checked == true) //-1
            {
                first = -1;
                pfirst[0] = 1;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = 1;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = n;
                pmfirst[1] = n;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == false && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == true && checkBox6.Checked == true && checkBox7.Checked == false && checkBox10.Checked == true)//-2
            {
                first = -2;
                pfirst[0] = 2;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = 2;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = -3;
                pmfirst[1] = n;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == false && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == false && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == true)//-3
            {
                first = -3;
                pfirst[0] = 3;
                pfirst[1] = -9;
                pfirst[2] = n;
                mfirst[0] = 3;
                mfirst[1] = 3;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = -2;
                pmfirst[1] = -5;
                pmfirst[2] = 9;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == false && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == false && checkBox6.Checked == false && checkBox7.Checked == true && checkBox10.Checked == true)//-4
            {
                first = -4;
                pfirst[0] = 4;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = 4;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = -7;
                pmfirst[1] = -11;
                pmfirst[2] = 0;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == false && checkBox4.Checked == true && checkBox5.Checked == false && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == true)//-5
            {
                first = -5;
                pfirst[0] = 5;
                pfirst[1] = -6;
                pfirst[2] = -9;
                mfirst[0] = 5;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = -3;
                pmfirst[1] = 6;
                pmfirst[2] = 9;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == false && checkBox4.Checked == true && checkBox5.Checked == true && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == true)//-6
            {
                first = -6;
                pfirst[0] = -8;
                pfirst[1] = 6;
                pfirst[2] = n;
                mfirst[0] = -5;
                mfirst[1] = 6;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = 5;
                pmfirst[1] = -9;
                pmfirst[2] = 0;
                pmfirst[3] = 8;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == false && checkBox5.Checked == false && checkBox6.Checked == false && checkBox7.Checked == true && checkBox10.Checked == true)//-7
            {
                first = -7;
                pfirst[0] = 7;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = 7;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = -4;
                pmfirst[1] = -7;
                pmfirst[2] = n;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == true && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == true)//-8
            {
                first = -8;
                pfirst[0] = 8;
                pfirst[1] = n;
                pfirst[2] = n;
                mfirst[0] = 8;
                mfirst[1] = -6;
                mfirst[2] = -9;
                mfirst[3] = 0;
                pmfirst[0] = 0;
                pmfirst[1] = 6;
                pmfirst[2] = 9;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == true && checkBox5.Checked == false && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == true)//-9
            {
                first = -9;
                pfirst[0] = 9;
                pfirst[1] = -8;
                pfirst[2] = n;
                mfirst[0] = -5;
                mfirst[1] = 9;
                mfirst[2] = -3;
                mfirst[3] = n;
                pmfirst[0] = 0;
                pmfirst[1] = -6;
                pmfirst[2] = 5;
                pmfirst[3] = 8;
                pmfirst[4] = 3;
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true && checkBox4.Checked == false && checkBox5.Checked == true && checkBox6.Checked == true && checkBox7.Checked == true && checkBox10.Checked == true)//-0
            {
                first = 0;
                pfirst[0] = 0;
                pfirst[1] = -8;
                pfirst[2] = n;
                mfirst[0] = 0;
                mfirst[1] = n;
                mfirst[2] = n;
                mfirst[3] = n;
                pmfirst[0] = -6;
                pmfirst[1] = -9;
                pmfirst[2] = 8;
                pmfirst[3] = n;
                pmfirst[4] = n;
            }
            else
            {

            }
            
            
            
            
            Console.WriteLine();
            //次の数
            //マイナス

            if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == false && checkBox12.Checked == false && checkBox13.Checked == true && checkBox14.Checked == false && checkBox15.Checked == false && checkBox16.Checked == false && checkBox17.Checked == true) //1
            {
                second = -1;
                psecond[0] = 1;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = n2;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = n2;
                pmsecond[1] = n2;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;

            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == false && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == true && checkBox16.Checked == true && checkBox17.Checked == false)//2
            {
                second = -2;
                psecond[0] = 2;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = n2;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = -3;
                pmsecond[1] = n2;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == false && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == false && checkBox16.Checked == true && checkBox17.Checked == true)//3
            {
                second = -3;
                psecond[0] = 3;
                psecond[1] = -9;
                psecond[2] = n2;
                msecond[0] = n2;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = -2;
                pmsecond[1] = -5;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == true && checkBox12.Checked == false && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == false && checkBox16.Checked == false && checkBox17.Checked == true)//4
            {
                second = -4;
                psecond[0] = 4;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = n2;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = -7;
                pmsecond[1] = -11;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == false && checkBox14.Checked == true && checkBox15.Checked == false && checkBox16.Checked == true && checkBox17.Checked == true)//5
            {
                second = -5;
                psecond[0] = 5;
                psecond[1] = -6;
                psecond[2] = -9;
                msecond[0] = n2;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = -3;
                pmsecond[1] = n2;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == false && checkBox14.Checked == true && checkBox15.Checked == true && checkBox16.Checked == true && checkBox17.Checked == true)//6
            {
                second = -6;
                psecond[0] = 6;
                psecond[1] = -8;
                psecond[2] = n2;
                msecond[0] = -5;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = 5;
                pmsecond[1] = -9;
                pmsecond[2] = 0;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == false && checkBox15.Checked == false && checkBox16.Checked == false && checkBox17.Checked == true)//7
            {
                second = -7;
                psecond[0] = 7;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = n2;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = -4;
                pmsecond[1] = -7;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == true && checkBox16.Checked == true && checkBox17.Checked == true)//8
            {
                second = -8;
                psecond[0] = 8;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = 0;
                msecond[1] = -6;
                msecond[2] = -9;
                msecond[3] = n2;
                pmsecond[0] = 0;
                pmsecond[1] = 6;
                pmsecond[2] = 9;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == false && checkBox16.Checked == true && checkBox17.Checked == true)//9
            {
                second = -9;
                psecond[0] = 9;
                psecond[1] = -8;
                psecond[2] = n2;
                msecond[0] = -5;
                msecond[1] = -3;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = 0;
                pmsecond[1] = -6;
                pmsecond[2] = 5;
                pmsecond[3] = 3;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == false && checkBox15.Checked == true && checkBox16.Checked == true && checkBox17.Checked == true)//0
            {
                second = 0;
                psecond[0] = 0;
                psecond[1] = -8;
                psecond[2] = n2;
                msecond[0] = n2;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = -6;
                pmsecond[1] = -9;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }

            //次の数　プラス
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == false && checkBox12.Checked == false && checkBox13.Checked == true && checkBox14.Checked == false && checkBox15.Checked == false && checkBox16.Checked == false && checkBox17.Checked == true) //1
            {
                second = 1;
                psecond[0] = n2;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = -1;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = n2;
                pmsecond[1] = n2;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == false && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == true && checkBox16.Checked == true && checkBox17.Checked == false)//2
            {
                second = 2;
                psecond[0] = n2;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = -2;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = 3;
                pmsecond[1] = n2;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == false && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == false && checkBox16.Checked == true && checkBox17.Checked == true)//3
            {
                second = 3;
                psecond[0] = 9;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = -3;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = 2;
                pmsecond[1] = 5;
                pmsecond[2] = -9;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == true && checkBox12.Checked == false && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == false && checkBox16.Checked == false && checkBox17.Checked == true)//4
            {
                second = 4;
                psecond[0] = n2;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = -4;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = 7;
                pmsecond[1] = 11;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == false && checkBox14.Checked == true && checkBox15.Checked == false && checkBox16.Checked == true && checkBox17.Checked == true)//5
            {
                second = 5;
                psecond[0] = 6;
                psecond[1] = 9;
                psecond[2] = n2;
                msecond[0] = -5;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = 3;
                pmsecond[1] = -6;
                pmsecond[2] = -9;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == false && checkBox14.Checked == true && checkBox15.Checked == true && checkBox16.Checked == true && checkBox17.Checked == true)//6
            {
                second = 6;
                psecond[0] = 8;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = -6;
                msecond[1] = 5;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = 9;
                pmsecond[1] = 0;
                pmsecond[2] = -8;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == false && checkBox15.Checked == false && checkBox16.Checked == false && checkBox17.Checked == true)//7
            {
                second = 7;
                psecond[0] = n2;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = -7;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = 4;
                pmsecond[1] = 11;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == true && checkBox16.Checked == true && checkBox17.Checked == true)//8
            {
                second = 8;
                psecond[0] = n2;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = -8;
                msecond[1] = 0;
                msecond[2] = 6;
                msecond[3] = 9;
                pmsecond[0] = n2;
                pmsecond[1] = n2;
                pmsecond[2] = n2;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == true && checkBox15.Checked == false && checkBox16.Checked == true && checkBox17.Checked == true)//9
            {
                second = 9;
                psecond[0] = 8;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = -9;
                msecond[1] = 5;
                msecond[2] = 3;
                msecond[3] = n2;
                pmsecond[0] = 0;
                pmsecond[1] = 6;
                pmsecond[2] = -8;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else if (checkBox9.Checked == true && checkBox8.Checked == true && checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true && checkBox14.Checked == false && checkBox15.Checked == true && checkBox16.Checked == true && checkBox17.Checked == true)//0
            {
                second = 0;
                psecond[0] = 8;
                psecond[1] = n2;
                psecond[2] = n2;
                msecond[0] = 0;
                msecond[1] = n2;
                msecond[2] = n2;
                msecond[3] = n2;
                pmsecond[0] = -8;
                pmsecond[1] = 6;
                pmsecond[2] = 9;
                pmsecond[3] = n2;
                pmsecond[4] = n2;
            }
            else
            {

            }


            //３つ目
            if (checkBox21.Checked == false && checkBox22.Checked == false && checkBox23.Checked == true && checkBox24.Checked == false && checkBox25.Checked == false && checkBox26.Checked == false && checkBox27.Checked == true && checkBox20.Checked == false) //1
            {
                third = 1;
                pthird[0] = -1;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = n3;
                pmthird[1] = n3;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == false && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == true && checkBox26.Checked == true && checkBox27.Checked == false && checkBox20.Checked == false)//2
            {
                third = 2;
                pthird[0] = -2;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 3;
                pmthird[1] = n3;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == false && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == false && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == false)//3
            {
                third = 3;
                pthird[0] = -3;
                pthird[1] = 9;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 2;
                pmthird[1] = 5;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == false && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == false && checkBox26.Checked == false && checkBox27.Checked == true && checkBox20.Checked == false)//4
            {
                third = 4;
                pthird[0] = -4;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 7;
                pmthird[1] = 11;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == false && checkBox24.Checked == true && checkBox25.Checked == false && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == false)//5
            {
                third = 5;
                pthird[0] = -5;
                pthird[1] = 6;
                pthird[2] = 9;
                mthird[0] = n3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 3;
                pmthird[1] = n3;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == false && checkBox24.Checked == true && checkBox25.Checked == true && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == false)//6
            {
                third = 6;
                pthird[0] = -6;
                pthird[1] = 8;
                pthird[2] = n3;
                mthird[0] = 5;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = -5;
                pmthird[1] = 9;
                pmthird[2] = 0;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == false && checkBox25.Checked == false && checkBox26.Checked == false && checkBox27.Checked == true && checkBox20.Checked == false)//7
            {
                third = 7;
                pthird[0] = -7;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 4;
                pmthird[1] = 11;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == true && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == false)//8
            {
                third = 8;
                pthird[0] = -8;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = 0;
                mthird[1] = 6;
                mthird[2] = 9;
                mthird[3] = n3;
                pmthird[0] = 0;
                pmthird[1] = -6;
                pmthird[2] = -9;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == false && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == false)//9
            {
                third = 9;
                pthird[0] = -9;
                pthird[1] = 8;
                pthird[2] = n3;
                mthird[0] = 5;
                mthird[1] = 3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 0;
                pmthird[1] = 6;
                pmthird[2] = -5;
                pmthird[3] = -3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == false && checkBox25.Checked == true && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == false)//0
            {
                third = 0;
                pthird[0] = 0;
                pthird[1] = 8;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 6;
                pmthird[1] = 9;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            //最初マイナス
            else if (checkBox21.Checked == false && checkBox22.Checked == false && checkBox23.Checked == true && checkBox24.Checked == false && checkBox25.Checked == false && checkBox26.Checked == false && checkBox27.Checked == true && checkBox20.Checked == true) //-1
            {
                third = -1;
                pthird[0] = 1;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = 1;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = n3;
                pmthird[1] = n3;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == false && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == true && checkBox26.Checked == true && checkBox27.Checked == false && checkBox20.Checked == true)//-2
            {
                third = -2;
                pthird[0] = 2;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = 2;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = -3;
                pmthird[1] = n3;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == false && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == false && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == true)//-3
            {
                third = -3;
                pthird[0] = 3;
                pthird[1] = -9;
                pthird[2] = n3;
                mthird[0] = 3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = -2;
                pmthird[1] = -5;
                pmthird[2] = 9;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == false && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == false && checkBox26.Checked == false && checkBox27.Checked == true && checkBox20.Checked == true)//-4
            {
                third = -4;
                pthird[0] = 4;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = 4;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = -7;
                pmthird[1] = -11;
                pmthird[2] = 0;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == false && checkBox24.Checked == true && checkBox25.Checked == false && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == true)//-5
            {
                third = -5;
                pthird[0] = 5;
                pthird[1] = -6;
                pthird[2] = -9;
                mthird[0] = 5;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = -3;
                pmthird[1] = 6;
                pmthird[2] = 9;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == false && checkBox24.Checked == true && checkBox25.Checked == true && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == true)//-6
            {
                third = -6;
                pthird[0] = -8;
                pthird[1] = 6;
                pthird[2] = n3;
                mthird[0] = -5;
                mthird[1] = 6;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 5;
                pmthird[1] = -9;
                pmthird[2] = 0;
                pmthird[3] = 8;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == false && checkBox25.Checked == false && checkBox26.Checked == false && checkBox27.Checked == true && checkBox20.Checked == true)//-7
            {
                third = -7;
                pthird[0] = 7;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = n3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = -4;
                pmthird[1] = -7;
                pmthird[2] = n3;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == true && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == true)//-8
            {
                third = -8;
                pthird[0] = 8;
                pthird[1] = n3;
                pthird[2] = n3;
                mthird[0] = 0;
                mthird[1] = -6;
                mthird[2] = -9;
                mthird[3] = 0;
                pmthird[0] = 0;
                pmthird[1] = 6;
                pmthird[2] = 9;
                pmthird[3] = n3;
                pmthird[4] = n3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == true && checkBox25.Checked == false && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == true)//-9
            {
                third = -9;
                pthird[0] = -9;
                pthird[1] = -8;
                pthird[2] = n3;
                mthird[0] = -5;
                mthird[1] = -3;
                mthird[2] = n3;
                mthird[3] = n3;
                pmthird[0] = 0;
                pmthird[1] = -6;
                pmthird[2] = 5;
                pmthird[3] = 8;
                pmthird[4] = -3;
            }
            else if (checkBox21.Checked == true && checkBox22.Checked == true && checkBox23.Checked == true && checkBox24.Checked == false && checkBox25.Checked == true && checkBox26.Checked == true && checkBox27.Checked == true && checkBox20.Checked == true)//-0
            {
                third = 0;
                pthird[0] = 0;
                pthird[1] = -8;
                pthird[2] = n3;
                mthird[0] = n3;
                mthird[1] = n3;
                mfirst[2] = n3;
                mthird[3] = n3;
                pmthird[0] = -6;
                pmthird[1] = -9;
                pmthird[2] = 8;
                pmthird[3] = n3;
                pmfirst[4] = n;
            }
            else
            {

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.Gainsboro;
            p = 0;
            a = -1;
            b = 0;
            Console.WriteLine(first);
            Console.WriteLine(second);
            Console.WriteLine(third);
            Array.Resize(ref answer1, 0);
            Array.Resize(ref answer2, 0);
            Array.Resize(ref answer3, 0);
            Array.Resize(ref answerp1, 0);
            Array.Resize(ref answerp2, 0);
            Array.Resize(ref hanbetu, 0);
            for (int i = 0; i < pfirst.Length; i++)
            {
                for (int j = 0; j < msecond.Length; j++)
                {
                    if (pfirst[i] + msecond[j] == third)
                    {
                        a++;
                        b = 1;
                        Array.Resize(ref answer1, answer1.Length + 1);
                        Array.Resize(ref answer2, answer2.Length + 1);
                        Array.Resize(ref answer3, answer3.Length + 1);
                        Array.Resize(ref answerp1, answerp1.Length + 1);
                        Array.Resize(ref answerp2, answerp2.Length + 1);
                        Array.Resize(ref hanbetu, hanbetu.Length + 1);
                        answer1[a] = pfirst[i];
                        answer2[a] = msecond[j];
                        answer3[a] = third;
                        answerp2[a] = false;
                        hanbetu[a] = false;
                        if (pfirst[i] >= 0 && first <= 0 )
                            {
                            answerp1[a] = true; 
                        }
                        else
                        {
                            answerp1[a] = false;
                        }
                        Console.WriteLine(pfirst[i] + "+" + msecond[j] + "=" + third);
                       
                    }
                }
            }

            for (int i = 0; i < mfirst.Length; i++)
            {
                for (int j = 0; j < psecond.Length; j++)
                {
                    if (mfirst[i] + psecond[j] == third)
                    {
                        a++;
                        Array.Resize(ref answer1, answer1.Length + 1);
                        Array.Resize(ref answer2, answer2.Length + 1);
                        Array.Resize(ref answer3, answer3.Length + 1);
                        Array.Resize(ref answerp1, answerp1.Length + 1);
                        Array.Resize(ref answerp2, answerp2.Length + 1);
                        Array.Resize(ref hanbetu, hanbetu.Length + 1);
                        answer1[a] = mfirst[i];
                        answer2[a] = psecond[j];
                        answer3[a] = third;
                        answerp1[a] = false;
                        answerp2[a] = false;
                        hanbetu[a] = false;
                        Console.WriteLine(mfirst[i] + "+" + psecond[j] + "=" + third);

                    }
                }
            }

            for (int i = 0; i < pfirst.Length; i++)
            {
                for (int j = 0; j < mthird.Length; j++)
                {
                    if (pfirst[i] + second == mthird[j])
                    {
                        a++;
                        Array.Resize(ref answer1, answer1.Length + 1);
                        Array.Resize(ref answer2, answer2.Length + 1);
                        Array.Resize(ref answer3, answer3.Length + 1);
                        Array.Resize(ref answerp1, answerp1.Length + 1);
                        Array.Resize(ref answerp2, answerp2.Length + 1);
                        Array.Resize(ref hanbetu, hanbetu.Length + 1);
                        answer1[a] = pfirst[i];
                        answer2[a] = second;
                        answer3[a] = mthird[j];
                        answerp2[a] = false;
                        hanbetu[a] = false;
                        if (pfirst[i] >= 0 && first <= 0)
                        {
                            answerp1[a] = true;
                        }
                        else
                        {
                            answerp1[a] = false;
                        }
                        Console.WriteLine(pfirst[i] + "+" + second + "=" + mthird[j]);

                    }
                }
            }

            for (int i = 0; i < mfirst.Length; i++)
            {
                for (int j = 0; j < pthird.Length; j++)
                {
                    if (mfirst[i] + second == pthird[j])
                    {
                        a++;
                        Array.Resize(ref answer1, answer1.Length + 1);
                        Array.Resize(ref answer2, answer2.Length + 1);
                        Array.Resize(ref answer3, answer3.Length + 1);
                        Array.Resize(ref answerp1, answerp1.Length + 1);
                        Array.Resize(ref answerp2, answerp2.Length + 1);
                        Array.Resize(ref hanbetu, hanbetu.Length + 1);
                        answer1[a] = mfirst[i];
                        answer2[a] = second;
                        answer3[a] = pthird[j];
                        answerp1[a] = false;
                        hanbetu[a] = false;
                        Console.WriteLine(mfirst[i] + "+" + second + "=" + pthird[j]);
                        if (pthird[j] >= 0 && third <= 0)
                        {
                            answerp2[a] = true;
                        }
                        else
                        {
                            answerp2[a] = false;
                        }
                    }
                }
            }

            for (int i = 0; i < psecond.Length; i++)
            {
                for (int j = 0; j < mthird.Length; j++)
                {
                    if (first + psecond[i] == mthird[j])
                    {
                        a++;
                        Array.Resize(ref answer1, answer1.Length + 1);
                        Array.Resize(ref answer2, answer2.Length + 1);
                        Array.Resize(ref answer3, answer3.Length + 1);
                        Array.Resize(ref answerp1, answerp1.Length + 1);
                        Array.Resize(ref answerp2, answerp2.Length + 1);
                        Array.Resize(ref hanbetu, hanbetu.Length + 1);
                        answer1[a] = first;
                        answer2[a] = psecond[i];
                        answer3[a] = mthird[j];
                        answerp1[a] = false;
                        answerp2[a] = false;
                        hanbetu[a] = false;
                        Console.WriteLine(first + "+" + psecond[i] + "=" + mthird[j]);


                    }
                }
            }

            for (int i = 0; i < msecond.Length; i++)
            {
                for (int j = 0; j < pthird.Length; j++)
                {
                    if (first + msecond[i] == pthird[j])
                    {
                        a++;
                        Array.Resize(ref answer1, answer1.Length + 1);
                        Array.Resize(ref answer2, answer2.Length + 1);
                        Array.Resize(ref answer3, answer3.Length + 1);
                        Array.Resize(ref answerp1, answerp1.Length + 1);
                        Array.Resize(ref answerp2, answerp2.Length + 1);
                        Array.Resize(ref hanbetu, hanbetu.Length + 1);
                        answer1[a] = first;
                        answer2[a] = msecond[i];
                        answer3[a] = pthird[j];
                        answerp1[a] = false;
                        hanbetu[a] = false;
                        if (pthird[j] >= 0 && third <= 0)
                        {
                            answerp2[a] = true;
                        }
                        else
                        {
                            answerp2[a] = false;
                        }
                        Console.WriteLine(first + "+" + msecond[i] + "=" + pthird[j]);
                    }
                }
            }
            for ( int i = 0;i < pmfirst.Length; i++)
            {
                if (pmfirst[i] + second == third)
                {
                    a++;
                    Array.Resize(ref answer1, answer1.Length + 1);
                    Array.Resize(ref answer2, answer2.Length + 1);
                    Array.Resize(ref answer3, answer3.Length + 1);
                    Array.Resize(ref answerp1, answerp1.Length + 1);
                    Array.Resize(ref answerp2, answerp2.Length + 1);
                    Array.Resize(ref hanbetu, hanbetu.Length + 1);
                    answer1[a] = pmfirst[i];
                    answer2[a] = second;
                    answer3[a] = third;
                    answerp2[a] = false;
                    hanbetu[a] = true;
                    Console.WriteLine(pmfirst[i] + "+" + second + "=" + third);
                    if (first < 0 && pmfirst[i] >= 0)
                    {
                        if ((first == -3 && pmfirst[i] == 9) || (first == -5 && pmfirst[i] == 6) || (first == -5 && pmfirst[i] == 9) || (first == -6 && pmfirst[i] == 8) || (first == -9 && pmfirst[i] == 8))
                        {
                            answerp1[a] = false;
                        }
                        else
                        {
                            answerp1[a] = true;
                        }
                    }
                    else
                    {
                        answerp1[a] = false;
                    }
                }
            }

            for (int i = 0; i < pmsecond.Length; i++)
            {
                if (first + pmsecond[i] == third)
                {
                    a++;
                    Array.Resize(ref answer1, answer1.Length + 1);
                    Array.Resize(ref answer2, answer2.Length + 1);
                    Array.Resize(ref answer3, answer3.Length + 1);
                    Array.Resize(ref answerp1, answerp1.Length + 1);
                    Array.Resize(ref answerp2, answerp2.Length + 1);
                    Array.Resize(ref hanbetu, hanbetu.Length + 1);
                    answer1[a] = first;
                    answer2[a] = pmsecond[i];
                    answer3[a] = third;
                    answerp1[a] = false;
                    answerp2[a] = false;
                    hanbetu[a] = true;
                    Console.WriteLine(first + "+" + pmsecond[i] + "=" + third);
                }
            }

            for (int i = 0; i < pmthird.Length; i++)
            {
                if (first + second == pmthird[i])
                {
                    a++;
                    Array.Resize(ref answer1, answer1.Length + 1);
                    Array.Resize(ref answer2, answer2.Length + 1);
                    Array.Resize(ref answer3, answer3.Length + 1);
                    Array.Resize(ref answerp1, answerp1.Length + 1);
                    Array.Resize(ref answerp2, answerp2.Length + 1);
                    Array.Resize(ref hanbetu, hanbetu.Length + 1);
                    answer1[a] = first;
                    answer2[a] = second;
                    answer3[a] = pmthird[i];
                    answerp1[a] = false;
                    hanbetu[a] = true;
                    if (third < 0 && pmthird[i] >= 0)
                    {
                        if ((third == -3 && pmthird[i] == 9) || (third == -5 && pmthird[i] == 6) || (third == -5 && pmthird[i] == 9) || (third == -6 && pmthird[i] == 8) || (third == -9 && pmthird[i] == 8))
                        {
                            answerp2[a] = false;
                        }
                        else
                        {
                            answerp2[a] = true;
                        }
                    }
                    else
                    {
                        answerp2[a] = false;
                    }
                    Console.WriteLine(first + "+" + second + "=" + pmthird[i]);
                }
            }
            if(checkBox9.Checked == true && checkBox8.Checked == false && first == -second - third)
            {
                a++;
                Array.Resize(ref answer1, answer1.Length + 1);
                Array.Resize(ref answer2, answer2.Length + 1);
                Array.Resize(ref answer3, answer3.Length + 1);
                Array.Resize(ref answerp1, answerp1.Length + 1);
                Array.Resize(ref answerp2, answerp2.Length + 1);
                Array.Resize(ref hanbetu, hanbetu.Length + 1);
                answer1[a] = first;
                answer2[a] = second;
                answer3[a] = third;
                answerp1[a] = false;
                answerp2[a] = false;
                hanbetu[a] = true;
                Console.WriteLine(first + "=" + -second + "-" + third);
            }

            Console.WriteLine("問題は" + first + "+" + second + "=" + third);
            for (int i = 0;i<answer1.Length;i++)
            {
                Console.WriteLine("答えは"+ answerp1[i] + answer1[i] + "+" + answer2[i] + "=" + answerp2[i] + answer3[i]);
            }
            label1.Text = "解の数は" +( a + 1);
            if (a == -1) 
            {
                Console.WriteLine("解なし");
                checkBox28.Checked = true;
                checkBox29.Checked = true;
                checkBox30.Checked = true;
                checkBox31.Checked = false;
                checkBox32.Checked = false;
                checkBox33.Checked = false;
                checkBox34.Checked = true;
                checkBox35.Checked = true;
                checkBox36.Checked = true;
                checkBox37.Checked = false;
                checkBox38.Checked = false;
                checkBox39.Checked = false;
                checkBox40.Checked = false;
                checkBox41.Checked = true;
                checkBox42.Checked = true;
                checkBox43.Checked = true;
                checkBox44.Checked = true;
                checkBox45.Checked = true;
                checkBox46.Checked = true;
                checkBox47.Checked = false;
                checkBox48.Checked = false;
                checkBox49.Checked = false;
                checkBox50.Checked = true;
                checkBox51.Checked = true;
                checkBox52.Checked = true;
                checkBox53.Checked = false;
                checkBox54.Checked = false;
                checkBox55.Checked = false;
                checkBox56.Checked = false;
                label2.Text = "答えなし";
            }
            if (a != -1)
            {
                //Console.WriteLine("余り"+0 % 2);
                Console.WriteLine(p % answer1.Length);
                Console.WriteLine(p % answer1.Length);
                //表示

                checkBox28.Checked = false;
                checkBox29.Checked = false;
                checkBox30.Checked = false;
                checkBox31.Checked = false;
                checkBox32.Checked = false;
                checkBox33.Checked = false;
                checkBox34.Checked = false;
                checkBox35.Checked = false;
                checkBox36.Checked = false;
                checkBox37.Checked = false;
                checkBox38.Checked = false;
                checkBox39.Checked = false;
                checkBox40.Checked = false;
                checkBox41.Checked = false;
                checkBox42.Checked = false;
                checkBox43.Checked = false;
                checkBox44.Checked = false;
                checkBox45.Checked = false;
                checkBox46.Checked = false;
                checkBox47.Checked = false;
                checkBox48.Checked = false;
                checkBox49.Checked = false;
                checkBox50.Checked = false;
                checkBox51.Checked = false;
                checkBox52.Checked = false;
                checkBox53.Checked = false;
                checkBox54.Checked = false;
                checkBox55.Checked = false;
                checkBox56.Checked = false;
                checkBox57.Checked = false;

                if (answer1[p % answer1.Length] == 0)
                {
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox44.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;

                }
                if (answer1[p % answer1.Length] == 1)
                {
                    checkBox34.Checked = true;
                    checkBox50.Checked = true;
                }
                if (answer1[p % answer1.Length] == 2)
                {
                    checkBox31.Checked = true;
                    checkBox41.Checked = true;
                    checkBox34.Checked = true;
                    checkBox44.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == 3)
                {
                    checkBox31.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == 4)
                {
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox50.Checked = true;
                }
                if (answer1[p % answer1.Length] == 5)
                {
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox41.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == 6)
                {
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox41.Checked = true;
                    checkBox44.Checked = true;
                    checkBox47.Checked = true;
                    checkBox50.Checked = true;
                }
                if (answer1[p % answer1.Length] == 7)
                {
                    checkBox28.Checked = true;
                    checkBox31.Checked = true;
                    checkBox34.Checked = true;
                    checkBox50.Checked = true;
                }
                if (answer1[p % answer1.Length] == 8)
                {
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox44.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == 9)
                {
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }

                if (answer1[p % answer1.Length] == 0)
                {
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox44.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == 11)
                {
                    checkBox28.Checked = true;
                    checkBox44.Checked = true;
                    checkBox34.Checked = true;
                    checkBox50.Checked = true;
                }
                //-0
                if ((answer1[p % answer1.Length] == 0) && (first == -8 || first == -6 || first == -9 || (hanbetu[p] == true && first == 8)))
                {
                    checkBox37.Checked = true;
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox44.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == -1)
                {
                    checkBox37.Checked = true;
                    checkBox34.Checked = true;
                    checkBox50.Checked = true;
                }
                if (answer1[p % answer1.Length] == -2)
                {
                    checkBox37.Checked = true;
                    checkBox31.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox44.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == -3)
                {
                    checkBox37.Checked = true;
                    checkBox31.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == -4)
                {
                    checkBox37.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox50.Checked = true;
                }
                if (answer1[p % answer1.Length] == -5)
                {
                    checkBox37.Checked = true;
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox41.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == -6)
                {
                    checkBox37.Checked = true;
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox41.Checked = true;
                    checkBox44.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == -7)
                {
                    checkBox37.Checked = true;
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox50.Checked = true;
                }
                if (answer1[p % answer1.Length] == -8)
                {
                    checkBox37.Checked = true;
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox44.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == -9)
                {
                    checkBox37.Checked = true;
                    checkBox31.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox41.Checked = true;
                    checkBox50.Checked = true;
                    checkBox47.Checked = true;
                }
                if (answer1[p % answer1.Length] == -11)
                {
                    checkBox37.Checked = true;
                    checkBox44.Checked = true;
                    checkBox28.Checked = true;
                    checkBox34.Checked = true;
                    checkBox50.Checked = true;
                }
                if (answer2[p % answer1.Length] == 1)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox36.Checked = true;
                    checkBox52.Checked = true;
                }
                if (answer2[p % answer1.Length] == 2)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox33.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox46.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == 3)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox33.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == 4)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox52.Checked = true;
                }
                if (answer2[p % answer1.Length] == 5)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox43.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == 6)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox43.Checked = true;
                    checkBox46.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == 7)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox52.Checked = true;
                }
                if (answer2[p % answer1.Length] == 8)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox46.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == 9)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == 0)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox46.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == 11)
                {
                    checkBox54.Checked = true;
                    checkBox53.Checked = true;
                    checkBox46.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox52.Checked = true;
                }
                //-0
                if (answer2[p % answer1.Length] == 0 && (second == -8 || second == -6 || second == -9 || (hanbetu[p] == true && second == 8) || b == 1))
                {
                    checkBox54.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox46.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                    checkBox53.Checked = false;
                }
                if (answer2[p % answer1.Length] == -1)
                {
                    checkBox54.Checked = true;
                    checkBox36.Checked = true;
                    checkBox52.Checked = true;
                }
                if (answer2[p % answer1.Length] == -2)
                {
                    checkBox54.Checked = true;
                    checkBox33.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox46.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == -3)
                {
                    checkBox54.Checked = true;
                    checkBox33.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == -4)
                {
                    checkBox54.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox52.Checked = true;
                }
                if (answer2[p % answer1.Length] == -5)
                {
                    checkBox54.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox43.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == -6)
                {
                    checkBox54.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox43.Checked = true;
                    checkBox46.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == -7)
                {
                    checkBox54.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox52.Checked = true;
                }
                if (answer2[p % answer1.Length] == -8)
                {
                    checkBox54.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox46.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == -9)
                {
                    checkBox54.Checked = true;
                    checkBox33.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox43.Checked = true;
                    checkBox52.Checked = true;
                    checkBox49.Checked = true;
                }
                if (answer2[p % answer1.Length] == -11)
                {
                    checkBox54.Checked = true;
                    checkBox46.Checked = true;
                    checkBox30.Checked = true;
                    checkBox36.Checked = true;
                    checkBox52.Checked = true;
                }
                if (answer3[p % answer3.Length] == 1)
                {
                    checkBox35.Checked = true;
                    checkBox51.Checked = true;
                }
                if (answer3[p % answer3.Length] == 2)
                {
                    checkBox32.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox45.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == 3)
                {
                    checkBox32.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == 4)
                {
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox51.Checked = true;
                }
                if (answer3[p % answer3.Length] == 5)
                {
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox42.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == 6)
                {
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox42.Checked = true;
                    checkBox45.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == 7)
                {
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox51.Checked = true;
                }
                if (answer3[p % answer3.Length] == 8)
                {
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox45.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == 9)
                {
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == 0)
                {
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox45.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == 11)
                {
                    checkBox45.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox51.Checked = true;
                }

                if (answer3[p % answer3.Length] == -1)
                {
                    checkBox38.Checked = true;
                    checkBox35.Checked = true;
                    checkBox51.Checked = true;
                }
                if (answer3[p % answer3.Length] == -2)
                {
                    checkBox38.Checked = true;
                    checkBox32.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox45.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == -3)
                {
                    checkBox38.Checked = true;
                    checkBox32.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == -4)
                {
                    checkBox38.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox51.Checked = true;
                }
                if (answer3[p % answer3.Length] == -5)
                {
                    checkBox38.Checked = true;
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox42.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == -6)
                {
                    checkBox38.Checked = true;
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox42.Checked = true;
                    checkBox45.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == -7)
                {
                    checkBox38.Checked = true;
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox51.Checked = true;
                }
                if (answer3[p % answer3.Length] == -8)
                {
                    checkBox38.Checked = true;
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox45.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == -9)
                {
                    checkBox38.Checked = true;
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox42.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                }
                if (answer3[p % answer3.Length] == -11)
                {
                    checkBox38.Checked = true;
                    checkBox45.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox51.Checked = true;
                }
                checkBox40.Checked = true;
                checkBox39.Checked = true;
                if (answerp1[p % answer1.Length] == true)
                {
                    checkBox37.Checked = true;
                    checkBox57.Checked = true;
                }
                if (answerp2[p % answer3.Length] == true)
                {
                    checkBox38.Checked = true;
                    checkBox55.Checked = true;
                }
                if (p % answer3.Length == answer3.Length - 1 && checkBox9.Checked == true && checkBox8.Checked == false && first == -second - third)
                {
                    checkBox56.Checked = true;
                    checkBox39.Checked = false;
                }
                //-0
                if (answer3[p % answer3.Length] == 0 && (third == -8 || third == -6 || third == -9 || (hanbetu[p % answer3.Length] == true && third == 8)) || answer3[p % answer3.Length] == 0 && third == 0 && first - second == 0)
                {
                    checkBox38.Checked = true;
                    checkBox32.Checked = true;
                    checkBox29.Checked = true;
                    checkBox35.Checked = true;
                    checkBox45.Checked = true;
                    checkBox51.Checked = true;
                    checkBox48.Checked = true;
                    checkBox55.Checked = false;
                    Console.WriteLine("wewew");
                }
                label2.Text = "解答" + ((p % answer3.Length) + 1) + "/" + (answer1.Length);

            }
        }
        

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
           /* if (checkBox9.Checked == true)
            {
                checkBox9.BackColor = Color.Red;
            }
            else
            {
                checkBox9.BackColor = Color.White;
            }*/
        }

        private void button2_Click(object sender, EventArgs e)
        {
            a = -1;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;
            checkBox8.Checked = false;
            checkBox9.Checked = false;
            checkBox10.Checked = false;
            checkBox11.Checked = false;
                checkBox12.Checked = false;
            checkBox13.Checked = false; 
                checkBox14.Checked = false;
                checkBox15.Checked = false;
                checkBox16.Checked = false;
                checkBox17.Checked = false;
                checkBox18.Checked = false;
                checkBox19.Checked = false;
                checkBox20.Checked = false;

            checkBox21.Checked = false; 
            checkBox22.Checked = false; 
                checkBox23.Checked = false;
            checkBox24.Checked = false;
            checkBox25.Checked = false;
                checkBox26.Checked = false;
            checkBox27.Checked = false;


        }

        private void button4_Click(object sender, EventArgs e)
        {
            p++;
            //表示
            checkBox28.Checked = false;
            checkBox29.Checked = false;
            checkBox30.Checked = false;
            checkBox31.Checked = false;
            checkBox32.Checked = false;
            checkBox33.Checked = false;
            checkBox34.Checked = false;
            checkBox35.Checked = false;
            checkBox36.Checked = false;
            checkBox37.Checked = false;
            checkBox38.Checked = false;
            checkBox39.Checked = false;
            checkBox40.Checked = false;
            checkBox41.Checked = false;
            checkBox42.Checked = false;
            checkBox43.Checked = false;
            checkBox44.Checked = false;
            checkBox45.Checked = false;
            checkBox46.Checked = false;
            checkBox47.Checked = false;
            checkBox48.Checked = false;
            checkBox49.Checked = false;
            checkBox50.Checked = false;
            checkBox51.Checked = false;
            checkBox52.Checked = false;
            checkBox53.Checked = false;
            checkBox54.Checked = false;
            checkBox55.Checked = false;
            checkBox56.Checked = false;
            checkBox57.Checked = false;

            if (answer1[p % answer1.Length] == 0)
            {
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox44.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;

            }
            if (answer1[p % answer1.Length] == 1)
            {
                checkBox34.Checked = true;
                checkBox50.Checked = true;
            }
            if (answer1[p % answer1.Length] == 2)
            {
                checkBox31.Checked = true;
                checkBox41.Checked = true;
                checkBox34.Checked = true;
                checkBox44.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == 3)
            {
                checkBox31.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == 4)
            {
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox50.Checked = true;
            }
            if (answer1[p % answer1.Length] == 5)
            {
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox41.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == 6)
            {
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox41.Checked = true;
                checkBox44.Checked = true;
                checkBox47.Checked = true;
                checkBox50.Checked = true;
            }
            if (answer1[p % answer1.Length] == 7)
            {
                checkBox28.Checked = true;
                checkBox31.Checked = true;
                checkBox34.Checked = true;
                checkBox50.Checked = true;
            }
            if (answer1[p % answer1.Length] == 8)
            {
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox44.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == 9)
            {
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == 0)
            {
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox44.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == 11)
            {
                checkBox28.Checked = true;
                checkBox44.Checked = true;
                checkBox34.Checked = true;
                checkBox50.Checked = true;
            }
            //-0
            if (answer1[p % answer1.Length] == 0 && (first == -8 || first == -6 || first == -9 || (hanbetu[p % answer1.Length] == true && first == 8)))
            {
                checkBox37.Checked = true;
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox44.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == -1)
            {
                checkBox37.Checked = true;
                checkBox34.Checked = true;
                checkBox50.Checked = true;
            }
            if (answer1[p % answer1.Length] == -2)
            {
                checkBox37.Checked = true;
                checkBox31.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox44.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == -3)
            {
                checkBox37.Checked = true;
                checkBox31.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == -4)
            {
                checkBox37.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox50.Checked = true;
            }
            if (answer1[p % answer1.Length] == -5)
            {
                checkBox37.Checked = true;
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox41.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == -6)
            {
                checkBox37.Checked = true;
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox41.Checked = true;
                checkBox44.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == -7)
            {
                checkBox37.Checked = true;
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox50.Checked = true;
            }
            if (answer1[p % answer1.Length] == -8)
            {
                checkBox37.Checked = true;
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox44.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == -9)
            {
                checkBox37.Checked = true;
                checkBox31.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox41.Checked = true;
                checkBox50.Checked = true;
                checkBox47.Checked = true;
            }
            if (answer1[p % answer1.Length] == -11)
            {
                checkBox37.Checked = true;
                checkBox44.Checked = true;
                checkBox28.Checked = true;
                checkBox34.Checked = true;
                checkBox50.Checked = true;
            }
            if (answer2[p % answer1.Length] == 1)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox36.Checked = true;
                checkBox52.Checked = true;
            }
            if (answer2[p % answer1.Length] == 2)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox33.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox46.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == 3)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox33.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == 4)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox52.Checked = true;
            }
            if (answer2[p % answer1.Length] == 5)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox43.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == 6)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox43.Checked = true;
                checkBox46.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == 7)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox52.Checked = true;
            }
            if (answer2[p % answer1.Length] == 8)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox46.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == 9)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == 0)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox46.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == 11)
            {
                checkBox54.Checked = true;
                checkBox53.Checked = true;
                checkBox46.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox52.Checked = true;
            }
            //-0
            if (answer2[p % answer1.Length] == 0 && (second == -8 || second == -6 || second == -9 || (hanbetu[p % answer1.Length] == true && second == 8) || b == 1))
            {
                checkBox54.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox46.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
                checkBox53.Checked = false;
            }
            if (answer2[p % answer1.Length] == -1)
            {
                checkBox54.Checked = true;
                checkBox36.Checked = true;
                checkBox52.Checked = true;
            }
            if (answer2[p % answer1.Length] == -2)
            {
                checkBox54.Checked = true;
                checkBox33.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox46.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == -3)
            {
                checkBox54.Checked = true;
                checkBox33.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == -4)
            {
                checkBox54.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox52.Checked = true;
            }
            if (answer2[p % answer1.Length] == -5)
            {
                checkBox54.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox43.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == -6)
            {
                checkBox54.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox43.Checked = true;
                checkBox46.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == -7)
            {
                checkBox54.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox52.Checked = true;
            }
            if (answer2[p % answer1.Length] == -8)
            {
                checkBox54.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox46.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == -9)
            {
                checkBox54.Checked = true;
                checkBox33.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox43.Checked = true;
                checkBox52.Checked = true;
                checkBox49.Checked = true;
            }
            if (answer2[p % answer1.Length] == -11)
            {
                checkBox54.Checked = true;
                checkBox46.Checked = true;
                checkBox30.Checked = true;
                checkBox36.Checked = true;
                checkBox52.Checked = true;
            }
            if (answer3[p % answer3.Length] == 1)
            {
                checkBox35.Checked = true;
                checkBox51.Checked = true;
            }
            if (answer3[p % answer3.Length] == 2)
            {
                checkBox32.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox45.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == 3)
            {
                checkBox32.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == 4)
            {
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox51.Checked = true;
            }
            if (answer3[p % answer3.Length] == 5)
            {
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox42.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == 6)
            {
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox42.Checked = true;
                checkBox45.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == 7)
            {
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox51.Checked = true;
            }
            if (answer3[p % answer3.Length] == 8)
            {
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox45.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == 9)
            {
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == 0)
            {
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox45.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == 11)
            {
                checkBox45.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox51.Checked = true;
            }

            if (answer3[p % answer3.Length] == -1)
            {
                checkBox38.Checked = true;
                checkBox35.Checked = true;
                checkBox51.Checked = true;
            }
            if (answer3[p % answer3.Length] == -2)
            {
                checkBox38.Checked = true;
                checkBox32.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox45.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == -3)
            {
                checkBox38.Checked = true;
                checkBox32.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == -4)
            {
                checkBox38.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox51.Checked = true;
            }
            if (answer3[p % answer3.Length] == -5)
            {
                checkBox38.Checked = true;
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox42.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == -6)
            {
                checkBox38.Checked = true;
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox42.Checked = true;
                checkBox45.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == -7)
            {
                checkBox38.Checked = true;
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox51.Checked = true;
            }
            if (answer3[p % answer3.Length] == -8)
            {
                checkBox38.Checked = true;
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox45.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == -9)
            {
                checkBox38.Checked = true;
                checkBox32.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox42.Checked = true;
                checkBox51.Checked = true;
                checkBox48.Checked = true;
            }
            if (answer3[p % answer3.Length] == -11)
            {
                checkBox38.Checked = true;
                checkBox45.Checked = true;
                checkBox29.Checked = true;
                checkBox35.Checked = true;
                checkBox51.Checked = true;
            }
            checkBox40.Checked = true;
            checkBox39.Checked = true;
            if (answerp1[p % answer1.Length] == true)
            {
                checkBox37.Checked = true;
                checkBox57.Checked = true;
            }
            if (answerp2[p % answer3.Length] == true)
            {
                checkBox38.Checked = true;
                checkBox55.Checked = true;
            }
            if (p % answer3.Length == answer3.Length - 1 && checkBox9.Checked == true && checkBox8.Checked == false && first == -second - third)
            {
                checkBox56.Checked = true;
                checkBox39.Checked = false;
            }

            Console.WriteLine(p % answer3.Length);
            Console.WriteLine((p % answer3.Length));
            label2.Text = "解答" + ((p % answer3.Length) + 1) + "/" + (answer1.Length);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}