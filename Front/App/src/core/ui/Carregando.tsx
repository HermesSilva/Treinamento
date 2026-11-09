import { LoaderCircle } from 'lucide-react';

/** Indicador de carga, anunciado ao leitor de tela. */
export function Carregando({ texto = 'Carregando…' }: { texto?: string }) {
  return (
    <p role="status" className="carregando">
      <LoaderCircle aria-hidden className="girando" />
      {texto}
    </p>
  );
}
