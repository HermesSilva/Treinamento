import type { ReactNode } from 'react';

import estilos from './Aviso.module.css';

interface Props {
  /** `aviso` = recusa de negócio (laranja); `erro` = falha técnica; `sucesso` = confirmação. */
  tipo: 'aviso' | 'erro' | 'sucesso';
  titulo: string;
  children?: ReactNode;
}

/** Mensagem destacada dentro da área da tela. Erro e aviso são anunciados ao leitor de tela. */
export function Aviso({ tipo, titulo, children }: Props) {
  return (
    <div className={`${estilos.aviso} ${estilos[tipo]}`} role={tipo === 'sucesso' ? 'status' : 'alert'}>
      <strong className={estilos.titulo}>{titulo}</strong>
      {children && <div>{children}</div>}
    </div>
  );
}
