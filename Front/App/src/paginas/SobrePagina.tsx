export function SobrePagina() {
  return (
    <section className="pagina">
      <header className="pagina-cabecalho">
        <h1>Sobre</h1>
      </header>
      <dl className="lista-definicao">
        <dt>Versão</dt>
        <dd>{__VERSAO__}</dd>
        <dt>Front</dt>
        <dd>React, React Router, TanStack Query, Vite</dd>
        <dt>Back</dt>
        <dd>.NET 10, ASP.NET Core, EF Core (MySQL)</dd>
      </dl>
    </section>
  );
}
