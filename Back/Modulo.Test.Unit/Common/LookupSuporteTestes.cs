using Modulo.Common.Lookups;

namespace Modulo.Test.Unit.Common;

public sealed class LookupSuporteTestes
{
    [Theory]
    [InlineData(MODxSituacao.Ativo, "Ativo")]
    [InlineData(MODxSituacao.Inativo, "Inativo")]
    public void Descricao_MembroComDescription_DevolveODescritivo(MODxSituacao pSituacao, string pEsperado)
        => Assert.Equal(pEsperado, MODxLookupSuporte.Descricao(pSituacao));

    [Fact]
    public void Descricao_ValorForaDoEnum_DevolveONumeroSemFalhar()
        => Assert.Equal("99", MODxLookupSuporte.Descricao((MODxSituacao)99));

    [Fact]
    public void Sigla_MembroSemSigla_DevolveVazioNuncaNull()
        => Assert.Equal(string.Empty, MODxLookupSuporte.Sigla(MODxSituacao.Ativo));
}
