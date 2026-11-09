/** Espelho de Modulo.Common.Contratos.ExemploDTO. */
export interface Exemplo {
  id: string;
  nome: string;
  preco: number;
  situacao: number;
  situacaoDescricao: string;
}

/** Espelho de Modulo.Common.Contratos.ExemploGravacaoDTO. */
export interface ExemploGravacao {
  nome: string;
  preco: number;
  situacao: number;
}

/** Opção da lookup MODxSituacao (`GET /api/modulo/situacoes`). */
export interface OpcaoSituacao {
  id: number;
  descricao: string;
}
