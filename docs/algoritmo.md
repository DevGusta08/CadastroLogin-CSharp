# Cadastro e Login

## Algoritmo

### Menu

1. **Cadastro**
   - Digita o nome
   - Digita o email
     - Se não tiver `@` e `.com`, pede de novo
   - Digita a senha
     - Se tiver menos de 8 caracteres, pede de novo
   - Confirma a senha
     - Se for diferente, avisa e pede a confirmação de novo
   - Guarda os dados em variáveis
   - Exibe a mensagem de cadastro feito
   - Volta para o menu

2. **Login**
   - Define 3 tentativas de senha
   - Pede o email
     - Se não tiver `@` e `.com`, pede de novo
     - Se for diferente do cadastrado, pede de novo
   - Pede a senha
     - Se for incorreta, desconta uma tentativa e pede de novo
     - Se as tentativas acabarem, finaliza o programa
   - Exibe a mensagem de login feito com sucesso
   - Finaliza o programa

3. **Sair**
   - Finaliza o programa