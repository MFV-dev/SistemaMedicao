using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaMedicao.Domain.Entities;

public class Obra
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string Localizacao { get; set; } = string.Empty;
    public string ResponsavelTecnico { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public List<ItemServico> Itens { get; set; } = new();

    public decimal CalcularProgressoFinanceiro()
    {
        // Soma o valor total medido de todos os itens
        return Itens.Sum(i => i.QuantidadeMedida * i.ValorUnitario);
    }
}

