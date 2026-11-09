/** Espelho de Launcher.Menu.MenuItem (back). */
export interface MenuItem {
  id: string;
  titulo: string;
  rota: string;
  icone: string;
}

/** Espelho de Launcher.Menu.MenuGrupo (back): uma seção da sanfona. */
export interface MenuGrupo {
  id: string;
  titulo: string;
  icone: string;
  itens: MenuItem[];
}
