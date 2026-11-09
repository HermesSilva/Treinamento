import { useEffect, useState } from 'react';
import { Link, Outlet } from 'react-router';
import { Menu as IconeMenu, X } from 'lucide-react';

import { MenuSanfona } from '@/core/menu/MenuSanfona';
import { useMenu } from '@/core/menu/useMenu';
import { Aviso } from '@/core/ui/Aviso';
import { Carregando } from '@/core/ui/Carregando';
import estilos from './Casca.module.css';

/**
 * A casca da aplicação: barra superior, menu lateral (sanfona) e a área da página (`<Outlet />`).
 * Em tela estreita o menu vira GAVETA, aberta pelo botão da barra e fechada ao navegar ou pelo Esc.
 */
export function Casca() {
  const menu = useMenu();
  const [gavetaAberta, setGavetaAberta] = useState(false);

  useEffect(() => {
    if (!gavetaAberta)
      return;
    const aoTeclar = (e: KeyboardEvent) => e.key === 'Escape' && setGavetaAberta(false);
    window.addEventListener('keydown', aoTeclar);
    return () => window.removeEventListener('keydown', aoTeclar);
  }, [gavetaAberta]);

  return (
    <div className={estilos.casca} data-gaveta={gavetaAberta}>
      <a href="#conteudo" className={estilos.pular}>Pular para o conteúdo</a>

      <header className={estilos.barra}>
        <button
          type="button"
          className={estilos.botaoGaveta}
          aria-label={gavetaAberta ? 'Fechar menu' : 'Abrir menu'}
          aria-expanded={gavetaAberta}
          aria-controls="menu-lateral"
          onClick={() => setGavetaAberta((v) => !v)}
        >
          {gavetaAberta ? <X aria-hidden /> : <IconeMenu aria-hidden />}
        </button>
        <Link to="/" className={estilos.marca}>Treinamento</Link>
      </header>

      <aside id="menu-lateral" className={estilos.lateral}>
        {menu.isPending && <Carregando texto="Carregando o menu…" />}
        {menu.isError && (
          <div className={estilos.erroMenu}>
            <Aviso tipo="erro" titulo="O menu não foi carregado">{menu.error.message}</Aviso>
            <button type="button" className="botao" onClick={() => void menu.refetch()}>Tentar de novo</button>
          </div>
        )}
        {menu.data && <MenuSanfona grupos={menu.data} onNavegar={() => setGavetaAberta(false)} />}
      </aside>

      <div className={estilos.veu} aria-hidden onClick={() => setGavetaAberta(false)} />

      <main id="conteudo" className={estilos.conteudo} tabIndex={-1}>
        <Outlet />
      </main>
    </div>
  );
}
