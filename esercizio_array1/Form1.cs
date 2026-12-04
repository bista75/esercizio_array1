using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace esercizio_array1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

       

        private void btn_n8_Click(object sender, EventArgs e)
        {

            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianni", "Zeri Giulio", "Botti Maria" };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            for (int i = 0; i < conti.Length; i++)
            {
                lst_conti.Items.Add(conti[i]);
                lst_nomi.Items.Add(nomi[i]);
                lst_saldi.Items.Add(saldi[i]);
            }
            btn_n8.Enabled = false; 
        }

       

        private void btn_n1_Click(object sender, EventArgs e)
        {

            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianni", "Zeri Giulio", "Botti Maria" };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            //lst_risultati.Items.Clear();
            string contoCercato = txt_n1.Text.Trim();
            bool trovato = false;

            for (int i = 0; i < conti.Length; i++)
            {
                if (conti[i] == contoCercato)
                {
                    if (!lst_risultati.Items.Contains($"{nomi[i]}, {saldi[i]}"))
                    {
                        lst_risultati.Items.Add($"{nomi[i]}, {saldi[i]}");
                        trovato = true;
                    }
                    
                    
                }
                txt_n1.Clear();
                if (!trovato)
                {
                    MessageBox.Show("Attenzione! Non esiste un cliente con questo nome");
                    txt_n1.Clear();
                    return;

                }
                btn_n8.Enabled = false;
               

            }
            lst_risultati.Items.Add("-------------------------");

        }

        private void btn_n2_Click(object sender, EventArgs e)
        {
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianni", "Zeri Giulio", "Botti Maria" };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            //lst_risultati.Items.Clear();
            string nomeCercato = txt_n2.Text.Trim();
            bool trovato = false;

            for (int i = 0; i < nomi.Length; i++)
            {
                if (nomi[i] == nomeCercato)
                {
                    if (!lst_risultati.Items.Contains($"{conti[i]}, {saldi[i]}"))
                    {
                        lst_risultati.Items.Add($"{conti[i]}, {saldi[i]}");
                        trovato = true;
                    }
                }

            }
            txt_n2.Clear();
            if (!trovato)
            {
                MessageBox.Show("Attenzione! Non esiste un cliente con questo nome");
                txt_n1.Clear();
                return;

            }
            btn_n8.Enabled = false;
            lst_risultati.Items.Add("-------------------------");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianni", "Zeri Giulio", "Botti Maria" };

            for (int i = 0; i < nomi.Length; i++)
            {
                if (saldi[i] < 0)
                {
                    lst_risultati.Items.Add(nomi[i]);
                }

            }

            btn_n3.Enabled = false;
            lst_risultati.Items.Add("-------------------------");

        }

        private void btn_n4_Click(object sender, EventArgs e)
        {
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            int max = saldi[0];
            int indicemax = 0;
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianni", "Zeri Giulio", "Botti Maria" };


            for (int i = 0; i < saldi.Length; i++)
            { 
                if (saldi[i] > max)
                {
                    max = saldi[i];
                    indicemax = i;
                   
                }

            }

            lst_risultati.Items.Add(nomi[indicemax]);

            btn_n4.Enabled = false;
            lst_risultati.Items.Add("-------------------------");
        }

        private void btn_n5_Click(object sender, EventArgs e)
        {
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            int totale = 0;
            float media;
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianni", "Zeri Giulio", "Botti Maria" };


            for (int i = 0; i < saldi.Length; i++)
            {
                totale += saldi[i];

            }
            media = (float) totale / saldi.Length;
            lst_risultati.Items.Add(media);
            btn_n5.Enabled = false;
            lst_risultati.Items.Add("-------------------------");
        }

        private void btn_n6_Click(object sender, EventArgs e)
        {
            double[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] nomi = { "Rossi ", "Bianchi", "Belli ", "Dotti", "Merli ", "Zeri", "Botti " };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            string[] nomiCopia = (string[])nomi.Clone();
            double[] saldiCopia = (double[])saldi.Clone();

            // 2. Ordinamento (Bubble Sort / ordinamento ingenuo) per saldo crescente
            for (int i = 0; i < saldiCopia.Length - 1; i++)
            {
                for (int j = i + 1; j < saldiCopia.Length; j++)
                {
                    if (saldiCopia[i] > saldiCopia[j])
                    {
                        // Scambio il saldo
                        double tempSaldo = saldiCopia[i];
                        saldiCopia[i] = saldiCopia[j];
                        saldiCopia[j] = tempSaldo;

                        // Scambio anche il nome corrispondente!
                        string tempNome = nomiCopia[i];
                        nomiCopia[i] = nomiCopia[j];
                        nomiCopia[j] = tempNome;
                    }
                }
            }

            // 3. Stampo i cognomi (e nomi) ormai ordinati
            for (int i = 0; i < nomiCopia.Length; i++)
            {
                lst_risultati.Items.Add(nomiCopia[i]);
            }
            lst_risultati.Items.Add("-------------------------");
            btn_n6.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lst_nomi.SelectedIndex > 0)
            {
                lst_nomi.SelectedIndex--;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lst_nomi.SelectedIndex < lst_nomi.Items.Count -1)
            {
                lst_nomi.SelectedIndex++;
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            int[] saldi = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
            string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianni", "Zeri Giulio", "Botti Maria" };
            string[] conti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
            Random r = new Random();
            int indice = lst_nomi.SelectedIndex;

            if (indice == -1)
            {
                MessageBox.Show("Selezionare un cliente");
                return;
            }
            if (string.IsNullOrWhiteSpace(lst_nomi.Text))
            {
                MessageBox.Show("Inserire un nome valido");
                return;
            }

            string contoN = r.Next(0, 100000).ToString();
            int saldoN = r.Next(-50000, 50001);
            lst_nomi.Items[indice] = txt_nome.Text;
            lst_conti.Items[indice] = contoN;
            lst_saldi.Items[indice] = saldoN.ToString();

           
        }
    }
}
