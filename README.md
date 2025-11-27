AcademiaDoZe - Projeto WinForms (.NET 9)

Como usar:
1. Extraia o projeto e abra a pasta no Visual Studio 2022/2023.
2. Atualize a connection string em DatabaseHelper.CreateConnection() no arquivo DatabaseHelper.cs.
3. Execute o script seed.sql para criar/ajustar as tabelas necessárias (Students, Matriculas).
4. Compile e execute.

Observações de implementação:
- O formulário realiza validações:
  * Não permite nova matrícula se já existir matrícula com DataFim >= hoje.
  * Alunos entre 12 e 16 anos precisam de laudo médico.
  * Alunos com restrições de saúde precisam de laudo médico.
- O projeto é propositalmente simples para facilitar integração com seu banco existente.
