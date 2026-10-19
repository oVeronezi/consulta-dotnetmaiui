using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppHotelP1.Models
{
    // Model que simula o pagamento da hospedagem.
    // Regras: dinheiro = 15% de desconto, PIX = 10% de desconto e
    // cartão = até 3x sem acréscimo, de 4 a 7x acréscimo de 10% e de 8 a 12x acréscimo de 12%
    public class CondicaoPagamento
    {
        // valor total da hospedagem (vem da classe Hospedagem), sem desconto nem acréscimo
        public double ValorBase { get; set; }

        string? _forma;
        public string? Forma
        {
            get => _forma;
            set
            {
                // se não escolheu a forma de pagamento, dispara a exception
                if (string.IsNullOrEmpty(value))
                    throw new Exception("Selecione a forma de pagamento");

                _forma = value;
            }
        }

        int _parcelas = 1;
        public int Parcelas
        {
            get => _parcelas;
            set
            {
                // só aceita de 1 a 12 parcelas
                if (value < 1 || value > 12)
                    throw new Exception("O parcelamento deve ser de 1 a 12 vezes");

                _parcelas = value;
            }
        }

        // percentual aplicado sobre o valor base (negativo = desconto, positivo = acréscimo)
        public double Percentual
        {
            get
            {
                if (Forma == "Dinheiro")
                    return -0.15;

                if (Forma == "PIX")
                    return -0.10;

                // a partir daqui a forma é o cartão, então depende das parcelas
                if (Parcelas <= 3)
                    return 0;

                if (Parcelas <= 7)
                    return 0.10;

                return 0.12;
            }
        }

        // percentual sem sinal e em número inteiro, só para exibir na tela (ex.: 15)
        public double PercentualExibicao => Math.Abs(Percentual) * 100;

        // texto que diz se o percentual é desconto ou acréscimo
        public string TipoAjuste
        {
            get
            {
                if (Percentual < 0)
                    return "Desconto";

                if (Percentual > 0)
                    return "Acréscimo";

                return "Sem acréscimo";
            }
        }

        // valor em reais do desconto/acréscimo (sem sinal, para exibir)
        public double ValorAjuste => Math.Abs(ValorBase * Percentual);

        // valor final a pagar (valor base + acréscimo ou - desconto)
        public double ValorFinal => ValorBase + (ValorBase * Percentual);

        // valor de cada parcela (só o cartão divide, as outras formas pagam à vista)
        public double ValorParcela
        {
            get
            {
                if (Forma == "Cartão")
                    return ValorFinal / Parcelas;

                return ValorFinal;
            }
        }
    }
}
