using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms;

namespace _20Numeros
{
    public partial class Form1 : Form
    {
        private readonly List<int> nums = new List<int>();
        private int? biggest_num = null;
        private int? smallest_num = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNumero.Text, out int num))
            {
                MessageBox.Show("Digite um número válido.");
                return;
            }

            if (num < 0 || num > 100)
            {
                MessageBox.Show("Número fora do intervalo (0-100).");
                return;
            }

            if (biggest_num == null || num > biggest_num) biggest_num = num;
            if (smallest_num == null || num < smallest_num) smallest_num = num;

            nums.Add(num);

            if (nums.Count == 20)
            {
                // Cálculos principais
                int sumAll = nums.Sum();

                string crescente = string.Join(", ", nums.OrderBy(x => x));
                string decrescente = string.Join(", ", nums.OrderByDescending(x => x));

                var counts = nums.GroupBy(x => x)
                                 .ToDictionary(g => g.Key, g => g.Count());

                var repetidosDistintos = counts.Where(kv => kv.Value > 1)
                                               .Select(kv => kv.Key)
                                               .OrderByDescending(x => x)
                                               .ToList();

                int quantRepDistintos = repetidosDistintos.Count;

                // Soma dos repetidos considerando TODAS as ocorrências dos valores que repetem
                int sumRepeatedAll = counts.Where(kv => kv.Value > 1)
                                           .Sum(kv => kv.Key * kv.Value);

                double pctRepetidos = sumAll > 0 ? (sumRepeatedAll * 100.0 / sumAll) : 0.0;

                var contagemDetalhada = counts.Where(kv => kv.Value > 1)
                                              .OrderBy(kv => kv.Key)
                                              .Select(kv => $"Número {kv.Key}: {kv.Value} vez(es)");

                string resultado =
                    $"Sequência original: {string.Join(", ", nums)}\n" +
                    $"Sequência em ordem crescente: {crescente}\n" +
                    $"Sequência em ordem decrescente: {decrescente}\n" +
                    $"Soma total dos números: {sumAll}\n" +
                    $"Maior número: {biggest_num}\n" +
                    $"Menor número: {smallest_num}\n" +
                    $"Números repetidos (distintos): {(quantRepDistintos > 0 ? string.Join(", ", repetidosDistintos) : "Nenhum")}\n" +
                    $"Quantidade de repetidos distintos: {quantRepDistintos}\n" +
                    $"Soma dos repetidos (todas as ocorrências): {sumRepeatedAll}\n" +
                    $"Porcentagem dos repetidos sobre o total: {pctRepetidos:F2}%\n\n" +
                    $"Contagem detalhada:\n{string.Join("\n", contagemDetalhada)}";

                // Abre a tela de resultados (texto + gráficos)
                FormResultados tela = new FormResultados(resultado, nums);
                tela.Show();
            }

            txtNumero.Clear();
            txtNumero.Focus();
        }
    }
}
