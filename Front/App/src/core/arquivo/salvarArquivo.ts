import type { ArquivoBaixado } from '@/core/api/cliente';

/**
 * Entrega ao usuário um arquivo que veio da API: cria um endereço temporário para o conteúdo (Blob), simula o
 * clique num link de download e libera o endereço logo depois, para não segurar memória.
 */
export function salvarArquivo(pArquivo: ArquivoBaixado): void {
  const endereco = URL.createObjectURL(pArquivo.conteudo);
  try {
    const link = document.createElement('a');
    link.href = endereco;
    link.download = pArquivo.nomeArquivo;
    link.rel = 'noopener';
    document.body.append(link);
    link.click();
    link.remove();
  } finally {
    // O navegador já começou o download no clique; o endereço pode ser liberado no próximo ciclo.
    setTimeout(() => URL.revokeObjectURL(endereco), 0);
  }
}
