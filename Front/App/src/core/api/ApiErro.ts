/**
 * Falha de uma chamada à API, sempre com texto que diz O QUE aconteceu e POR QUÊ.
 *
 * `camposComErro` traz TODOS os erros por campo devolvidos pelo back (HTTP 422,
 * `ValidationProblemDetails.errors`), para o formulário marcar cada campo de uma vez.
 */
export class ApiErro extends Error {
  readonly status: number;
  readonly camposComErro: Readonly<Record<string, readonly string[]>>;

  constructor(pMensagem: string, pStatus: number, pCampos: Record<string, readonly string[]> = {}) {
    super(pMensagem);
    this.name = 'ApiErro';
    this.status = pStatus;
    this.camposComErro = pCampos;
  }

  /** Primeiro erro do campo (o back usa o nome em PascalCase; aqui se compara sem caixa). */
  erroDoCampo(pCampo: string): string | undefined {
    const chave = Object.keys(this.camposComErro).find((c) => c.toLowerCase() === pCampo.toLowerCase());
    return chave ? this.camposComErro[chave]?.[0] : undefined;
  }
}
