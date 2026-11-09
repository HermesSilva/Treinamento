import { render, screen } from '@testing-library/react';

import { Campo } from './Campo';

describe('Campo', () => {
  it('liga o rótulo ao editor e mostra a ajuda como descrição', () => {
    render(<Campo rotulo="Nome" ajuda="Até 120 caracteres."><input /></Campo>);

    const editor = screen.getByLabelText('Nome');
    expect(editor).not.toHaveAttribute('aria-invalid');
    expect(editor).toHaveAccessibleDescription('Até 120 caracteres.');
  });

  it('com erro, marca o editor como inválido e o erro substitui a ajuda', () => {
    render(<Campo rotulo="Nome" obrigatorio ajuda="Até 120." erro="Informe o nome."><input /></Campo>);

    const editor = screen.getByRole('textbox', { name: /Nome/ });
    expect(editor).toHaveAttribute('aria-invalid', 'true');
    expect(editor).toHaveAttribute('aria-required', 'true');
    expect(editor).toHaveAccessibleDescription('Informe o nome.');
    expect(screen.queryByText('Até 120.')).not.toBeInTheDocument();
  });
});
