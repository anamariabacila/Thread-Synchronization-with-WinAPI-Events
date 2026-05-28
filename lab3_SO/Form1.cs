using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3_SO
{
    public partial class Form1 : Form
    {
        IntPtr hThread1 = IntPtr.Zero;//handle catre thread
        IntPtr hThread2 = IntPtr.Zero;
        IntPtr hThread3 = IntPtr.Zero;
        IntPtr ev1, ev2, ev3;
        public Form1()
        {
            InitializeComponent();

            ev1 = WinApiClass.CreateEvent(IntPtr.Zero, false, true, null);//securitate, manual reset, initial state true adica threadul nu se blocheaza, name
            ev2 = WinApiClass.CreateEvent(IntPtr.Zero, false, true, null);
            ev3 = WinApiClass.CreateEvent(IntPtr.Zero, false, true, null);

            CheckForIllegalCrossThreadCalls = false;//flag pentru a putea modifica controalele din threaduri diferite de cel principal

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 1000;

            progressBar2.Minimum = 0;
            progressBar2.Maximum = 1000;

            progressBar3.Minimum = 0;
            progressBar3.Maximum = 1000;

            button1.Text = "Start";
            button2.Text = "Start";
            button3.Text = "Start";
        }
        public uint ThreadFunc1(IntPtr p)
        {
            while (progressBar1.Value < progressBar1.Maximum)
            {
                progressBar1.Value += 1;
                WinApiClass.WaitForSingleObject(ev1, 60);
            }
            return 0;
        }

        public uint ThreadFunc2(IntPtr p)
        {
            while (progressBar2.Value < progressBar2.Maximum)
            {
                progressBar2.Value += 1;
                WinApiClass.WaitForSingleObject(ev2, 20);
            }
            return 0;
        }

        public uint ThreadFunc3(IntPtr p)
        {
            while (progressBar3.Value < progressBar3.Maximum)
            {
                progressBar3.Value += 1;
                WinApiClass.WaitForSingleObject(ev3, 80);
            }
            return 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            uint id;

            if (hThread1 == IntPtr.Zero)//daca threadul nu a fost creat, il cream
            {
                WinApiClass.LPTHREAD_START_ROUTINE t1 =
                    new WinApiClass.LPTHREAD_START_ROUTINE(ThreadFunc1);//t1 va contine adresa functiei care va rula in thread

                hThread1 = (IntPtr)WinApiClass.CreateThread(//creare thread
                    IntPtr.Zero,//pointer catre securitate
                    0,//dimensiune stack
                    t1,//pointer catre functia care va rula in thread
                    IntPtr.Zero,//parametru pentru functia care va rula in thread
                    WinApiClass.ThreadState.RUN,//flag pentru a porni threadul imediat dupa creare 
                    out id);//id-ul threadului creat pe care eu nu l-am mai folosit

                button1.Text = "Suspend";
                return;
            }

            if (button1.Text == "Suspend")
            {
                WinApiClass.SuspendThread(hThread1);
                button1.Text = "Resume";
            }
            else
            {
                WinApiClass.ResumeThread(hThread1);
                button1.Text = "Suspend";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            uint id;

            if (hThread2 == IntPtr.Zero)
            {
                WinApiClass.LPTHREAD_START_ROUTINE t2 =
                    new WinApiClass.LPTHREAD_START_ROUTINE(ThreadFunc2);

                hThread2 = (IntPtr)WinApiClass.CreateThread(
                    IntPtr.Zero,
                    0,
                    t2,
                    IntPtr.Zero,
                    WinApiClass.ThreadState.RUN,
                    out id);

                button2.Text = "Suspend";
                return;
            }

            if (button2.Text == "Suspend")
            {
                WinApiClass.SuspendThread(hThread2);
                button2.Text = "Resume";
            }
            else
            {
                WinApiClass.ResumeThread(hThread2);
                button2.Text = "Suspend";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            uint id;

            if (hThread3 == IntPtr.Zero)
            {
                WinApiClass.LPTHREAD_START_ROUTINE t3 =
                    new WinApiClass.LPTHREAD_START_ROUTINE(ThreadFunc3);

                hThread3 = (IntPtr)WinApiClass.CreateThread(
                    IntPtr.Zero, 0, t3, IntPtr.Zero,
                    WinApiClass.ThreadState.RUN, out id);

                button3.Text = "Suspend";
                return;
            }

            if (button3.Text == "Suspend")
            {
                WinApiClass.SuspendThread(hThread3);
                button3.Text = "Resume";
            }
            else
            {
                WinApiClass.ResumeThread(hThread3);
                button3.Text = "Suspend";
            }
        }
    }
}
