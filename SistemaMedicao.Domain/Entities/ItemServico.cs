using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaMedicao.Domain.Enums;

namespace SistemaMedicao.Domain.Entities;
public class ItemServico
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Descricao { get; set; } = string.Empty;
    public UnidadeMedida Unidade { get; set; }
    public decimal QuantidadeTotal { get; set; }
    public decimal ValorUnitario { get; set; }
    public decimal QuantidadeMedida { get; private set; } // Protegido para controle de saldo

    public decimal SaldoARealizar => QuantidadeTotal - QuantidadeMedida;

    // Método de negócio para adicionar medição com validação (Ponto 9 e 10)
    public void AdicionarMedicao(decimal quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("A quantidade medida deve ser positiva.");

        if (QuantidadeMedida + quantidade > QuantidadeTotal)
            throw new InvalidOperationException("A medição excede o saldo total do item.");

        QuantidadeMedida += quantidade;
    }
}
