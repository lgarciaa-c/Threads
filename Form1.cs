using System.Threading;
namespace Threads
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            Thread hilo = new Thread(new ThreadStart(ColorRojo));
            Thread hilo2 = new Thread(new ThreadStart(ColorVerde));
            Thread hilo3 = new Thread(new ThreadStart(ColorAzul));
            hilo.Start();
            hilo2.Start();
            hilo3.Start();
        }
        private void ColorRojo()
        {
            int rojo = 0;
            bool aumentar = true;
            while (true)
            {
                if (aumentar == true)
                {
                    rojo++;
                    if (rojo >= 255)
                    {
                        aumentar = false;
                        rojo = 255;
                    }
                }
                else
                {
                    rojo--;
                    if (rojo <= 0)
                    {
                        aumentar = true;
                        rojo = 0;
                    }
                }
                pcbColor.BackColor = Color.FromArgb(rojo, 0, 0);
                Thread.Sleep(10);
            }
        }

        private void ColorVerde()
        {
            int verde = 0;
            bool aumentar = true;
            while (true)
            {
                if (aumentar == true)
                {
                    verde++;
                    if (verde >= 255)
                    {
                        aumentar = false;
                        verde = 255;
                    }
                }
                else
                {
                    verde--;
                    if (verde <= 0)
                    {
                        aumentar = true;
                        verde = 0;
                    }
                }
                pcb2.BackColor = Color.FromArgb(0, verde, 0);
                Thread.Sleep(10);
            }
        }

        private void ColorAzul()
        {
            int azul = 0;
            bool aumentar = true;
            while (true)
            {
                if (aumentar == true)
                {
                    azul++;
                    if (azul >= 255)
                    {
                        aumentar = false;
                        azul = 255;
                    }
                }
                else
                {
                    azul--;
                    if (azul <= 0)
                    {
                        aumentar = true;
                        azul = 0;
                    }
                }
                pictureBox3.BackColor = Color.FromArgb(0, 0, azul);
                Thread.Sleep(10);
            }
        }
    }
}
}
