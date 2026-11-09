import { useEffect, useId, useRef } from 'react';

interface Props {
  aberto: boolean;
  titulo: string;
  mensagem: string;
  rotuloConfirmar: string;
  perigoso?: boolean;
  ocupado?: boolean;
  onConfirmar: () => void;
  onCancelar: () => void;
}

/**
 * Diálogo de confirmação sobre o <dialog> nativo: foco preso, Esc fecha e o foco volta a quem abriu
 * — o navegador já faz, sem biblioteca.
 */
export function Confirmar({ aberto, titulo, mensagem, rotuloConfirmar, perigoso, ocupado, onConfirmar, onCancelar }: Props) {
  const ref = useRef<HTMLDialogElement>(null);
  const idTitulo = useId();

  useEffect(() => {
    const dialogo = ref.current;
    if (!dialogo)
      return;
    if (aberto && !dialogo.open)
      dialogo.showModal();
    else if (!aberto && dialogo.open)
      dialogo.close();
  }, [aberto]);

  return (
    <dialog ref={ref} className="dialogo" aria-labelledby={idTitulo} onCancel={(e) => { e.preventDefault(); onCancelar(); }}>
      <h2 id={idTitulo}>{titulo}</h2>
      <p>{mensagem}</p>
      <div className="acoes">
        <button type="button" className="botao" onClick={onCancelar} disabled={ocupado} autoFocus>Cancelar</button>
        <button type="button" className={perigoso ? 'botao perigo' : 'botao primario'} onClick={onConfirmar} disabled={ocupado}>
          {ocupado ? 'Aguarde…' : rotuloConfirmar}
        </button>
      </div>
    </dialog>
  );
}
