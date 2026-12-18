using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsInput;
using WindowsInput.Native;

namespace AutoClicker
{
    public partial class Form1 : Form
    {
        private bool autoClicking = false;
        private bool autoKeyPressing = false;
        private bool autoFrase = false;
        private bool opção = false;
        private InputSimulator inputSimulator;

        public Form1()
        {
            InitializeComponent();
            inputSimulator = new InputSimulator();
            FillComboBoxWithKeys();
        }

        private void FillComboBoxWithKeys()
        {
            cmbKeyList.Items.Add("1");
            cmbKeyList.Items.Add("2");
            cmbKeyList.Items.Add("3");
            cmbKeyList.Items.Add("4");
            cmbKeyList.Items.Add("5");
            cmbKeyList.Items.Add("6");
            cmbKeyList.Items.Add("7");
            cmbKeyList.Items.Add("8");
            cmbKeyList.Items.Add("9");
            cmbKeyList.Items.Add("0");
            cmbKeyList.Items.Add("-");
            cmbKeyList.Items.Add("=");
            cmbKeyList.Items.Add("Q");
            cmbKeyList.Items.Add("W");
            cmbKeyList.Items.Add("E");
            cmbKeyList.Items.Add("R");
            cmbKeyList.Items.Add("T");
            cmbKeyList.Items.Add("Y");
            cmbKeyList.Items.Add("U");
            cmbKeyList.Items.Add("I");
            cmbKeyList.Items.Add("O");
            cmbKeyList.Items.Add("P");
            cmbKeyList.Items.Add("´");
            cmbKeyList.Items.Add("[");
            cmbKeyList.Items.Add("A");
            cmbKeyList.Items.Add("S");
            cmbKeyList.Items.Add("D");
            cmbKeyList.Items.Add("F");
            cmbKeyList.Items.Add("G");
            cmbKeyList.Items.Add("H");
            cmbKeyList.Items.Add("J");
            cmbKeyList.Items.Add("K");
            cmbKeyList.Items.Add("L");
            cmbKeyList.Items.Add("Ç");
            cmbKeyList.Items.Add("~");
            cmbKeyList.Items.Add("]");
            cmbKeyList.Items.Add("\\");
            cmbKeyList.Items.Add("Z");
            cmbKeyList.Items.Add("X");
            cmbKeyList.Items.Add("C");
            cmbKeyList.Items.Add("V");
            cmbKeyList.Items.Add("B");
            cmbKeyList.Items.Add("N");
            cmbKeyList.Items.Add("M");
            cmbKeyList.Items.Add(",");
            cmbKeyList.Items.Add(".");
            cmbKeyList.Items.Add(";");
            cmbKeyList.Items.Add("/");
            cmbKeyList.Items.Add("ESPAÇO");
            cmbKeyList.Items.Add("ENTER");
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            opção = true;
            if (autoClicking || autoKeyPressing || autoFrase) return; // Impede iniciar várias tarefas simultaneamente
            while (opção)
            {
                if (rbMouse.Checked)
                {
                    autoClicking = true;
                    autoKeyPressing = false;
                    autoFrase = false;
                    rbKey.Checked = false;
                    rbFrase.Checked = false;

                    int intervaloEntreCliques = Convert.ToInt32(txbSegundos.Text); // Intervalo de 1000 milissegundos entre cada clique (1 segundo)

                    await Task.Run(() =>
                    {
                        while (autoClicking)
                        {
                            if (rbKey.Checked)
                            {
                                autoClicking = false;
                                autoKeyPressing = true;
                            }
                            // Realiza o clique do botão esquerdo do mouse
                            inputSimulator.Mouse.LeftButtonClick();

                            Task.Delay(intervaloEntreCliques).Wait(); // Aguarda o intervalo de tempo entre cliques
                                                                      // Adicione mais cliques aqui, se necessário
                        }
                    });
                }
                else if (rbKey.Checked)
                {
                    if (cmbKeyList.SelectedItem == null)
                    {
                        MessageBox.Show("Selecione uma tecla para enviar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    autoKeyPressing = true;
                    autoClicking = false;
                    autoFrase = false;
                    rbMouse.Checked = false;
                    rbFrase.Checked = false;
                    int intervaloEntreTeclas = Convert.ToInt32(txbSegundos.Text); // Intervalo de 1000 milissegundos entre cada tecla (1 segundo)

                    await Task.Run(() =>
                    {
                        while (autoKeyPressing)
                        {
                            if (rbMouse.Checked)
                            {
                                autoKeyPressing = false;
                                autoClicking = true;
                            }
                            SendSelectedKey();

                            Task.Delay(intervaloEntreTeclas).Wait(); // Aguarda o intervalo de tempo entre teclas
                                                                     // Adicione mais teclas aqui, se necessário
                        }
                    });
                }
                else if (rbFrase.Checked) // Usuário selecionou a opção "Frase"
                {
                    if (string.IsNullOrWhiteSpace(txbFrase.Text))
                    {
                        MessageBox.Show("Digite uma frase para enviar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    autoFrase = true;
                    autoKeyPressing = false;
                    autoClicking = false;
                    rbMouse.Checked = false;
                    rbKey.Checked = false;

                    autoKeyPressing = true;
                    int intervaloEntreFrases = Convert.ToInt32(txbSegundos.Text); // Intervalo de 1000 milissegundos entre cada repetição da frase (1 segundo)

                    await Task.Run(async () =>
                    {
                        while (autoKeyPressing)
                        {
                            // Envia a frase completa, caractere por caractere
                            foreach (char character in txbFrase.Text)
                            {
                                SendKeys.SendWait(character.ToString());
                                await Task.Delay(Convert.ToInt32(txbIntervaloLetra.Text)); // Aguarda o intervalo de tempo entre cada letra
                            }

                            await Task.Delay(intervaloEntreFrases); // Aguarda o intervalo de tempo entre repetições da frase
                        }
                    });
                }
                else
                {
                    MessageBox.Show("Selecione uma opção para enviar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    opção = false;
                }
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            opção = false;
            autoClicking = false;
            autoKeyPressing = false;
            autoFrase = false;
        }

        private void SendSelectedKey()
        {
            cmbKeyList.BeginInvoke(new Action(() =>
            {
                if (cmbKeyList.SelectedItem != null)
                {
                    string selectedKey = cmbKeyList.SelectedItem.ToString();

                    if (selectedKey == "ESPAÇO")
                    {
                        SendKeys.SendWait(" ");
                    }
                    else if (selectedKey == "ENTER")
                    {
                        SendKeys.SendWait("{ENTER}");
                    }
                    else
                    {
                        SendKeys.SendWait("{" + selectedKey + "}");
                    }
                }
            }));
        }
    }
}
