using Microsoft.AspNetCore.Mvc;

namespace Launcher.Configuracao;

/// <summary>
/// Mensagens do ASP.NET para dado que nem chega a ser lido (texto onde se esperava número, JSON quebrado,
/// corpo ausente), em PORTUGUÊS e dizendo o que veio e onde. O padrão do framework é em inglês e genérico
/// ("The value 'abc' is not valid.") — erro mudo para o usuário.
/// </summary>
public static class MensagensDeVinculacao
{
    public static void Aplicar(MvcOptions pOpcoes)
    {
        var m = pOpcoes.ModelBindingMessageProvider;
        m.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para '{campo}'.");
        m.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
        m.SetUnknownValueIsInvalidAccessor(campo => $"O valor informado para '{campo}' não é válido.");
        m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "O valor informado não é válido.");
        m.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
        m.SetValueMustBeANumberAccessor(campo => $"O campo '{campo}' precisa ser um número.");
        m.SetNonPropertyValueMustBeANumberAccessor(() => "O valor precisa ser um número.");
        m.SetValueMustNotBeNullAccessor(valor => $"O valor '{valor}' não pode ser vazio.");
        m.SetMissingBindRequiredValueAccessor(campo => $"O campo '{campo}' é obrigatório e não foi enviado.");
        m.SetMissingKeyOrValueAccessor(() => "Faltou a chave ou o valor de um item enviado.");
        m.SetMissingRequestBodyRequiredValueAccessor(() => "O pedido chegou sem o corpo (JSON) que esta operação exige.");
    }
}
