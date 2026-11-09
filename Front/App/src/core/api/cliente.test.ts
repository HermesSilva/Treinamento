import { ApiErro } from './ApiErro';
import { api, nomeDoArquivo } from './cliente';
import { arquivo, problemaDeValidacao, simularAPI } from '@/test/apiFalsa';

describe('cliente da API', () => {
  it('devolve o JSON da resposta de sucesso', async () => {
    simularAPI({ 'GET /api/itens': { status: 200, corpo: [{ id: 1 }] } });
    await expect(api.get('/itens')).resolves.toEqual([{ id: 1 }]);
  });

  it('devolve undefined no 204 e envia o corpo como JSON', async () => {
    const { chamadas } = simularAPI({ 'PUT /api/itens/1': { status: 204 } });

    await expect(api.put('/itens/1', { nome: 'A' })).resolves.toBeUndefined();
    expect(chamadas[0]).toEqual({ metodo: 'PUT', url: '/api/itens/1', corpo: { nome: 'A' } });
  });

  it('transforma o 422 em ApiErro com o título e TODOS os erros por campo', async () => {
    simularAPI({ 'POST /api/itens': problemaDeValidacao('Corrija os campos.', { Nome: ['Informe o nome.'], Preco: ['Negativo.'] }) });

    const erro = await api.post('/itens', {}).catch((e: unknown) => e);

    expect(erro).toBeInstanceOf(ApiErro);
    const apiErro = erro as ApiErro;
    expect(apiErro.status).toBe(422);
    expect(apiErro.message).toBe('Corrija os campos.');
    expect(Object.keys(apiErro.camposComErro)).toEqual(['Nome', 'Preco']);
    expect(apiErro.erroDoCampo('nome')).toBe('Informe o nome.');
  });

  it('sem ProblemDetails, a mensagem nomeia método, rota e status (erro mudo é defeito)', async () => {
    simularAPI({ 'DELETE /api/itens/9': { status: 500, corpo: 'falhou', json: false } });

    await expect(api.delete('/itens/9')).rejects.toThrow(/DELETE \/itens\/9.*HTTP 500/);
  });

  it('baixa arquivo com o conteúdo e o nome do Content-Disposition', async () => {
    simularAPI({ 'GET /api/rel/pdf': arquivo('relatório-1.pdf', 'application/pdf', '%PDF-1.7') });

    const baixado = await api.baixar('/rel/pdf', 'padrao.pdf');

    expect(baixado.nomeArquivo).toBe('relatório-1.pdf');
    expect(await baixado.conteudo.text()).toBe('%PDF-1.7');
  });

  it('baixar com recusa do back vira ApiErro com os campos', async () => {
    simularAPI({ 'GET /api/rel/pdf': problemaDeValidacao('Filtro inválido.', { Nome: ['Longo demais.'] }) });

    const erro = (await api.baixar('/rel/pdf', 'x.pdf').catch((e: unknown) => e)) as ApiErro;

    expect(erro.status).toBe(422);
    expect(erro.erroDoCampo('nome')).toBe('Longo demais.');
  });

  it.each([
    ["attachment; filename=a.csv; filename*=UTF-8''relat%C3%B3rio.csv", 'relatório.csv'],
    ['attachment; filename="simples.pdf"', 'simples.pdf'],
    ['attachment; filename=sem-aspas.pdf', 'sem-aspas.pdf'],
    [null, undefined],
  ])('lê o nome do arquivo de %s', (pCabecalho, pEsperado) => {
    expect(nomeDoArquivo(pCabecalho)).toBe(pEsperado);
  });

  it('falha de rede vira ApiErro com status 0 explicando o que conferir', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('Failed to fetch')));

    const erro = (await api.get('/itens').catch((e: unknown) => e)) as ApiErro;

    expect(erro.status).toBe(0);
    expect(erro.message).toMatch(/GET \/itens/);
    expect(erro.message).toMatch(/back/);
  });
});
