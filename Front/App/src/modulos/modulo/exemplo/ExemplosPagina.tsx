import { useMemo, useState } from 'react';
import { Link } from 'react-router';
import { Pencil, Plus, Trash2 } from 'lucide-react';

import { Aviso } from '@/core/ui/Aviso';
import { Carregando } from '@/core/ui/Carregando';
import { Confirmar } from '@/core/ui/Confirmar';
import { formatarMoeda } from '@/core/formatacao';
import { useExcluirExemplo, useExemplos } from './api';
import type { Exemplo } from './tipos';

/** Lista de exemplos: busca local, editar e excluir (com confirmação). */
export function ExemplosPagina() {
  const lista = useExemplos();
  const excluir = useExcluirExemplo();
  const [busca, setBusca] = useState('');
  const [aExcluir, setAExcluir] = useState<Exemplo | null>(null);
  const [excluido, setExcluido] = useState<string | null>(null);

  const filtrados = useMemo(() => {
    const termo = busca.trim().toLocaleLowerCase('pt-BR');
    const itens = lista.data ?? [];
    return termo ? itens.filter((e) => e.nome.toLocaleLowerCase('pt-BR').includes(termo)) : itens;
  }, [lista.data, busca]);

  function confirmarExclusao() {
    if (!aExcluir)
      return;
    const nome = aExcluir.nome;
    excluir.mutate(aExcluir.id, {
      onSuccess: () => {
        setExcluido(nome);
        setAExcluir(null);
      },
      onError: () => setAExcluir(null),
    });
  }

  return (
    <section className="pagina">
      <header className="pagina-cabecalho">
        <h1>Exemplos</h1>
        <Link to="/modulo/exemplos/novo" className="botao primario">
          <Plus aria-hidden /> Novo exemplo
        </Link>
      </header>

      {excluido && <Aviso tipo="sucesso" titulo={`"${excluido}" foi excluído.`} />}
      {excluir.isError && <Aviso tipo="erro" titulo="A exclusão não foi feita">{excluir.error.message}</Aviso>}

      <div className="campo">
        <label htmlFor="busca-exemplo">Buscar pelo nome</label>
        <input id="busca-exemplo" type="search" value={busca} onChange={(e) => setBusca(e.target.value)} />
      </div>

      {lista.isPending && <Carregando texto="Carregando os exemplos…" />}
      {lista.isError && <Aviso tipo="erro" titulo="A lista não foi carregada">{lista.error.message}</Aviso>}

      {lista.isSuccess && (filtrados.length === 0 ? (
        <p className="vazio">
          {busca ? `Nenhum exemplo com "${busca}" no nome.` : 'Ainda não há exemplos. Use "Novo exemplo" para cadastrar o primeiro.'}
        </p>
      ) : (
        <div className="tabela-rolagem">
          <table className="tabela">
            <caption className="so-leitor">Exemplos cadastrados</caption>
            <thead>
              <tr>
                <th scope="col">Nome</th>
                <th scope="col" className="numero">Preço</th>
                <th scope="col">Situação</th>
                <th scope="col"><span className="so-leitor">Ações</span></th>
              </tr>
            </thead>
            <tbody>
              {filtrados.map((e) => (
                <tr key={e.id}>
                  <td>{e.nome}</td>
                  <td className="numero">{formatarMoeda(e.preco)}</td>
                  <td>{e.situacaoDescricao}</td>
                  <td className="acoes-linha">
                    <Link to={`/modulo/exemplos/${e.id}`} className="botao icone" aria-label={`Editar ${e.nome}`} title="Editar">
                      <Pencil aria-hidden />
                    </Link>
                    <button type="button" className="botao icone perigo" aria-label={`Excluir ${e.nome}`} title="Excluir" onClick={() => { setExcluido(null); setAExcluir(e); }}>
                      <Trash2 aria-hidden />
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ))}

      <Confirmar
        aberto={aExcluir !== null}
        titulo="Excluir exemplo"
        mensagem={`O exemplo "${aExcluir?.nome ?? ''}" será excluído definitivamente. Esta ação não pode ser desfeita.`}
        rotuloConfirmar="Excluir"
        perigoso
        ocupado={excluir.isPending}
        onConfirmar={confirmarExclusao}
        onCancelar={() => setAExcluir(null)}
      />
    </section>
  );
}
