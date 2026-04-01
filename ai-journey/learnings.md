# Learnings

## O que funcionou bem

- A IA ajudou a acelerar a estrutura inicial sem travar a tomada de decisão.
- Foi útil para revisar cenários de teste e pontos de validação.
- Também ajudou a identificar lacunas de maturidade, como health check superficial e ausência de teste do endpoint principal.

## O que precisou de ajuste manual

- Algumas sugestões iniciais vieram mais genéricas do que o desafio precisava.
- A parte de paginação exigiu fechamento melhor entre configuração, controller e service.
- O fluxo de carga inicial também precisou de refinamento para separar corretamente estado de carregamento e dados em memória.

## O que eu faria diferente em uma próxima iteração

- Validaria o formato real das fontes externas logo no início.
- Adicionaria o teste de integração do endpoint principal mais cedo.
- Fecharia primeiro os comportamentos críticos de startup antes de polir documentação.