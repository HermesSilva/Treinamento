import { useCallback, useEffect, useState } from 'react';

const CHAVE = 'treinamento.menu.secoesAbertas';

function lerDoArmazenamento(): string[] {
  try {
    const bruto = localStorage.getItem(CHAVE);
    const valor: unknown = bruto ? JSON.parse(bruto) : [];
    return Array.isArray(valor) ? valor.filter((v): v is string => typeof v === 'string') : [];
  } catch {
    return [];
  }
}

/**
 * Quais seções da sanfona estão abertas, lembrado entre visitas (localStorage). Várias podem ficar
 * abertas ao mesmo tempo — o padrão de menu lateral; `abrir` é idempotente e serve para expandir a
 * seção da rota atual sem fechar as demais.
 */
export function useSecoesAbertas() {
  const [abertas, setAbertas] = useState<ReadonlySet<string>>(() => new Set(lerDoArmazenamento()));

  useEffect(() => {
    try {
      localStorage.setItem(CHAVE, JSON.stringify([...abertas]));
    } catch {
      // Armazenamento indisponível (modo privado, cota): o menu funciona, só não lembra.
    }
  }, [abertas]);

  const alternar = useCallback((pID: string) => {
    setAbertas((atual) => {
      const nova = new Set(atual);
      if (!nova.delete(pID))
        nova.add(pID);
      return nova;
    });
  }, []);

  const abrir = useCallback((pID: string) => {
    setAbertas((atual) => (atual.has(pID) ? atual : new Set(atual).add(pID)));
  }, []);

  return { abertas, alternar, abrir };
}
