import { isRouteErrorResponse, useRouteError } from 'react-router';

import { Aviso } from '@/core/ui/Aviso';

/** Limite de erro das rotas: falha inesperada ao montar uma tela não derruba a casca inteira. */
export function ErroDeRotaPagina() {
  const erro = useRouteError();
  const texto = isRouteErrorResponse(erro)
    ? `A rota respondeu ${erro.status} ${erro.statusText}.`
    : erro instanceof Error
      ? `${erro.name}: ${erro.message}`
      : 'A tela falhou com um erro sem descrição — veja o console do navegador para o detalhe técnico.';

  return (
    <section className="pagina">
      <Aviso tipo="erro" titulo="Esta tela falhou ao abrir">{texto}</Aviso>
      <button type="button" className="botao" onClick={() => window.location.reload()}>Recarregar a página</button>
    </section>
  );
}
