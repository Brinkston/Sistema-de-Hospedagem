# Sistema de Hospedagem

Sistema desenvolvido em C# para gerenciar reservas de hotel, implementando as classes Pessoa, Suite e Reserva.

## Funcionalidades

- **Cadastro de Hóspedes**: Gerencia informações dos hóspedes
- **Cadastro de Suítes**: Define tipos de suítes com capacidade e valor da diária
- **Sistema de Reservas**: Relaciona hóspedes com suítes e calcula valores
- **Desconto Automático**: Aplica 10% de desconto para reservas acima de 10 dias
- **Validação de Capacidade**: Verifica se a quantidade de hóspedes não excede a capacidade da suíte

## Classes

### Pessoa
- `Nome`: Nome do hóspede
- `Sobrenome`: Sobrenome do hóspede  
- `NomeCompleto`: Propriedade que retorna nome completo em maiúsculas

### Suite
- `TipoSuite`: Tipo da suíte (ex: Standard, Premium, Luxo)
- `Capacidade`: Número máximo de hóspedes
- `ValorDiaria`: Valor da diária

### Reserva
- `Hospedes`: Lista de hóspedes da reserva
- `Suite`: Suíte reservada
- `DiasReservados`: Quantidade de dias da reserva
- `CadastrarHospedes()`: Cadastra hóspedes validando capacidade
- `CadastrarSuite()`: Define a suíte da reserva
- `ObterQuantidadeHospedes()`: Retorna quantidade de hóspedes
- `CalcularValorDiaria()`: Calcula valor total com desconto automático

## Como Executar

```bash
dotnet run
```

## Exemplo de Uso

O programa demonstra:
1. Reserva de 5 dias (sem desconto)
2. Reserva de 15 dias (com desconto de 10%)
3. Teste de validação de capacidade excedida