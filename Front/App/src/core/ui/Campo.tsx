import { useId, type ReactElement, cloneElement } from 'react';

interface Props {
  rotulo: string;
  /** Erro do campo (vindo do back ou da validação local). Marca o editor e aparece embaixo. */
  erro?: string;
  /** Texto de ajuda sob o editor, quando não há erro. */
  ajuda?: string;
  obrigatorio?: boolean;
  /** O editor (`<input>`, `<select>`, `<textarea>`): recebe id e os atributos de acessibilidade. */
  children: ReactElement<Record<string, unknown>>;
}

/** Rótulo + editor + mensagem, ligados por id/aria — o leitor de tela lê o erro junto do campo. */
export function Campo({ rotulo, erro, ajuda, obrigatorio, children }: Props) {
  const id = useId();
  const idMensagem = `${id}-msg`;
  const mensagem = erro ?? ajuda;

  return (
    <div className="campo" data-erro={erro ? true : undefined}>
      <label htmlFor={id}>
        {rotulo}
        {obrigatorio && <span aria-hidden className="obrigatorio"> *</span>}
      </label>
      {cloneElement(children, {
        id,
        'aria-invalid': erro ? true : undefined,
        'aria-describedby': mensagem ? idMensagem : undefined,
        'aria-required': obrigatorio || undefined,
      })}
      {mensagem && <small id={idMensagem} className={erro ? 'campo-erro' : 'campo-ajuda'}>{mensagem}</small>}
    </div>
  );
}
