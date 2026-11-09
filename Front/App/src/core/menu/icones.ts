import {
  Boxes,
  Circle,
  FileDown,
  FileText,
  House,
  Info,
  LayoutDashboard,
  List,
  Plus,
  Settings,
  type LucideIcon,
} from 'lucide-react';

/**
 * Catálogo FECHADO de ícones que o back pode citar no menu (pelo nome lucide, em kebab-case).
 * Importar ícone a ícone mantém o tree-shaking: importar o pacote inteiro por nome dinâmico
 * levaria ~1.500 ícones ao bundle. Nome desconhecido cai num círculo — o item não some.
 */
const CATALOGO: Readonly<Record<string, LucideIcon>> = {
  boxes: Boxes,
  'file-down': FileDown,
  'file-text': FileText,
  house: House,
  info: Info,
  'layout-dashboard': LayoutDashboard,
  list: List,
  plus: Plus,
  settings: Settings,
};

export function iconeDoMenu(pNome: string): LucideIcon {
  return CATALOGO[pNome] ?? Circle;
}
