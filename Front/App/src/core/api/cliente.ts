import { ApiErro } from './ApiErro';

/** Corpo de erro do ASP.NET Core (RFC 9457 — ProblemDetails / ValidationProblemDetails). */
interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

/** Um arquivo devolvido pela API (relatório PDF, CSV…). */
export interface ArquivoBaixado {
  conteudo: Blob;
  nomeArquivo: string;
}

const BASE = '/api';

/**
 * Cliente HTTP único da aplicação. Toda tela chama a API por aqui — nunca `fetch` solto —, para
 * que erro, cabeçalho e serialização tenham um lugar só.
 *
 * ERRO MUDO É DEFEITO: sem texto do servidor, a mensagem nomeia a operação (método, rota, status).
 */
async function enviar(pMetodo: string, pRota: string, pAceita: string, pCorpo?: unknown, pSinal?: AbortSignal): Promise<Response> {
  let resposta: Response;
  try {
    resposta = await fetch(`${BASE}${pRota}`, {
      method: pMetodo,
      headers: pCorpo === undefined ? { Accept: pAceita } : { Accept: pAceita, 'Content-Type': 'application/json' },
      body: pCorpo === undefined ? undefined : JSON.stringify(pCorpo),
      signal: pSinal,
    });
  } catch (erro) {
    if (erro instanceof DOMException && erro.name === 'AbortError')
      throw erro;
    throw new ApiErro(
      `Não foi possível falar com o servidor em ${pMetodo} ${pRota}: a conexão falhou antes da resposta. ` +
        'Confira se o back (Launcher) está no ar e se há rede.',
      0,
    );
  }

  if (resposta.ok)
    return resposta;

  const problema = await lerProblema(resposta);
  const texto = problema?.title ?? problema?.detail
    ?? `${pMetodo} ${pRota} foi recusado pelo servidor com HTTP ${resposta.status} (${resposta.statusText || 'sem descrição'}).`;
  throw new ApiErro(texto, resposta.status, problema?.errors ?? {});
}

async function requisitar<T>(pMetodo: string, pRota: string, pCorpo?: unknown, pSinal?: AbortSignal): Promise<T> {
  const resposta = await enviar(pMetodo, pRota, 'application/json', pCorpo, pSinal);
  return (resposta.status === 204 ? undefined : await resposta.json()) as T;
}

/**
 * Baixa um ARQUIVO (PDF, CSV…). O nome vem do cabeçalho `Content-Disposition` que o back manda; sem ele,
 * usa `pNomePadrao`. O erro segue o mesmo caminho das demais chamadas: 422 traz os erros por campo.
 */
async function baixar(pRota: string, pNomePadrao: string, pSinal?: AbortSignal): Promise<ArquivoBaixado> {
  const resposta = await enviar('GET', pRota, '*/*', undefined, pSinal);
  return {
    conteudo: await resposta.blob(),
    nomeArquivo: nomeDoArquivo(resposta.headers.get('Content-Disposition')) ?? pNomePadrao,
  };
}

/**
 * Lê o nome do arquivo de `Content-Disposition`. Prefere `filename*` (RFC 5987, aceita acento: `UTF-8''rel%C3%B3rio.pdf`)
 * e cai para `filename` simples.
 */
export function nomeDoArquivo(pCabecalho: string | null): string | undefined {
  if (!pCabecalho)
    return undefined;
  const estendido = /filename\*\s*=\s*(?:UTF-8'')?([^;]+)/i.exec(pCabecalho)?.[1];
  if (estendido)
    return decodeURIComponent(estendido.trim().replace(/^"|"$/g, ''));
  const simples = /filename\s*=\s*("?)([^";]+)\1/i.exec(pCabecalho)?.[2];
  return simples?.trim();
}

async function lerProblema(pResposta: Response): Promise<ProblemDetails | undefined> {
  const tipo = pResposta.headers.get('Content-Type') ?? '';
  if (!tipo.includes('json'))
    return undefined;
  try {
    return (await pResposta.json()) as ProblemDetails;
  } catch {
    return undefined;
  }
}

export const api = {
  get: <T>(pRota: string, pSinal?: AbortSignal) => requisitar<T>('GET', pRota, undefined, pSinal),
  post: <T>(pRota: string, pCorpo: unknown) => requisitar<T>('POST', pRota, pCorpo),
  put: <T = void>(pRota: string, pCorpo: unknown) => requisitar<T>('PUT', pRota, pCorpo),
  delete: <T = void>(pRota: string) => requisitar<T>('DELETE', pRota),
  baixar,
};
