import { useEffect, useId, useRef, type KeyboardEvent } from 'react';
import { NavLink, matchPath, useLocation } from 'react-router';
import { ChevronDown } from 'lucide-react';

import { iconeDoMenu } from './icones';
import type { MenuGrupo } from './tipos';
import { useSecoesAbertas } from './useSecoesAbertas';
import estilos from './MenuSanfona.module.css';

interface Props {
  grupos: readonly MenuGrupo[];
  /** Chamado ao escolher um item — a casca fecha a gaveta no celular. */
  onNavegar?: () => void;
}

/**
 * Menu lateral em SANFONA, dirigido pelos dados do back.
 *
 * Segue o padrão WAI-ARIA "Accordion": cada cabeçalho é um <button> dentro de um título, com
 * `aria-expanded` e `aria-controls`; o painel é uma `region` rotulada pelo cabeçalho. Teclado:
 * Enter/Espaço abre e fecha; ↑/↓ andam entre cabeçalhos; Home/End vão ao primeiro e ao último.
 * Seção fechada fica `inert` — o Tab não entra em link escondido.
 */
export function MenuSanfona({ grupos, onNavegar }: Props) {
  const base = useId();
  const { pathname } = useLocation();
  const { abertas, alternar, abrir } = useSecoesAbertas();
  const cabecalhos = useRef<(HTMLButtonElement | null)[]>([]);

  // A seção da rota atual abre sozinha: quem chega por link direto vê onde está.
  useEffect(() => {
    const atual = grupos.find((g) => g.itens.some((i) => rotaAtiva(i.rota, pathname)));
    if (atual)
      abrir(atual.id);
  }, [grupos, pathname, abrir]);

  function aoTeclar(pEvento: KeyboardEvent<HTMLButtonElement>, pIndice: number) {
    const total = grupos.length;
    const destino = {
      ArrowDown: (pIndice + 1) % total,
      ArrowUp: (pIndice - 1 + total) % total,
      Home: 0,
      End: total - 1,
    }[pEvento.key];

    if (destino === undefined)
      return;
    pEvento.preventDefault();
    cabecalhos.current[destino]?.focus();
  }

  return (
    <nav className={estilos.menu} aria-label="Menu principal">
      {grupos.map((grupo, indice) => {
        const aberta = abertas.has(grupo.id);
        const idCabecalho = `${base}-cab-${grupo.id}`;
        const idPainel = `${base}-pai-${grupo.id}`;
        const Icone = iconeDoMenu(grupo.icone);

        return (
          <section key={grupo.id} className={estilos.secao} data-aberta={aberta}>
            <h2 className={estilos.titulo}>
              <button
                ref={(el) => { cabecalhos.current[indice] = el; }}
                id={idCabecalho}
                type="button"
                className={estilos.cabecalho}
                aria-expanded={aberta}
                aria-controls={idPainel}
                onClick={() => alternar(grupo.id)}
                onKeyDown={(e) => aoTeclar(e, indice)}
              >
                <Icone aria-hidden className={estilos.icone} />
                <span className={estilos.rotulo}>{grupo.titulo}</span>
                <ChevronDown aria-hidden className={estilos.seta} />
              </button>
            </h2>

            <div
              id={idPainel}
              role="region"
              aria-labelledby={idCabecalho}
              className={estilos.painel}
              inert={!aberta}
            >
              <ul className={estilos.itens}>
                {grupo.itens.map((item) => {
                  const IconeItem = iconeDoMenu(item.icone);
                  return (
                    <li key={item.id}>
                      <NavLink
                        to={item.rota}
                        end
                        className={({ isActive }) => (isActive ? `${estilos.item} ${estilos.ativo}` : estilos.item)}
                        onClick={onNavegar}
                      >
                        <IconeItem aria-hidden className={estilos.icone} />
                        <span>{item.titulo}</span>
                      </NavLink>
                    </li>
                  );
                })}
              </ul>
            </div>
          </section>
        );
      })}
    </nav>
  );
}

function rotaAtiva(pRota: string, pCaminho: string): boolean {
  return matchPath({ path: pRota, end: true }, pCaminho) !== null;
}
