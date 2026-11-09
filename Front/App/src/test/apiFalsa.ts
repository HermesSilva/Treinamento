import { vi } from 'vitest';

/** Uma resposta registrada para `MÉTODO /rota` (rota completa, com `/api`). */
export interface RespostaFalsa {
  status: number;
  corpo?: unknown;
  /** Sem `json`, o corpo vai como texto puro (simula erro que não é ProblemDetails, ou um arquivo). */
  json?: boolean;
  /** Cabeçalhos extras (ex.: `Content-Disposition` de um arquivo). */
  cabecalhos?: Record<string, string>;
  /** `Content-Type` quando o corpo não é JSON. Padrão: `text/plain`. */
  tipo?: string;
}

export interface ChamadaFeita {
  metodo: string;
  url: string;
  corpo: unknown;
}

/**
 * Troca o `fetch` global por uma tabela `"MÉTODO /rota" → resposta`. Rota não registrada falha o teste
 * com a lista do que existe — o teste nunca fala com rede de verdade.
 */
export function simularAPI(pRotas: Record<string, RespostaFalsa | ((pCorpo: unknown) => RespostaFalsa)>) {
  const chamadas: ChamadaFeita[] = [];

  const falso = vi.fn(async (pURL: RequestInfo | URL, pInit?: RequestInit) => {
    const metodo = (pInit?.method ?? 'GET').toUpperCase();
    const url = String(pURL);
    const corpo = typeof pInit?.body === 'string' ? JSON.parse(pInit.body) : undefined;
    chamadas.push({ metodo, url, corpo });

    const registro = pRotas[`${metodo} ${url}`];
    if (!registro)
      throw new Error(`apiFalsa: "${metodo} ${url}" não foi registrada. Registradas: ${Object.keys(pRotas).join(', ')}`);

    const resposta = typeof registro === 'function' ? registro(corpo) : registro;
    const ehJson = resposta.json ?? true;
    const texto = resposta.corpo === undefined ? null : ehJson ? JSON.stringify(resposta.corpo) : String(resposta.corpo);
    return new Response(resposta.status === 204 ? null : texto, {
      status: resposta.status,
      headers: {
        'Content-Type': ehJson ? 'application/json' : (resposta.tipo ?? 'text/plain'),
        ...resposta.cabecalhos,
      },
    });
  });

  vi.stubGlobal('fetch', falso);
  return { chamadas, falso };
}

/** Resposta 422 no formato `ValidationProblemDetails` do ASP.NET Core. */
export function problemaDeValidacao(pTitulo: string, pErros: Record<string, string[]>): RespostaFalsa {
  return { status: 422, corpo: { title: pTitulo, status: 422, errors: pErros } };
}

/** Resposta de ARQUIVO, como o back devolve um relatório (`File(bytes, tipo, nome)`). */
export function arquivo(pNome: string, pTipo: string, pConteudo = 'conteudo'): RespostaFalsa {
  return {
    status: 200,
    json: false,
    corpo: pConteudo,
    tipo: pTipo,
    cabecalhos: { 'Content-Disposition': `attachment; filename=${pNome}; filename*=UTF-8''${encodeURIComponent(pNome)}` },
  };
}
