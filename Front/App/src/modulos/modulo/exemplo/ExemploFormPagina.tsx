import { useState, type FormEvent } from 'react';
import { Link, useNavigate, useParams } from 'react-router';

import { ApiErro } from '@/core/api/ApiErro';
import { Aviso } from '@/core/ui/Aviso';
import { Campo } from '@/core/ui/Campo';
import { Carregando } from '@/core/ui/Carregando';
import { useExemplo, useGravarExemplo, useSituacoes } from './api';
import type { Exemplo, ExemploGravacao } from './tipos';

/**
 * Inclusão (`/modulo/exemplos/novo`) e edição (`/modulo/exemplos/:id`) do exemplo.
 * Quem valida é o back: os erros voltam TODOS de uma vez e cada campo recusado fica marcado.
 */
export function ExemploFormPagina() {
  const { id } = useParams();
  const edicao = id !== undefined;
  const registro = useExemplo(id);

  if (edicao && registro.isPending)
    return <Carregando texto="Carregando o exemplo…" />;
  if (edicao && registro.isError)
    return (
      <section className="pagina">
        <Aviso tipo="erro" titulo="O exemplo não foi carregado">{registro.error.message}</Aviso>
        <Link to="/modulo/exemplos" className="botao">Voltar à lista</Link>
      </section>
    );

  // `key` remonta o formulário quando o registro muda: o estado inicial vem sempre do dado certo.
  return <Formulario key={id ?? 'novo'} id={id} inicial={registro.data} />;
}

function Formulario({ id, inicial }: { id?: string; inicial?: Exemplo }) {
  const navegar = useNavigate();
  const situacoes = useSituacoes();
  const gravar = useGravarExemplo(id);
  const [dados, setDados] = useState({
    nome: inicial?.nome ?? '',
    preco: inicial ? String(inicial.preco) : '',
    situacao: inicial ? String(inicial.situacao) : '1',
  });

  const erro = gravar.error instanceof ApiErro ? gravar.error : undefined;
  const erroDe = (pCampo: string) => erro?.erroDoCampo(pCampo);

  function alterar(pCampo: keyof typeof dados, pValor: string) {
    setDados((d) => ({ ...d, [pCampo]: pValor }));
  }

  function enviar(pEvento: FormEvent) {
    pEvento.preventDefault();
    const corpo: ExemploGravacao = {
      nome: dados.nome,
      preco: dados.preco === '' ? 0 : Number(dados.preco.replace(',', '.')),
      situacao: Number(dados.situacao),
    };
    gravar.mutate(corpo, { onSuccess: () => void navegar('/modulo/exemplos') });
  }

  return (
    <section className="pagina">
      <header className="pagina-cabecalho">
        <h1>{id ? 'Editar exemplo' : 'Novo exemplo'}</h1>
      </header>

      {gravar.isError && (
        <Aviso tipo={erro?.status === 422 ? 'aviso' : 'erro'} titulo={gravar.error.message}>
          {erro && Object.keys(erro.camposComErro).length > 0 && 'Os campos com problema estão marcados abaixo.'}
        </Aviso>
      )}

      <form className="formulario" onSubmit={enviar} noValidate>
        <Campo rotulo="Nome" obrigatorio erro={erroDe('Nome')} ajuda="Até 120 caracteres; não pode repetir o de outro exemplo.">
          <input type="text" maxLength={120} autoComplete="off" value={dados.nome} onChange={(e) => alterar('nome', e.target.value)} autoFocus />
        </Campo>

        <Campo rotulo="Preço (R$)" erro={erroDe('Preco')}>
          <input type="number" inputMode="decimal" min={0} step="0.01" value={dados.preco} onChange={(e) => alterar('preco', e.target.value)} />
        </Campo>

        <Campo rotulo="Situação" obrigatorio erro={erroDe('Situacao') ?? (situacoes.isError ? situacoes.error.message : undefined)}>
          <select value={dados.situacao} onChange={(e) => alterar('situacao', e.target.value)} disabled={!situacoes.data}>
            {situacoes.data?.map((s) => <option key={s.id} value={s.id}>{s.descricao}</option>)}
          </select>
        </Campo>

        <div className="acoes">
          <Link to="/modulo/exemplos" className="botao">Cancelar</Link>
          <button type="submit" className="botao primario" disabled={gravar.isPending}>
            {gravar.isPending ? 'Gravando…' : 'Gravar'}
          </button>
        </div>
      </form>
    </section>
  );
}
