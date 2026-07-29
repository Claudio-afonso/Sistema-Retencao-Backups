# 🛡️ Sistema Avançado de Retenção e Limpeza de Backups

Uma ferramenta de automação de infraestrutura desenvolvida em C# (Console Application) para gerenciar o ciclo de vida de arquivos de backup corporativos. 

O sistema foi desenhado para resolver uma dor clássica do Suporte de TI: prevenir que o disco rígido dos servidores fique sem espaço devido ao acúmulo de backups antigos, enquanto protege a cadeia de restauração histórica de dados.

## 🚀 Funcionalidades

* **Múltiplas Políticas de Retenção:** Suporte para ciclos diários (3 dias), semanais (9 dias), quinzenais (17 dias) e mensais (32 dias).
* **Retenção Histórica Avançada:** Lógica customizada que mantém backups dos últimos 90 dias ininterruptos, mas preserva cópias históricas de meses anteriores.
* **Modo Simulação (Dry-Run):** Permite que o analista verifique exatamente quais arquivos serão afetados e quantos Gigabytes serão liberados antes de confirmar a exclusão física.
* **Segurança de Execução (Try-Catch):** O script não quebra caso o software de banco de dados esteja com o arquivo `.bak`, `.zip` ou `.dom` bloqueado ou em uso no momento da limpeza.
* **Geração de Logs de Auditoria:** Criação automática de um arquivo `.txt` em uma subpasta de `Logs`, documentando todo o histórico de arquivos mantidos e excluídos com seus respectivos motivos.
* **Precisão Corporativa:** Utilização da "Data de Última Modificação" (`LastWriteTime`) para contornar falsos-positivos em transferências de arquivos via rede.

## 📋 Regras de Negócio (Políticas de Retenção)

Este sistema não apenas apaga arquivos antigos, mas segue uma lógica matemática rigorosa para garantir a integridade da cadeia de backups do cliente. As regras de negócio implementadas são:

* **Opção 1 (Retenção Diária - 3 dias):** Mantém apenas os backups dos últimos 3 dias corridos. Ideal para rotinas de backup diferencial ou proteção de curtíssimo prazo.
* **Opção 2 (Retenção Semanal - 9 dias):** Protege o ciclo de 7 dias, adicionando 2 dias de margem de segurança para evitar exclusões antes da conclusão do próximo ciclo completo.
* **Opção 3 (Retenção Quinzenal - 17 dias):** Protege o ciclo de 15 dias (duas semanas de operação), com 2 dias de margem de segurança.
* **Opção 4 (Retenção Mensal - 32 dias):** Mantém os backups de um mês inteiro (abrangendo meses de 31 dias), garantindo a proteção do fechamento mensal.
* **Opção 5 (Regra Histórica Avançada):** 
  * O sistema mantém **100% dos arquivos** gerados nos últimos 90 dias (3 meses completos).
  * Para arquivos mais antigos que 90 dias, o sistema exclui os backups diários, **mantendo exclusivamente** os arquivos que foram modificados no **dia 1** e no **dia 16** de cada mês.
  * **Objetivo:** Criar um arquivo histórico perene para auditorias de longo prazo, reduzindo o consumo de armazenamento em mais de 90% sem perder pontos de restauração estratégicos.

## 🛠️ Tecnologias Utilizadas

* **Linguagem:** C# (.NET)
* **Paradigma:** Clean Code e separação de responsabilidades (Modularização em Métodos).
* **Bibliotecas Nativas:** `System.IO`, `System.Collections.Generic`

##  Sobre a Construção do Projeto

> As regras de negócio, a lógica matemática de retenção temporal, as travas de segurança operacionais (Try-Catch e Modo Simulação) e a arquitetura geral da solução foram definidas por mim como requisitos do projeto. A estruturação sintática final em C# e
> a refatoração para os padrões de Clean Code contaram com o auxílio de ferramentas de IA (Pair Programming).
