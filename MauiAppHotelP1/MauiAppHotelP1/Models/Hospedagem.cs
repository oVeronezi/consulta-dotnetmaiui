using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppHotelP1.Models
{
    // Model com os dados da hospedagem escolhida e o cálculo do valor total
    public class Hospedagem
    {
        // quarto escolhido no Picker (não pode ser nulo)
        Quarto _quarto_selecionado;
        public Quarto QuartoSelecionado
        {
            get => _quarto_selecionado;
            set
            {
                // se o valor for nulo, dispara a exception
                if (value == null)
                    throw new Exception("Faz favor de selecionar um quarto né, fi");

                _quarto_selecionado = value;
            }
        }

        // pelo menos 1 adulto precisa ir
        int _qnt_adultos;
        public int QntAdultos 
        {
            get => _qnt_adultos;
            set
            {
                if (value <= 0) 
                    throw new Exception("Faz favor de colocar quantas gente adulta vai né, fi");

                _qnt_adultos = value;
            }
        }
        // crianças podem ser zero, por isso não tem validação
        public int QntCriancas { get; set; }
        // data de entrada no hotel
        DateTime? _data_checkin;
        public DateTime? DataCheckin 
        {
            get => _data_checkin;
            set
            {
                if (value == null)
                    throw new Exception("Por favor, selecione a data de entrada no hotel");

                _data_checkin = value;
            }
        }
        // data de saída do hotel
        DateTime? _data_checkout;
        public DateTime? DataCheckout 
        {
            get => _data_checkout;
            set
            {
                if (value == null)
                    throw new Exception("Por favor, selecione a data de saída no hotel");

                _data_checkout = value;
            }
        }
        // quantidade de dias da estadia (somente leitura, calculada)
        public int Estadia
        {
            // transforma as datas em valores e subtrai
            get => DataCheckout.Value.Subtract(DataCheckin.Value).Days;
        }
        // valor total da hospedagem: (adultos + crianças) x diárias do quarto x dias de estadia
        public double ValorTotal
        {
            get
            {
                double valor_adultos = QntAdultos * QuartoSelecionado.ValorDiariaAdulto;
                double valor_criancas = QntCriancas * QuartoSelecionado.ValorDiariaCrianca;
                double total = (valor_adultos + valor_criancas) * Estadia;
                return total;
            }
        }
    }
}
