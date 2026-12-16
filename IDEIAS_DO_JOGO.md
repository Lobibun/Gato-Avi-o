# Gato Avião — visão e ideias do jogo

Este documento registra o objetivo do projeto e separa decisões do criador, estado atual e sugestões em discussão. Deve ser atualizado conforme as mecânicas forem definidas.

## Visão do jogo

Jogo 2D de ação aérea: o jogador controla um avião em uma fase com sensação de voo lateral, inspirada nas fases de avião de *Cuphead*. A estrutura da partida se inspira em *Vampire Survivors*: sobreviver a ondas de inimigos, coletar recursos e montar uma combinação de armas e melhorias durante a tentativa.

Uma fase deve durar aproximadamente **20 minutos** antes do confronto final com um chefe. A vitória acontece após derrotá-lo; a derrota pode ocorrer antes disso se o jogador perder toda a vida.

## Ciclo desejado

1. No menu, selecionar um personagem e, em seguida, selecionar uma fase.
2. Entrar na fase com uma configuração inicial de personagem e arma. A loja de melhorias permanentes também fica acessível pelo menu.
3. Sobreviver, derrotar inimigos, coletar XP e moedas e escolher melhorias temporárias ao subir de nível.
4. Chegar ao final da fase e enfrentar o chefe.
5. Ver uma tela de resultados com o desempenho e a recompensa da tentativa.
6. Voltar ao menu para gastar moedas, preparar outra tentativa e, futuramente, experimentar outros personagens e fases.

## O que já existe no projeto

- Uma cena jogável: `Assets/Scenes/Lvl1.unity`.
- Um personagem jogável: o avião atual (`Assets/Prefabs/Player.prefab`).
- Movimento, vida, XP e subida de nível em `Player.cs`.
- Escolha de melhorias durante a partida, com limites de armas e passivas, em `UpgradeManager.cs`. Baús também podem conceder melhorias.
- Armas com dados de níveis em `WeaponData` e controle em `WeaponManager`.
- Inimigos, geração por tempo e pesos, drops, moedas e contador de abates.
- Cronômetro e contadores de abates e moedas exibidos por `GameControler`.

**Limites atuais:** os três `AreaSpawner` da cena estão configurados para **1800 segundos (30 minutos)**. Ao atingir esse tempo, cada um apenas deixa de gerar inimigos. Ainda não há entrada de chefe, condição de vitória, menu de seleção/loja, tela de resultados completa nem persistência de moedas e compras entre partidas. O total de moedas atual fica somente na memória durante a fase.

## Próximo conjunto de funcionalidades planejadas

### Menu e progresso entre partidas

- Menu principal com acesso à seleção de personagem, à seleção de fase e à loja de melhorias permanentes. O caminho para jogar segue a ordem **personagem → fase → partida**.
- Compra de outros personagens com moedas. Por enquanto, só há um personagem e uma fase; a interface deve começar simples e permitir adicionar mais opções depois.
- Cada personagem terá uma arma inicial, uma passiva exclusiva e atributos base diferentes para diferenciar seu estilo de jogo. Um dos perfis planejados é um avião mais resistente, no papel de tanque.
- A seleção de personagens terá cartões compactos em uma lista com rolagem. Ao selecionar um cartão, um painel de detalhes fixo, separado da lista, mostrará as informações completas do personagem.
- Uso das moedas obtidas nas partidas para comprar personagens e aumentar permanentemente atributos compartilhados por todos eles.
- A loja permanente deve oferecer as categorias de atributos já presentes nas melhorias obtidas durante a partida (como vida, velocidade, dano, defesa, recuperação e outras), além de novos atributos que forem planejados para o menu. Os níveis comprados na loja e os níveis ganhos durante uma partida são independentes.
- Salvamento das moedas disponíveis, compras e seleções para que persistam ao fechar o jogo.

**Regra definida:** as melhorias escolhidas por XP e baús durante uma fase aumentam atributos apenas naquela tentativa. No menu, o jogador gasta moedas para melhorar permanentemente atributos que se aplicam a todos os personagens. A loja inclui os atributos das melhorias de partida e poderá incluir outros. As compras permanentes precisam ser salvas entre partidas. Cada personagem terá sua passiva exclusiva; compras permanentes específicas para um personagem não fazem parte do plano atual.

### Fim de fase e resultados

- Aproximadamente aos 20 minutos, encerrar as ondas normais e iniciar o confronto com o chefe.
- Ao terminar a tentativa, mostrar pelo menos: **inimigos abatidos** e **tempo sobrevivido**.
- Definir recompensa em moedas e disponibilizá-la para compras no menu.
- Mostrar resultados tanto na derrota quanto na vitória, indicando claramente o desfecho.

## Sugestões para avaliar

Estas são ideias, não decisões fechadas:

- **Resultados:** exibir moedas coletadas na fase, chefe derrotado ou não, nível alcançado, dano causado, dano recebido e armas usadas. Começar com poucas métricas para a tela ficar legível.
- **Recompensa:** separar moedas coletadas durante a fase de um bônus calculado no resultado. Tempo sobrevivido, abates e vitória sobre o chefe podem compor esse bônus. A fórmula e os valores devem ser definidos depois de testar a duração e o ritmo da partida; evitar contar as mesmas moedas duas vezes.
- **Cartão de personagem:** mostrar retrato, nome e arma inicial de forma resumida. No painel de detalhes, explicar a passiva e comparar os atributos, sem sobrecarregar a grade.
- **Fases:** variar inimigos, padrões de ondas, cenário e chefe, além da aparência.
- **Progressão permanente:** começar com poucos atributos e níveis de compra claros; ajustar custos e ganhos após testar o ritmo de obtenção de moedas e a dificuldade da fase.

## Decisões ainda abertas

- Quais atributos adicionais, exclusivos da loja permanente, serão oferecidos? Qual será o limite de níveis e como o custo crescerá?
- Definir quais atributos base variam entre personagens e como exibi-los no menu. Resistência faz parte da diferenciação planejada; ainda falta decidir se a barra representa vida máxima, defesa ou uma combinação das duas, além da escala usada para comparar personagens.
- A loja permanente também terá melhorias específicas para cada arma? O plano de atributos compartilhados ainda não define essa parte.
- As moedas coletadas durante a fase ficam com o jogador mesmo se ele perder? O bônus de resultado muda conforme vitória ou derrota?
- Personagens e fases são apenas comprados com moedas ou também podem ser desbloqueados por desafios?
- O chefe aparece exatamente aos 20 minutos ou depois que a última onda terminar?
- O cronômetro e o estado da fase terão um controlador único? Hoje cada spawner acompanha seu próprio tempo.

## Ordem sugerida para desenvolver aprendendo

1. Criar a cena do menu e a navegação **personagem → fase → partida**, com acesso separado à loja.
2. Montar a apresentação da loja com as categorias de atributos, sem definir preços antes das regras da economia.
3. Definir o que é ganho, gasto e salvo; criar um resultado mínimo com abates, tempo e moedas.
4. Salvar e carregar o saldo e os níveis permanentes; implementar a primeira compra e depois ampliar o catálogo.
5. Expandir as opções de personagens e fases conforme novos conteúdos forem criados.
6. Integrar o chefe e a condição de vitória ao marco de 20 minutos.

Em cada etapa, implementar uma parte pequena, testar no Unity e revisar o comportamento antes de avançar.
