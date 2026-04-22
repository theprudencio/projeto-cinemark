using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Sender
{
    public partial class Form1 : Form
    {
        int poltronas_compradas = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Button[,] btn = new Button[10,20];

            int x = 27;
            int y = 27;

            char fileira = 'A';
            int tab = 0;

            for(int i = 0; i < 10; i++)
            {
                for(int j = 0; j < 20; j++)
                {
                    btn[i,j] = new Button();
                    btn[i, j].Name = $"btn_{fileira}{j + 1}";
                    btn[i, j].Text = $"{fileira}{j + 1}";
                    btn[i, j].TabIndex = tab++;
                    btn[i, j].Location = new System.Drawing.Point(x, y);

                    //Estilização
                    btn[i,j].Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    btn[i, j].Size = new System.Drawing.Size(70, 70);
                    btn[i, j].UseVisualStyleBackColor = true;
                    btn[i, j].FlatStyle = FlatStyle.Flat;
                    btn[i, j].BackColor = Color.YellowGreen;
                    btn[i, j].ForeColor = Color.Green;
                    btn[i, j].FlatAppearance.BorderSize = 0;

                    //Eventos
                    btn[i, j].MouseEnter += new System.EventHandler(btn_MouseEnter);
                    btn[i, j].MouseLeave += new System.EventHandler(btn_MouseLeave);
                    btn[i, j].Click += new System.EventHandler(btn_Click);

                    this.Controls.Add(btn[i, j]);
                    x += 80;
                }

                x = 27;
                y += 80;
                fileira++;
            }
        }

        private void btn_MouseEnter(object sender, EventArgs e)
        {
            Button aux = (Button)sender;

            if (aux.BackColor == Color.YellowGreen)
            {
                aux.ForeColor = Color.GreenYellow;
            }
            else
            {
                aux.ForeColor = Color.OrangeRed;
                aux.BackColor = Color.LightPink;
                aux.FlatAppearance.MouseOverBackColor = aux.BackColor;
            }
        }

        private void btn_MouseLeave(object sender, EventArgs e)
        {
            Button aux = (Button)sender;

            if (aux.BackColor == Color.YellowGreen)
            {
                aux.ForeColor = Color.Green;
            }
            else
            {
                aux.ForeColor = Color.Crimson;
                aux.BackColor = Color.Pink;
                aux.FlatAppearance.MouseOverBackColor = aux.BackColor;
            }

        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button aux = (Button)sender;

            if(aux.BackColor == Color.YellowGreen)
            {
                if (MessageBox.Show("Deseja confirmar?", "Reserva", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    poltronas_compradas++;
                    aux.BackColor = Color.Pink;
                    aux.ForeColor = Color.Crimson;
                    MessageBox.Show($"Poltrona {aux.Text} confirmada com sucesso!!");
                }
            }
            else
            {
                if (MessageBox.Show("Deseja cancelar?", "Reserva", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    poltronas_compradas--;
                    aux.BackColor = Color.YellowGreen;
                    aux.ForeColor = Color.Green;
                    MessageBox.Show($"Poltrona {aux.Text} cancelada com sucesso!!");
                }
            }
        }

        private void btn_Faturar_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Você faturou R$ {poltronas_compradas * 20:F2}");
        }
    }
}
