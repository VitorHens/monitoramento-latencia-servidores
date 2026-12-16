 /* *******************************************************************
 * Colegio Técnico Antônio Teixeira Fernandes (Univap)
 * Curso Técnico em Informática - Data de Entrega: 28/05/2026
 * Autores do Projeto: FELIPE GAMEZ SANCHES
 *                     VITOR HENS FERNANDES ANDRADE
 * Turma: 2F
 * Projeto
 * Observação: <colocar se houver>
 * 
 * ProjetoPVB02.cs
 * ************************************************************/  

using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;



namespace ProjetoPVB02
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

			var linhas = dados.Text.Split('\n');
            int totalLinhas = 0;
            double media = 0, somaD = 0;
            double menor = double.PositiveInfinity, maior = double.NegativeInfinity;
            qtd.Content = min.Content = max.Content = med.Content = var.Content = des.Content = "";
            for (int i = 0; i < linhas.Length; i++)
            {
                string texto = linhas[i].Trim();
                if (texto.Length == 0) continue;
                if (!double.TryParse(texto.Replace(',', '.'), System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double n) || !double.IsFinite(n) || n < 0)
                {
                    MessageBox.Show($"Linha {i + 1}: informe uma latência não negativa.");
                    return;
                }
                menor = Math.Min(menor, n);
                maior = Math.Max(maior, n);
                totalLinhas++;
                double delta = n - media;
                media += delta / totalLinhas;
                somaD += delta * (n - media);
            }
            if (totalLinhas < 2)
            {
                MessageBox.Show("Informe pelo menos duas medições para calcular a variância amostral.");
                return;
            }
            double totalV = somaD / (totalLinhas - 1);
            double totalD = Math.Sqrt(totalV);

            qtd.Content = "Quantidade de elementos: " + totalLinhas.ToString("0");
            min.Content = "Valor Mínimo: " + menor.ToString("0.00");
            max.Content = "Valor Máximo: " + maior.ToString("0.00");
            med.Content = "Média Aritmética: " + media.ToString("0.00");
            var.Content = "Variância Amostral: " + totalV.ToString("0.00");
            des.Content = "Desvio Padrão Amostral: " + totalD.ToString("0.00");

		}

 
	}
}