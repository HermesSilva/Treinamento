import { Link, useLocation } from 'react-router';

export function NaoEncontradaPagina() {
  const { pathname } = useLocation();
  return (
    <section className="pagina">
      <h1>Página não encontrada</h1>
      <p>O endereço <code>{pathname}</code> não corresponde a nenhuma tela. Ele pode ter mudado ou estar digitado errado.</p>
      <p><Link to="/" className="botao">Ir para o painel</Link></p>
    </section>
  );
}
