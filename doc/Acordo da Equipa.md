
# Quiz Lusíada de Conhecimento

## 1. Definição dos Nomes das Classes

Para garantir a organização, padronização e integração do projecto, foram definidos os seguintes nomes oficiais para as classes e ficheiros C#.

### 1.1. Estrutura de Pastas e Ficheiros

```text
Quiz-Lusiada-Conhecimento/
│
├── Pessoas/
│   ├── Pessoa.cs
│   ├── Membro.cs
│   ├── Jogador.cs
│   ├── Oficial.cs
│   └── DadosTeste.cs
│
├── Equipas/
│   ├── Equipa.cs
│   ├── EquipaCompletaException.cs
│   └── MembroDuplicadoException.cs
│
├── Confrontos/
│   ├── Confronto.cs
│   ├── ResultadoInvalidoException.cs
│   └── Classificacao.cs
│
├── Gestao/
│   ├── Gestor.cs
│   └── TorneioException.cs
│
└── Program.cs
```

### 1.2. Descrição dos Módulos

| Módulo | Designação | Responsabilidade |
|:---:|---|---|
| M1 | Pessoas | Gestão das pessoas, jogadores e oficiais. |
| M2 | Equipas | Criação, gestão e validação das equipas. |
| M3 | Confrontos | Gestão dos confrontos, resultados e classificação. |
| M4 | Gestão | Integração dos módulos e desenvolvimento do menu principal. |

---

## 2. Divisão de Trabalho

O desenvolvimento do projecto será dividido por módulos, atribuindo a cada membro a responsabilidade pela implementação, organização, testes e apresentação individual do respectivo trabalho.

| Módulo | Responsável | Classes / Ficheiros |
|:---:|---|---|
| M1 — Pessoas | André Tembo | Pessoa, Membro, Jogador, Oficial, DadosTeste |
| M2 — Equipas | Adelino Sapalo | Equipa, EquipaCompletaException, MembroDuplicadoException |
| M3 — Confrontos | Valdemar da Cruz | Confronto, ResultadoInvalidoException, Classificacao |
| M4 — Gestão e Menu | Trabalho em grupo | Gestor, TorneioException, Program |

### 2.1. Responsabilidades dos Membros

**M1 — André Tembo**
- Desenvolver as classes relacionadas com pessoas.
- Implementar os conceitos de encapsulamento e herança.
- Criar os dados de teste.

**M2 — Adelino Sapalo**
- Desenvolver a classe Equipa.
- Implementar as regras de formação das equipas.
- Criar e tratar as excepções relacionadas com equipas.

**M3 — Valdemar da Cruz**
- Desenvolver a classe Confronto.
- Implementar o registo e validação dos resultados.
- Desenvolver a actualização dos pontos marcados e sofridos.
- Implementar a classificação das equipas.

**M4 — Trabalho em grupo**
- Desenvolver a classe Gestor.
- Implementar o menu principal no Program.cs.
- Integrar os módulos desenvolvidos pelos membros.
- Implementar o tratamento geral de excepções.
- Realizar testes de funcionamento do projecto.

---

## 3. Regras de Trabalho e Colaboração

Para garantir uma boa organização e evitar conflitos durante o desenvolvimento, ficam estabelecidas as seguintes regras:

1. **Respeito pelo trabalho individual:** nenhum membro pode alterar, apagar ou modificar o trabalho de outro membro sem a autorização do respectivo responsável.

2. **Comunicação:** qualquer alteração necessária num módulo desenvolvido por outro membro deverá ser previamente comunicada e acordada.

3. **Padronização:** todos devem respeitar os nomes das classes, métodos e ficheiros definidos pela equipa.

4. **Responsabilidade:** cada membro é responsável pela qualidade, funcionamento e explicação do seu módulo.

5. **Integração:** todos os membros devem colaborar na integração e nos testes finais do projecto.

6. **GitHub:** cada membro deve registar o seu progresso através de commits claros e organizados.

7. **Defesa individual:** cada membro deverá conhecer e conseguir explicar o funcionamento do seu módulo e a sua ligação aos restantes.

---

## 4. Acordo da Equipa

Todos os integrantes comprometem-se a respeitar a divisão de tarefas, as regras de colaboração e os padrões técnicos definidos neste documento.

O objectivo é desenvolver um projecto organizado, funcional e construído com a participação e responsabilidade de todos os membros.

**Projecto:** Quiz Lusíada de Conhecimento  
**Linguagem:** C#  
**Interface:** Consola  
**Metodologia:** Programação Orientada a Objectos (POO)

---
**Documento elaborado para orientar a organização e o desenvolvimento do projecto.**
