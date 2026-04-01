# Prompts usados

## Estrutura inicial da solução
**Ferramenta:** ChatGPT Plus

**Pergunta feita:**
> Quero desenvolver um projeto backend, este projeto deve ler arquivos .csv e json que seguem padroes proprios, penso na estrutura de projeto separando em pelo menos 5 camadas, sendo elas: BackendChallenge.Api BackendChallenge.Application BackendChallenge.Domain BackendChallenge.Infrastructure BackendChallenge.UnitTests porem acredito que esta estrutura seria para algo mais complexo, o que me sugere?

**Como aproveitei a resposta:**
A resposta foi útil para validar uma preocupação que eu já tinha: o risco de overengineering para um problema relativamente simples.

Embora a sugestão seguisse uma arquitetura em camadas mais tradicional (Api, Application, Domain, etc.), optei conscientemente por não seguir esse caminho neste momento, priorizando:

menor complexidade inicial
maior velocidade de entrega
facilidade de leitura e manutenção

Implementei uma estrutura mais enxuta (single project), mas mantendo separação lógica por responsabilidades (services, parsers, models, etc.), o que me permite evoluir para uma arquitetura mais robusta caso o escopo cresça.

---

## Normalização de telefone
**Ferramenta:** ChatGPT

**Pergunta feita:**
> Como normalizar telefones brasileiros para E.164 em C# de forma simples para um dataset controlado?

**Como aproveitei a resposta:**
Usei a resposta como referência para validar uma abordagem simples e direta.

Minha decisão aqui foi deliberadamente pragmática:
como o dataset é controlado, evitei soluções mais complexas ou dependências externas (como libs de parsing completas), focando apenas em:

limpeza dos dados
padronização consistente
aderência ao formato esperado (E.164)

Isso reduziu complexidade desnecessária sem comprometer a confiabilidade do resultado dentro do contexto do problema.
---

## Regras de classificação por coordenada
**Ferramenta:** ChatGPT

**Pergunta feita:**
> Qual a forma mais clara de implementar bounding boxes com latitude e longitude sem confundir min/max e lat/lon?

**Como aproveitei a resposta:**
A resposta ajudou a reforçar uma preocupação importante: legibilidade e redução de ambiguidade em regras geoespaciais.

Com base nisso, optei por:

encapsular a lógica de bounding box em uma classe específica
deixar explícito o significado de cada variável (min/max, lat/lon)
evitar lógica “inline” difícil de interpretar

Além disso, essa separação facilitou a criação de testes unitários focados apenas na regra de classificação, reduzindo risco de erro em edge cases.

---

## Revisão de maturidade da entrega
**Ferramenta:** ChatGPT

**Pergunta feita:**
> Avalie possíveis melhorias no projeto e indique pontos com possíveis falhas críticas.

**Como aproveitei a resposta:**
Utilizei a IA como um checkpoint de revisão, não como fonte de decisões.

A partir dos pontos levantados, priorizei melhorias que realmente impactavam a qualidade da entrega:

tratamento mais robusto no startup (evitando falhas silenciosas)
ajustes na paginação para comportamento consistente
melhoria na documentação (README mais claro e objetivo)
inclusão de teste de integração para o endpoint principal

Desconsiderei sugestões que aumentariam complexidade sem ganho claro para o escopo atual.