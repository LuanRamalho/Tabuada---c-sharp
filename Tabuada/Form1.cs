using System;
using System.Drawing;
using System.Windows.Forms;

namespace TabuadaApp
{
    // O formulário principal da aplicação
    public class FormTabuada : Form
    {
        private Label lblTitulo;
        private TextBox txtNumero;
        private Button btnCalcular;
        private ListBox lstResultados;
        private Label lblInstrucao;

        public FormTabuada()
        {
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            // Configurações da Janela
            this.Text = "Tabuada Moderna";
            this.Size = new Size(350, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;

            // Título
            lblTitulo = new Label();
            lblTitulo.Text = "Gerador de Tabuada";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DarkSlateBlue;
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.AutoSize = true;

            // Instrução
            lblInstrucao = new Label();
            lblInstrucao.Text = "Digite um número:";
            lblInstrucao.Location = new Point(25, 65);
            lblInstrucao.AutoSize = true;

            // Campo de Entrada
            txtNumero = new TextBox();
            txtNumero.Location = new Point(25, 85);
            txtNumero.Width = 100;
            txtNumero.Font = new Font("Segoe UI", 12);

            // Botão Calcular
            btnCalcular = new Button();
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(140, 83);
            btnCalcular.Size = new Size(160, 32);
            btnCalcular.BackColor = Color.DarkSlateBlue;
            btnCalcular.ForeColor = Color.White;
            btnCalcular.FlatStyle = FlatStyle.Flat;
            btnCalcular.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCalcular.Click += BtnCalcular_Click; // Evento de clique

            // Lista de Resultados
            lstResultados = new ListBox();
            lstResultados.Location = new Point(25, 130);
            lstResultados.Size = new Size(275, 240);
            lstResultados.Font = new Font("Consolas", 12);
            lstResultados.BorderStyle = BorderStyle.FixedSingle;

            // Adicionando controles ao formulário
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblInstrucao);
            this.Controls.Add(txtNumero);
            this.Controls.Add(btnCalcular);
            this.Controls.Add(lstResultados);
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            lstResultados.Items.Clear(); // Limpa resultados anteriores

            if (int.TryParse(txtNumero.Text, out int numero))
            {
                for (int i = 1; i <= 10; i++)
                {
                    string linha = $"{numero} x {i} = {numero * i}";
                    lstResultados.Items.Add(linha);
                }
            }
            else
            {
                MessageBox.Show("Por favor, insira um número inteiro válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Clear();
                txtNumero.Focus();
            }
        }
    }

    // Ponto de entrada do programa
    static class Program
    {
        [STAThread] // Necessário para Windows Forms rodar corretamente
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormTabuada()); // Inicia o formulário
        }
    }
}