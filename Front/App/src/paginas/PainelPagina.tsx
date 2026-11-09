import { Link } from 'react-router';

export function PainelPagina() {
  return (
    <section className="pagina">
      <header className="pagina-cabecalho">
        <h1>Painel</h1>
      </header>
      <p>Bem-vindo ao Treinamento. Escolha uma opção no menu ao lado ou comece pelos exemplos.</p>
      <p><Link to="/modulo/exemplos" className="botao primario">Ver exemplos</Link></p>
    </section>
  );
}
