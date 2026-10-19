namespace MauiAppHotelP1.Models
{
    // Model que representa um quarto (suíte) do hotel
    public class Quarto
    {
        // nome que aparece no Picker
        public string Descricao { get; set;  }
        // valor da diária por adulto
        public double ValorDiariaAdulto { get; set; }
        // valor da diária por criança
        public double ValorDiariaCrianca { get; set; }
    }
}
