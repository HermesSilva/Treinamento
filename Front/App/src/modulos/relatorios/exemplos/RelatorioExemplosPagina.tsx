import { useState, type FormEvent } from 'react';
import { FileDown, FileSpreadsheet } from 'lucide-react';

import { ApiErro } from '@/core/api/ApiErro';
import { salvarArquivo } from '@/core/arquivo/salvarArquivo';
import { Aviso } from '@/core/ui/Aviso';
import { Campo } from '@/core/ui/Campo';
import { useSituacoes } from '@/modulos/modulo/exemplo/api';
import { useGerarRelatorioExemplos, type FiltroRelatorioExemplos, type FormatoRelatorio } from './api';

const DESCRICAO_FORMATO: Record<FormatoRelatorio, string> = {
  pdf: 'PDF para leitura e impressão, com quebra por situação, subtotal de cada grupo e total geral.',
  csv: 'CSV para o Excel: uma linha por exemplo, sem subtotais, pronto para filtrar, somar e montar tabela dinâmica.',
};

/**
 * Tela do relatório "Exemplos por situação": filtros opcionais e dois botões, um por formato. O arquivo é gerado
 * pelo back e baixado direto; a tela só cuida dos filtros, do estado de "gerando" e das mensagens.
 */
export function RelatorioExemplosPagina() {
  const situacoes = useSituacoes();
  const gerar = useGerarRelatorioExemplos();
  const [filtro, setFiltro] = useState<FiltroRelatorioExemplos>({ situacao: '', nome: '' });
  const [formatoPedido, setFormatoPedido] = useState<FormatoRelatorio | null>(null);
  const [baixado, setBaixado] = useState<string | null>(null);

  const erro = gerar.error instanceof ApiErro ? gerar.error : undefined;

  function emitir(pFormato: FormatoRelatorio) {
    setFormatoPedido(pFormato);
    setBaixado(null);
    gerar.mutate({ formato: pFormato, filtro }, {
      onSuccess: (arquivo) => {
        salvarArquivo(arquivo);
        setBaixado(arquivo.nomeArquivo);
      },
    });
  }

  function aoEnviar(pEvento: FormEvent) {
    pEvento.preventDefault();
    emitir('pdf');
  }

  const ocupado = gerar.isPending;

  return (
    <section className="pagina">
      <header className="pagina-cabecalho">
        <h1>Exemplos por situação</h1>
      </header>

      <p>
        Lista os exemplos agrupados por situação. Deixe os filtros em branco para incluir todos.
      </p>

      {baixado && <Aviso tipo="sucesso" titulo={`Arquivo "${baixado}" gerado.`}>Confira a pasta de downloads do navegador.</Aviso>}
      {gerar.isError && (
        <Aviso tipo={erro?.status === 422 ? 'aviso' : 'erro'} titulo={gerar.error.message}>
          {erro && Object.keys(erro.camposComErro).length > 0 && 'Os filtros com problema estão marcados abaixo.'}
        </Aviso>
      )}

      <form className="formulario" onSubmit={aoEnviar} noValidate aria-busy={ocupado}>
        <Campo rotulo="Situação" erro={erro?.erroDoCampo('Situacao') ?? (situacoes.isError ? situacoes.error.message : undefined)}>
          <select value={filtro.situacao} onChange={(e) => setFiltro((f) => ({ ...f, situacao: e.target.value }))} disabled={!situacoes.data}>
            <option value="">Todas</option>
            {situacoes.data?.map((s) => <option key={s.id} value={s.id}>{s.descricao}</option>)}
          </select>
        </Campo>

        <Campo rotulo="Nome contém" erro={erro?.erroDoCampo('Nome')} ajuda="Parte do nome; não diferencia maiúsculas.">
          <input type="text" maxLength={120} value={filtro.nome} onChange={(e) => setFiltro((f) => ({ ...f, nome: e.target.value }))} />
        </Campo>

        <div className="acoes">
          <button type="button" className="botao" onClick={() => emitir('csv')} disabled={ocupado} aria-describedby="desc-csv">
            <FileSpreadsheet aria-hidden />
            {ocupado && formatoPedido === 'csv' ? 'Gerando CSV…' : 'Gerar CSV'}
          </button>
          <button type="submit" className="botao primario" disabled={ocupado} aria-describedby="desc-pdf">
            <FileDown aria-hidden />
            {ocupado && formatoPedido === 'pdf' ? 'Gerando PDF…' : 'Gerar PDF'}
          </button>
        </div>

        <ul className="lista-formatos">
          <li id="desc-pdf"><strong>PDF:</strong> {DESCRICAO_FORMATO.pdf}</li>
          <li id="desc-csv"><strong>CSV:</strong> {DESCRICAO_FORMATO.csv}</li>
        </ul>
      </form>
    </section>
  );
}
