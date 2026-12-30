# Teste do microfone

**Objetivo** — conferir se a Íris entende a **sua voz** com o microfone e o ruído do seu dia a dia.
**Tempo:** uns 30 minutos.
**Resultado:** uma lista das palavras e frases que ela erra. É com essa lista que dá para corrigir.

---

## Antes de começar (5 minutos)

0. O teste funciona com o Whisper que já está no PC. Não precisa baixar outro modelo.
1. **Microfone certo.** A Íris usa o microfone que o Windows marca como padrão.
   Abra *Configurações → Sistema → Som → Entrada*, escolha o microfone que você vai usar no dia a dia e fale alguma coisa: a barrinha de volume tem que mexer.
2. **Salve o que estiver aberto.** Alguns pedidos fecham janelas na hora, sem perguntar.
3. **Abra a Íris** se a barra ainda não estiver visível. Quando a escuta do nome está ativa, ela carrega o Whisper na abertura.
4. **Confira a escuta.** Aperte `Ctrl+Alt+G` e diga “que horas são?”. O registro `tempos-voz.txt` ao lado do programa mostra se o ouvido carregou. Uma palavra mal reconhecida pode ocorrer mesmo com o Whisper.

## Teste rápido de aprendizado

1. Diga “quando eu disser revisão de hoje, começa um foco de vinte minutos”. Verifique a pergunta e diga “pode sim”. O foco ainda não deve começar.
2. Diga “revisão de hoje”. Confira se o relógio marca vinte minutos.
3. Diga “não, eu quis dizer foco de meia hora” e confirme. Diga “revisão de hoje” outra vez e confira os trinta minutos.
4. Diga “cancela o foco”. Depois diga “esquece o atalho revisão de hoje” e confirme. Confira com “mostra meus atalhos”.

## Como anotar

Enquanto você fala, a barrinha mostra as hipóteses de transcrição. O áudio fica na memória durante a escuta. A Íris pode salvar textos de conversas, frases desconhecidas e atalhos no próprio computador. Anote as divergências que observar.

| O que eu disse | O que apareceu escrito | O que ela fez | Deu certo? |
|---|---|---|---|
| que horas são | que horas são | mostrou a hora | sim |

**Fale do jeito normal**, sem falar devagar nem caprichar. O teste é sobre o seu dia a dia.

---

## Rodada 1: pedidos comuns (10 minutos)

Um pedido de cada vez: `Ctrl+Alt+G`, fala, espera ela agir.

1. que horas são
2. que dia é hoje
3. como está o tempo
4. abre a calculadora
5. minimiza essa janela
6. abre o bloco de notas
7. aumenta o som
8. volume na metade
9. tira um print
10. mostra as janelas abertas
11. abre o zap
12. entra no youtube
13. abre o Spotify
14. meus lembretes
15. quanto está minha internet

## Rodada 2: do seu jeito (5 minutos)

**Esta é a rodada mais importante.** Sem olhar lista nenhuma, peça **10 coisas** como você pediria de verdade: com "Íris" no começo ou não, rápido, com gíria, do jeito que sair. Anote tudo, inclusive o que ela não entendeu.

## Rodada 3: situações difíceis (10 minutos)

| Situação | O que dizer | O que observar |
|---|---|---|
| **Pausa no meio** | "abre o…" (espera 1 segundo) "…bloco de notas" | Ela deve esperar pelo nome e abrir só o Bloco de Notas. |
| **Antecipação** | “abra o You…” | Se a fala terminar incompleta, deve pedir o nome. Teste também “YouTube Music” e “abre o YouTube, deixa pra lá”. |
| **Nomes em inglês** | "abre o Obsidian", "abre o VS Code", "abre o ChatGPT", "abre o Discord" | Nomes estrangeiros são o erro mais comum. |
| **Números** | "coloca o volume em trinta e cinco", "começa um foco de vinte minutos" | Se o número saiu certo. |
| **Lembrete** | "me lembra daqui a dez minutos de beber água" | Se ela guardou e se avisa na hora. |
| **Com música** | Coloque uma música cantada na caixa de som, no volume de sempre. Espere uns 5 segundos e diga "Íris, que horas são?" sem gritar | Se ela atende pelo nome e para de ouvir logo que você para de falar. |
| **Com vídeo** | Coloque um vídeo com alguém falando e peça "Íris, pausa o vídeo" | Se ela pega só a sua voz, e não a do vídeo. |
| **Música alta e fone** | Repita com o volume bem alto e depois com fone de ouvido | Até que volume ela entende. Com fone, tem que ser igual ao silêncio. |
| **Só a música** | Deixe a música tocando uns 5 minutos, sem falar | Ela não pode acordar sozinha. |
| **Mais longe** | Afaste-se um pouco do microfone e peça "abre a calculadora" | Até onde ela ainda entende. |
| **Pedido comprido** | "Íris, abre o youtube e depois me fala que horas são" | Se ela entende ou se enrola. |

## Rodada 4: pergunta séria, respondendo NÃO (2 minutos)

Aqui o teste é se ela entende o seu **"não"** pela voz.

1. Diga "**fecha todas as janelas**". Ela tem que perguntar antes. Responda **"não"** em voz alta.
2. Diga "**suspende o computador**". Ela pergunta. Responda **"não"**.

Escolhi estes dois de propósito: se ela entender errado, o pior que acontece é fechar janelas (por isso salvar antes) ou o PC dormir. **Não teste ainda desligar, esvaziar a lixeira, limpar ou desinstalar.** Esses ficam para quando soubermos que o "não" funciona.

---

## O que mandar depois

1. A tabela, colada numa [issue](../../issues/new). Apague antes qualquer frase pessoal.
2. Qual ouvido apareceu no passo 4.
3. Quanto tempo ela leva entre você parar de falar e agir: na hora, uns 2 segundos ou mais que isso.
4. Que microfone você usou: o do notebook, um fone com microfone ou outro.

## O que eu faço com isso

| Se acontecer… | O que dá para fazer |
|---|---|
| Ela erra sempre a mesma palavra ou nome | Dar essa palavra como dica para o Whisper, ou acrescentar o jeito como ela escuta na lista de habilidades |
| Ela entende o texto certo, mas faz outra coisa | Corrigir a habilidade em `habilidades.json` |
| Ela corta quando você pausa | Aumentar o tempo que ela espera antes de parar de ouvir |
| Ela demora muito | Ver se ela está usando a placa de vídeo |
| Ela não entende o "não" | Corrigir isso **antes** de qualquer outra coisa, porque é o que protege os pedidos sérios |
