using Treinamento.Core.Relatorios.Definicao;
using Treinamento.Core.Test.Unit.Relatorios.Apoio;

namespace Treinamento.Core.Test.Unit.Relatorios;

public sealed class DefinicaoRelatorioTestes
{
    private sealed class Definicao(params ColunaRelatorio<LinhaTeste>[] pColunas) : DefinicaoRelatorio<LinhaTeste>
    {
        public override string Titulo => "Teste";
        public override string NomeArquivo => "teste";
        public override IReadOnlyList<ColunaRelatorio<LinhaTeste>> Colunas => pColunas;
    }

    private static ColunaRelatorio<LinhaTeste> Texto(bool pNoPdf = true) => new() { Titulo = "Nome", Tipo = TipoColuna.Texto, Valor = l => l.Nome, NoPdf = pNoPdf };

    [Fact]
    public void SemColunas_Recusa()
        => Assert.Contains("não tem coluna nenhuma", Assert.Throws<InvalidOperationException>(() => new Definicao().Validar()).Message);

    [Fact]
    public void TotalizarTexto_RecusaDizendoQualColuna()
    {
        var erro = Assert.Throws<InvalidOperationException>(() =>
            new Definicao(new ColunaRelatorio<LinhaTeste> { Titulo = "Nome", Tipo = TipoColuna.Texto, Valor = l => l.Nome, Totalizar = true }).Validar());

        Assert.Contains("'Nome'", erro.Message);
        Assert.Contains("Só Inteiro, Decimal, Moeda e Porcentagem", erro.Message);
    }

    [Fact]
    public void PrimeiraColunaDoPdfTotalizavel_Recusa()
    {
        var erro = Assert.Throws<InvalidOperationException>(() =>
            new Definicao(new ColunaRelatorio<LinhaTeste> { Titulo = "Valor", Tipo = TipoColuna.Moeda, Valor = l => l.Valor, Totalizar = true }, Texto()).Validar());

        Assert.Contains("rótulo do subtotal", erro.Message);
    }

    [Fact]
    public void NenhumaColunaNoPdf_Recusa()
        => Assert.Contains("não tem coluna para o PDF", Assert.Throws<InvalidOperationException>(() => new Definicao(Texto(pNoPdf: false)).Validar()).Message);

    [Fact]
    public void Valida_DefinicaoCorretaPassa()
        => new RelatorioTeste().Validar();
}
