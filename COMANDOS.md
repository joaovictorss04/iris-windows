# O que pedir para a Íris

Para chamar a Íris, diga **"Íris"**, espere ela abrir o ouvido e faça o pedido. Também dá para apertar **Ctrl+Alt+G** ou escrever no painel dela.

**Com música ou vídeo tocando** também funciona: ela tira do microfone o som que sai do próprio computador e fica só com a sua voz. Quando uma música começa, ela leva uns 3 segundos para se acostumar. Som de TV, de celular ou de outra pessoa ela não consegue tirar.

Não precisa decorar as frases. Ela entende pelo sentido: "abre o zap", "abre o WhatsApp" e "quero mandar mensagem no WhatsApp" levam ao mesmo lugar. Quando ela não reconhece a frase, pergunta para a IA dela, que roda no seu PC. Essas frases ficam anotadas em `%USERPROFILE%\Iris\frases-novas.txt`, para virarem habilidades depois.

Ela pede confirmação para ações como desligar, apagar, desinstalar, esvaziar a lixeira e fechar tudo. Também confirma antes de salvar ou apagar um atalho de voz.

## Ensine a Íris falando

Chame a Íris ou aperte **Ctrl+Alt+G**. Diga a frase que quer usar e o pedido completo. Confira o que aparece na tela e responda **“pode sim”** para salvar ou **“não”** para cancelar. Ensinar não executa o comando.

| Para | Diga |
|---|---|
| Criar um atalho | “Quando eu disser hora de estudar, começa um foco de vinte minutos.” |
| Usar o que ensinou | “Hora de estudar.” |
| Corrigir logo depois | “Não, eu quis dizer foco de meia hora.” |
| Alterar mais tarde | “Corrige o atalho hora de estudar para foco de quarenta e cinco minutos.” |
| Dar um nome curto a um site | “Aprende que cinema significa abre o YouTube.” |
| Criar um lembrete relativo | “Quando eu disser hidratação, me lembra em dez minutos de beber água.” |
| Conferir as frases aprendidas | “Mostra meus atalhos.” |
| Voltar ao comportamento original | “Esquece o atalho hora de estudar.” |

O atalho vale para a frase inteira. Você pode dizer “Íris” antes e “por favor” depois. A correção “eu quis dizer” usa o último pedido compatível por até 45 segundos. Para corrigir um erro de transcrição que se repete, use como atalho a frase que apareceu na barra. Atalhos e rotinas ficam em **atalhos.json** ao lado do programa e continuam disponíveis depois de reiniciar o computador.

## Ensine uma rotina por voz

**Em uma frase**, diga “Quando eu disser modo estudo, abre o YouTube, pesquisa por matemática e depois começa um foco de vinte e cinco minutos”. Confira os três passos na tela e diga “pode sim”. Na próxima vez, diga **“modo estudo”**. Ela fará a pesquisa no YouTube e iniciará o foco.

**Passo a passo**, espere a Íris mostrar que está gravando antes de ditar as ações. Com a conversa contínua ligada, você pode falar sem repetir o nome dela.

1. “Grava uma rotina chamada começar o dia.”
2. “Abre o Gmail.”
3. “Abre a calculadora.”
4. “Me lembra daqui a dez minutos de beber água.”
5. “Salvar rotina.”
6. Confira a lista. Diga “pode sim” para guardar ou “não” para descartar.

Depois, diga **“começar o dia”** ou **“executa a rotina começar o dia”**. O prazo do lembrete começa quando a Íris executa esse passo. Você também pode ditar uma pausa de 1 a 60 segundos, como “espera cinco segundos”.

| O que fazer | O que dizer |
|---|---|
| Consultar | “Mostra minhas rotinas” ou “mostra a rotina começar o dia”. |
| Começar a editar | “Edita a rotina começar o dia.” |
| Corrigir durante o ensino ou a edição | “Troca o segundo passo por abre o WhatsApp” ou “desfaz o último passo”. |
| Rever ou desistir durante a edição | “Revisa” ou “cancela a rotina”. |
| Guardar uma edição | “Salvar rotina.” Confira e confirme. |
| Parar uma execução | “Para a rotina.” Os passos já realizados continuam valendo. |
| Remover | “Esquece a rotina começar o dia.” Confirme a exclusão. |

Cada rotina combina de 2 a 8 passos. Você pode abrir aplicativos, sites conhecidos e pastas, fazer buscas, ajustar o volume e o brilho, controlar a música, iniciar um foco e criar lembretes. A Íris confere a sequência antes de começar. Se um passo informar uma falha, ela interrompe os seguintes. Os aplicativos podem levar alguns segundos para abrir.

As rotinas não executam código, cliques livres, digitação, envio de mensagens, exclusões, desligamento ou outras rotinas. Se a Íris recusar uma etapa durante o ditado, reformule o pedido e revise a lista antes de salvar.

## Tela cheia no aplicativo certo

- “Abre o Spotify em tela cheia” usa o aplicativo do Windows. “Tira o Spotify da tela cheia” usa o botão do próprio Spotify.
- “Coloca o YouTube em tela cheia” procura uma janela com a aba do YouTube selecionada. Com um vídeo aberto, ela procura o player. “Tira o YouTube da tela cheia” faz o caminho de volta.
- Se precisar abrir o site também, diga “abre o YouTube em tela cheia”.
- Se a Íris perguntar “YouTube ou Spotify?”, responda só com o nome. Em uma rotina, você pode citar o aplicativo em cada passo ou dizer “abre o Spotify” e depois “coloca em tela cheia”.

## Fale em etapas

Com a conversa contínua ligada, espere a primeira ação e continue sem repetir o nome.

| Primeiro pedido | Continuação |
|---|---|
| “Abre o YouTube.” | “Pesquisa por desenho.” Depois diga “e no Google?” para repetir a busca lá. |
| “Como está o tempo?” | “E amanhã?” Depois diga “e a mínima?” |
| “Volume em quarenta.” | “Agora vinte e cinco.” |
| “Brilho em sessenta.” | “Agora em trinta.” |

Enquanto você fala “abra o You…”, a Íris pode preparar o YouTube. Se terminar com “Music”, ela usa o YouTube Music. Se disser “deixa pra lá” na mesma frase, ela cancela. Se faltar o nome completo, ela pode pedi-lo. Também dá para dizer “abre o YouTube e pesquisa aulas de desenho” de uma vez.

---

## 1. Navegador e YouTube

| O que pedir | Exemplos | Variações |
|---|---|---|
| Clicar no vídeo de número N | "clica no terceiro vídeo do YouTube", "abre o segundo vídeo", "toca o último vídeo" | primeiro a décimo, último, penúltimo, "vídeo 3". Conta do que está na tela para baixo e pula anúncios |
| Clicar num Short | "clica no segundo short" | Shorts só contam quando você fala "short" |
| Clicar no resultado do Google | "clica no segundo resultado", "abre o primeiro resultado do Google" | só na página de pesquisa do Google |
| Pular o anúncio | "pula o anúncio", "pula essa propaganda", "skip" | aperta o "Pular" do YouTube; se o anúncio ainda está contando, espera uns segundos o botão aparecer |
| Pausar ou continuar o vídeo | "pausa", "pausa o vídeo", "dá play no vídeo", "despausa", "continua o vídeo" | vale para o YouTube e para o Spotify, para o que estiver tocando |
| Mexer no vídeo do YouTube | "volta 10 segundos", "volta um pouquinho", "adianta um minuto", "coloca em tela cheia", "sai da tela cheia", "volta pro começo do vídeo", "velocidade 1.5", "deixa o vídeo mais devagar", "volta a velocidade normal" | com o YouTube na frente. Anda de 5 em 5 segundos; velocidade de 0,25 a 2 |
| Pesquisar no Google | "pesquisa receita de bolo de cenoura", "procura o horário do jogo" | assunto curto: abre o Google no Chrome. Pedido comprido ou com detalhes, ela procura de verdade: veja [Procurar com filtros](#procurar-com-filtros-28122026) |
| Abrir um site | "abre o YouTube", "abre o Gmail", "entra no GitHub", "abre o g1" | 184 sites conhecidos (lista na seção 9) ou qualquer endereço: "abre wikiart.org". Sempre no Chrome |
| Vídeos recomendados | "me indica uns vídeos", "o que eu posso assistir", "recomenda dois vídeos" | de 1 a 6 vídeos novos dos canais que você mais assiste (sem dizer quantos, mostra 6, em duas linhas). Na primeira vez, ela pede permissão para ver o histórico |
| Ensinar do que você gosta | "não quero mais vídeos do canal tal", "bloqueia o canal X", "gosto do canal Toda Matéria", "quero mais vídeos do Manual do Mundo" | ou clique com o botão direito num vídeo do painel. Os favoritos entram primeiro; os bloqueados somem |
| Rolar a página | "desce a página", "desce mais", "sobe", "vai pro topo", "vai pro final" | no navegador que está na frente |
| Voltar e avançar | "volta a página", "página anterior", "avança a página" | |
| Abas | "abre uma nova aba", "fecha essa aba", "próxima aba", "aba anterior", "reabre a aba que eu fechei" | "fecha essa aba" fecha a aba que está aberta na frente |
| Recarregar e zoom | "recarrega a página", "dá um F5", "aumenta o zoom", "diminui o zoom", "tela cheia" | |
| Procurar no YouTube | "procura aula de Blender no YouTube", "pesquisa no YouTube receita de bolo" | abre a busca do YouTube no Chrome |
| Vídeo na tela | "clica no vídeo do canal Toda Matéria", "abre o vídeo sobre matemática" | Com o YouTube em primeiro plano, procura entre os vídeos visíveis. Logo depois de abrir o YouTube, pode dizer só o nome do canal. Se houver vários, diga “abre o vídeo sobre” e parte do título. |
| Buscar no YouTube | "pesquisa Imagine Dragons no YouTube" | Abre a pesquisa sem tocar o primeiro resultado automaticamente. |
| Controles na janela atual | "abre a aba Configurações", "abre o menu Arquivo", "abre a biblioteca da Steam" | Deixe o programa na frente. Se a Íris perguntar qual opção, responda em até 30 segundos com “o segundo”, “o da direita” ou “o de baixo”. |
| Desfazer e conferir | "desbloqueia o canal X", "tira o Toda Matéria dos favoritos", "quais são meus canais" | |

## 2. Janelas

| O que pedir | Exemplos | Variações |
|---|---|---|
| Ver tudo o que está aberto | "mostra as janelas abertas", "o que está aberto" | abre a tela das janelas |
| Na tela das janelas | "vai para o Figma", "fecha a do Instagram" | ela continua ouvindo, então dá para fechar várias seguidas |
| Fechar uma janela pelo que aparece nela | "fecha a janela que está com o Instagram" | pelo título da janela |
| Fechar um programa | "fecha o Chrome", "fecha o Spotify" | qualquer programa aberto |
| Fechar a janela da frente | "fecha essa janela" | |
| Fechar tudo | "fecha todas as janelas" | pergunta antes |
| Minimizar, maximizar, encaixar | "minimiza essa janela", "maximiza a janela", "joga a janela para a esquerda" | esquerda ou direita |
| Mostrar a área de trabalho | "minimiza tudo", "mostra a área de trabalho", "mostra a pintura" | esconde as janelas e deixa a sua pintura à vista |

## 3. Programas, pastas e projetos

| O que pedir | Exemplos | Variações |
|---|---|---|
| Abrir um programa | "abre o Blender", "abre o VS Code", "abre a calculadora", "quero modelar em 3D" | qualquer programa instalado, pelo nome ou pelo apelido (zap, vs code, gpt) |
| Programa que não está instalado | "abre o Figma", "abre o Photoshop", "abre o GitHub" | abre o site dele no Chrome (Figma, Photoshop, Lightroom, Word, Excel, VS Code, WhatsApp, Telegram, Discord, ChatGPT, Steam e os sites da seção 9) |
| Abrir uma pasta | "abre os downloads", "abre os documentos", "abre as imagens", "abre os arquivos" | |
| Abrir um projeto | "abre o projeto Estok" | os projetos cadastrados na configuração dela |
| Desinstalar | "desinstala o Blender" | pergunta antes |
| Barrinha de apps | "coloca o Spotify na barrinha", "tira a calculadora da barrinha" | qualquer programa. Vem desligada: para usar, ponha `"ComBarrinha": true` no `iris-config.json`, com a Íris fechada |
| Mostrar a barra da Íris | Use **Ctrl+Alt+B**, clique com o botão direito nos olhos e escolha **Mostrar barra da Íris** ou pare o mouse no centro, cerca de um dedo acima da borda inferior. | A borda é reservada à barra do Windows. Com a barra do Windows aberta, só o atalho ou o menu dos olhos exibe a Íris por cima dela por alguns segundos. O menu Iniciar sempre tem prioridade. |

## 4. Música e som

| O que pedir | Exemplos | Variações |
|---|---|---|
| Tocar por clima ou estilo | "música para trabalhar", "toca um lo-fi", "música calma", "música clássica", "música para dormir" | 56 estilos: foco, estudar, programar, treinar, correr, cozinhar, viajar, meditar, chuva, mar, floresta, ruído branco, jazz, MPB, rock, samba, sertanejo, pagode, forró, funk, rap, pop, indie, metal, k-pop, bossa nova, anos 80/90/2000, trilha de filme e de videogame, podcasts. Ela procura no Spotify e já dá play no primeiro resultado |
| Tocar algo específico | "toca Coldplay", "coloca Legião Urbana", "toca a playlist de rock" | procura no Spotify e já toca |
| As que você mais repete | "toca as músicas que eu mais escuto", "coloca minhas mais ouvidas", "toca as que eu mais repito" | toca a playlist "Suas músicas mais ouvidas" que o Spotify monta para você |
| Controlar a música | "próxima", "pula essa", "volta a música", "pausa", "continua" | também vale para o vídeo que está tocando |
| Saber o que está tocando | "que música é essa?", "quem canta essa música?", "o que tá tocando?" | diz o nome e o artista (no YouTube, o título e o canal) |
| Volume | "volume em 30", "aumenta o som", "abaixa o som", "som no talo", "volume baixinho" | de 0 a 100, ou subir e descer um pouco |
| Mudo | "tira o som", "deixa no mudo" | |

## 5. Computador

| O que pedir | Exemplos | Variações |
|---|---|---|
| Internet | "quanto está minha internet", "a internet está lenta" | mede a velocidade em MB |
| Rede e IP | "verifica o status da rede", "qual é o meu IP" | |
| Desempenho | "como está o computador", "meu PC está travando" | processador, memória e o que está pesando |
| Espaço no disco | "quanto espaço eu tenho" | |
| Limpeza | "faz uma limpa no computador" | apaga só os temporários velhos. Pergunta antes e diz o tamanho |
| Lixeira | "abre a lixeira", "esvazia a lixeira" | esvaziar pergunta antes |
| Organizar pastas | "organiza os downloads", "arruma a área de trabalho", "desfaz a organização" | separa por tipo de arquivo, com desfazer |
| Print | "tira um print", "captura a tela" | |
| Energia | "bloqueia o computador", "suspende", "desliga o PC", "reinicia o computador", "sai da minha conta", "cancela o desligamento" | desligar, reiniciar e sair perguntam antes |
| Achar arquivos | "cadê aquele PDF do hackathon", "onde eu salvei a planilha de gastos", "acha o arquivo do currículo", "cadê meu último print" | procura pelo nome na Área de Trabalho, Documentos, Downloads, Imagens, Vídeos, Músicas e OneDrive, e abre a pasta com o arquivo marcado |
| Ditar texto | "escreve: bom dia, pessoal", "digita olá mundo" | escreve no campo aberto da janela da frente, com acentos. Em campo de senha ela não escreve |
| Abrir uma conversa no WhatsApp | "abre a conversa do Rodrigo", "clica na conversa do Rodrigo", "abre o WhatsApp da Ana" | abre o WhatsApp, busca o nome (Ctrl+F) e entra na conversa. Não lê nem envia nada |
| Mensagem no WhatsApp | "manda mensagem pro Pedro dizendo que já chego" | deixa o texto escrito no WhatsApp do PC. Você escolhe o contato e aperta enviar; ela nunca envia sozinha |
| E-mail | "manda um e-mail pro chefe sobre a reunião dizendo que vou atrasar" | abre um e-mail novo no Gmail já escrito. Você confere e envia |
| Brilho | "aumenta o brilho", "diminui o brilho", "brilho em 40%", "brilho no máximo", "qual o brilho" | muda no próprio monitor, pelo cabo |
| Wi-Fi | "liga o wi-fi", "desliga o wi-fi" | desligar pergunta antes |
| Modo reunião | "modo reunião", "entrei numa reunião"; para sair: "acabou a reunião" | ela não atende pelo nome, não fica ouvindo depois de responder e guarda os lembretes para depois. Sai sozinho em 3 horas. Os avisos do Windows continuam |
| Configurações do Windows | "ajusta o brilho", "liga a luz noturna", "configura o wifi", "liga o Bluetooth", "modo escuro", "atualiza o Windows", "muda o papel de parede", "o que abre sozinho quando ligo o PC" | 54 telas de configuração. Ela abre a tela certa; quem mexe é você |

## 6. Lembretes, tarefas e foco

| O que pedir | Exemplos | Variações |
|---|---|---|
| Lembrete com hora | "me lembra amanhã às 9 de ligar para o banco", "me avisa em 10 minutos para olhar o forno", "quando for 6 e meia me avisa pra tomar remédio", "me manda um alerta às 15h30", "coloca um alarme pra 6 da manhã", "deixa marcado que sexta eu tenho dentista às 14h" | dia, hora, "daqui a X minutos". Sem dizer manhã ou tarde, 1 a 6 horas vira tarde (6 = 18h). Se o PC estava desligado, avisa quando ele voltar |
| Prazo | "tenho que entregar o projeto até segunda, meia-noite" | vira um aviso só, no dia |
| Ver e tirar lembretes | "quais são meus lembretes", "tira o lembrete do banco" | |
| Anotar tarefa | "anota comprar café", "nova tarefa: revisar o vídeo" | |
| Foco | "começa o foco", "foco de 50 minutos", "foco rápido", "pausa curta", "cancela o foco" | de 1 a 240 minutos |
| Água | "bebi água", "tomei 500 ml", "bebi uma garrafa" | soma o dia |

## 7. Informações do dia

**Guias do painel:** Desempenho (processador, memória, disco e quanto a Íris gasta), Clima (próximos 7 dias), Música, Vídeos e Meu dia. Clique numa guia para abrir e de novo para fechar.

| O que pedir | Exemplos | Variações |
|---|---|---|
| Hora e data | "que horas são", "que dia é hoje" | |
| Clima | "como está o tempo", "vai chover hoje", "preciso de casaco" | a cidade vem sozinha pela localização do PC. Para fixar outra: "minha cidade é Limeira". Para voltar à automática: "usa minha localização" |
| Comentar o tempo | "nossa, hoje tá quente, né?", "que frio, hein", "tá chovendo muito", "tá ventando demais", "que tempo seco", "tá abafado" | ela responde com os números de agora: temperatura, sensação, umidade, vento e chuva. Se não bate com o que marca, ela diz ("pra mim nem tanto: 20°") |
| Previsão | "vai chover amanhã?", "como vai estar o tempo no sábado", "previsão da semana" | amanhã, depois de amanhã, qualquer dia da semana ou os 7 dias |
| Resumo do dia | "como está meu dia", "bom dia" | clima, compromissos, tarefas e água |
| Modo descanso | "modo descanso", "mostra o relógio grande" | Relógio sobre a pintura, com os segundos em órbita e cartões de música, clima, água e tarefas. Clique ou pressione uma tecla para voltar. |
| Bloqueio do Windows | "bloqueia a tela" | Bloqueia a sessão pelo Windows. O modo descanso deixa a sessão aberta. |
| Pesquisa no painel | Clique na lupa | Clique de novo ou use Esc para recolher. O microfone funciona com a busca fechada. |
| Widgets da área de trabalho | Clique com o botão direito na ilha e escolha “Mostrar ou ocultar widgets” | Mostra ou esconde os cartões durante a execução da Íris. O ping é medido até o roteador. |

## 8. Conversa

"o que você sabe fazer", "conta uma piada", "me conta uma curiosidade", "cara ou coroa", "joga um dado", "decide por mim", "pedra, papel e tesoura", "me motiva", "me dá um conselho", "me ajuda a respirar", "hora de alongar", "estou cansado", "estou triste", "quem é você", "você guarda minhas conversas", "você viu minha senha". Se você escrever ou falar "kkkk", ela ri junto.

Qualquer outra pergunta vai para a IA dela, como "o que é inflação?" ou "me ajuda a escrever uma legenda".

**Chamar pelo nome:** dá para falar o pedido junto, numa frase só: "Íris, abre o YouTube". Para isso, enquanto espera o nome, ela guarda só os últimos 8 segundos de som, na memória, nunca no disco. Se ela acordar e o nome não estiver no que ela ouviu, ela volta a dormir sem falar nada. "Para de me ouvir" desliga, e aí só o Ctrl+Alt+G chama. "Pode me ouvir de novo" liga outra vez.

**Conversa contínua:** depois de responder um pedido falado, ela continua ouvindo uns segundos ("Pode continuar…"). Dá para emendar outro pedido sem dizer "Íris" de novo. Ela para quando você fica em silêncio, diz "obrigado"/"só isso", ou fala com outra pessoa. "Desliga a conversa contínua" desliga; "liga a conversa contínua" liga de novo.

**Memória:** ela lembra de você mesmo depois de fechar e desligar o computador. Fica tudo só aqui no PC, em `memoria.json`.
- Guardar: "lembra que meu irmão se chama Pedro", "guarda na memória que o Estok usa SQLite", "não esquece que…", "eu odeio pagode", "eu prefiro café sem açúcar". Na conversa com a IA ela também guarda sozinha o que for importante, como nomes, projetos e decisões.
- Ver: "o que você lembra de mim", "mostra sua memória".
- Perguntar: "como chama meu irmão?", "que banco eu escolhi pro Estok?", "do que a gente falou sobre o Estok?". Se não souber, ela diz que não lembra.
- Conversas: "o que a gente conversou hoje / ontem / essa semana", "o que eu te pedi ontem".
- Esquecer: "esquece que meu irmão se chama Pedro", "esquece o café da memória". "Apaga sua memória" ou "esquece tudo" apaga tudo, e ela pergunta antes.
- "Não guarda nossas conversas" para de guardar as conversas (o que você pediu para lembrar continua). "Pode guardar nossas conversas" volta.

**Quando não era com ela:** se, depois de chamar, você responde alguém ("já vou, mãe", "pode entrar", "mãe, o almoço tá pronto?"), diz "não é com você" ou "deixa pra lá", ou fala muito (como gravar um áudio), ela não faz nada e só avisa "Não era comigo, né? Fiquei quieta.". Os pedidos que ela conhece continuam valendo, e frase que começa com "Íris" é sempre para ela.

## 9. Sites que ela já conhece

**Google:** Gmail, Agenda, Drive, Docs, Planilhas, Apresentações, Forms, Fotos, Maps, Tradutor, Meet, Keep, Contatos, Notícias, Acadêmico, Analytics, Ads, Search Console.
**Redes:** Instagram (e as mensagens), Facebook, Messenger, X, Threads, Bluesky, TikTok, LinkedIn, Pinterest, Reddit, Telegram, WhatsApp Web.
**IAs:** Claude, ChatGPT, Gemini, Perplexity, Hugging Face.
**Programação:** GitHub (repositórios, novo repositório, pull requests), Stack Overflow, Vercel, Netlify, Supabase, Cloudflare, Railway, Render, AWS, Google Cloud, Azure, NPM, PyPI, MDN, documentação do Python, React, Next, Tailwind e Claude, CodePen, Regex, JSON, Kaggle, Colab.
**Design:** Figma, Canva, Behance, Dribbble, Framer, Webflow, Google Fonts, Coolors, Unsplash, Pexels, Freepik, Awwwards, Sketchfab, Poly Haven, Photopea, Remover fundo, CapCut.
**Trabalho:** Notion, Trello, Slack, Teams, Zoom, Linear, Asana, ClickUp, Miro, Excalidraw, Outlook, OneDrive, Power BI, Looker Studio, Meta Business, YouTube Studio.
**Filmes e música:** Netflix, Prime Video, Disney+, Max, Globoplay, Crunchyroll, Twitch, YouTube Music, SoundCloud, Letras, Cifra Club, Rádios, Letterboxd, IMDb, JustWatch.
**Compras e serviços:** Amazon, Mercado Livre, Shopee, Magalu, AliExpress, OLX, KaBuM, Pichau, Buscapé, Reclame Aqui, iFood, Uber, Airbnb, Booking, Decolar, Waze, Correios, CEP, Gov.br, Receita Federal, Carteira de Trabalho, Gupy, vagas, freelas.
**Notícias e estudo:** g1, UOL, BBC Brasil, CNN Brasil, Folha, Estadão, Globo Esporte, Tecnoblog, Canaltech, Olhar Digital, InfoMoney, cotação do dólar e do euro, Wikipédia, Coursera, Udemy, Alura, Rocketseat, Duolingo, Khan Academy, freeCodeCamp, DataCamp, IBGE.
**Outros:** Speedtest, testar microfone, testar câmera, hora certa, dicionário, receitas, previsão completa, xadrez, jogo da palavra, Steam, Epic Games.

---

## 10. Usar o computador por você, ver a tela e desenhar (20/12/2026)

| O que pedir | Exemplos | Como funciona |
|---|---|---|
| Conversa sem repetir o nome | depois de chamar uma vez, só fale; "vamos conversar" também abre | aparece "Ouvindo — fale sem dizer Íris". Termina com "encerra", "tchau", "pausa a escuta", Ctrl+Alt+G, Esc duas vezes ou 2 minutos sem falar com ela. Fala para outro assistente ("Skydive, ...", "ChatGPT, ...", "Cláudio, ...") e fala de fundo, bem mais baixa que a sua, ela ignora |
| Tarefa de vários passos | "faz pra mim: preenche esse formulário com…", "usa o computador para…", "na tela, …" | ela olha a janela da frente, faz um passo, confere o que mudou e segue. Mostra o que está fazendo |
| Controlar a tarefa | "pausa", "continua", "para", "o que você está fazendo?", ou corrigir: "não, é o outro" | mexer no mouse ou no teclado pausa na hora; Esc duas vezes para tudo |
| Ver a tela | "o que tem na minha tela?", "descreve a tela", "o que você está vendo?" | só a janela da frente, lida neste PC |
| Achar e clicar | "me mostra onde fica o botão salvar", "clica em salvar", "clica duas vezes na pasta fotos", "clica com o botão direito no arquivo" | marca o lugar com um quadro rosa |
| Arrastar e digitar | "arrasta o arquivo relatório para a pasta documentos", "digita João no campo nome" | campo de senha ela nunca preenche |
| Lousa (desenhar na tela) | "abre a lousa", "marcador amarelo", "caneta azul", "mais grosso", "borracha", "texto", "seleciona", "desfaz", "escreve na tela: olha aqui", "limpa os desenhos", "sai do desenho", "fecha a lousa" | desenha por cima de tudo sem mexer nos programas; fora do modo desenho, o mouse passa por ela |
| Vídeo no YouTube | "avança 30 segundos", "volta 10 segundos", "acelera o vídeo", "velocidade 1.5", "velocidade normal", "liga as legendas", "tira a legenda", "curte esse vídeo", "me inscreve no canal" | atalhos do próprio player e botões da página |

O que ela **sempre pergunta antes** numa tarefa: clicar em enviar, excluir, apagar, comprar, pagar, publicar, desinstalar ou sair da conta; Enter em programa de mensagem ou e-mail; Alt+F4, Delete; digitar algo com cara de documento ou cartão.

---

## 11. E-mail (20/12/2026)

Primeiro diga **"conecta meu e-mail"**: abre uma janelinha com 3 passos (criar uma senha de app no Google e colar ali). A senha fica trancada pelo Windows neste computador.

| O que pedir | Exemplos | Como funciona |
|---|---|---|
| Ver o que chegou | "tenho e-mail novo?", "chegou algum e-mail?", "checa meu e-mail" | lista os 5 não lidos mais novos, com número |
| Ler | "lê o primeiro", "lê o último e-mail", "lê o e-mail do Rodrigo" | e-mail curto ela mostra inteiro; comprido ela resume. Ao ler, fica marcado como lido |
| Resumir | "resume meus e-mails de hoje", "me faz um resumo dos meus e-mails" | resumo feito pela IA do próprio PC |
| Procurar | "procura e-mail sobre a viagem" | procura em todos os e-mails, até nos arquivados |
| Responder | "responde dizendo que chego às 3", "responde o e-mail do Rodrigo falando que está ok" | escreve o texto, mostra numa janela para você corrigir e **só envia depois do seu "pode"** |
| Escrever novo | "manda um e-mail pro Rodrigo dizendo que a planilha está pronta" | acha o endereço nos e-mails trocados com a pessoa; também pergunta antes de enviar |
| Organizar | "marca todos como lidos", "marca esse e-mail como não lido", "arquiva esse e-mail", "apaga esse e-mail" | apagar pergunta antes e manda para a lixeira (dá para recuperar) |
| Avisos | "me avisa quando chegar e-mail", "para de me avisar de e-mail" | aviso discreto, sem som, só de e-mail importante; não aparece em modo foco, reunião ou tela cheia |
| Desconectar | "desconecta meu e-mail" | apaga a senha guardada |

O conteúdo dos e-mails não fica guardado na memória da Íris e só vai para a IA que roda no próprio PC.

---

## 12. Criar planilha e documento, contas e perguntas que mudam (20/12/2026)

| O que pedir | Exemplos | Como funciona |
|---|---|---|
| Planilha do Excel | "cria uma planilha de gastos do mês", "faz uma tabela no Excel para controlar o estoque", "crie um documento em Excel com as notas da escola", "monta uma planilha de vendas" | a IA do PC escolhe as colunas e põe linhas de exemplo; cabeçalho colorido, R$, datas, fórmulas (como Quantidade × Preço) e total no fim. Sem a IA, usa um modelo pronto (gastos, estoque, vendas, notas, horas de estudo, treino, tarefas). Salva em Documentos\Íris e abre no Excel. "Abre a planilha de gastos" (que já existe) não cria outra |
| Documento do Word | "cria um documento no Word sobre a história do Brasil", "escreve uma carta no Word pedindo férias", "faz um currículo no Word", "cria um documento falando sobre inteligência artificial" | a IA escreve com título e seções, em português e na margem ABNT. Sem a IA, deixa as partes certas para você preencher (carta, currículo, relatório, ata). Salva em Documentos\Íris e abre no Word. Precisa falar "Word" ou "documento": "escreve um texto…" continua digitando onde está o cursor |
| Contas | "quanto é 15 vezes 32", "quanto é 20% de 350", "calcula 1.250,50 mais 349,50", "quanto é a raiz de 144", "quanto é 3 mais 4 vezes 2" | conta exata, sem a IA: "20% de 350 = 70" |
| Horário de loja | "que horas abre o mercado?", "até que horas a farmácia fica aberta", "o Assaí abre que horas no domingo?" | abre a pesquisa do Google em vez de chutar um horário |
| Coisas que mudam | "quantos anos tem o Lula", "quanto custa um iPhone", "qual o placar do jogo do Palmeiras" | ela pesquisa, lê e responde. O que muda a cada minuto, como o placar, abre no Google. A IA dela foi orientada a nunca inventar horário, preço, placar ou notícia |

Ela também fica quieta quando você fala **dela** e não **com ela**: "tô testando a Íris", "a Íris tá ficando boa", "faz uns testes dentro da Íris". Também fica quieta quando a mesma fala chega repetida ("O que a gente fez? O que a gente fez?"), o que costuma ser som de fundo. E entende o nome no fim: "abre o YouTube, Íris".

---

## 13. Seus gostos e o painel (22/12/2026)

- **Contar um gosto:** “eu adoro rock e sertanejo, mas odeio funk”, “não gosto de vídeos de terror”, “gostei dessa música”, “não gostei do terceiro vídeo”. Se mudar de ideia, é só dizer de novo.
- **Usar:** “toca algo que eu gosto”, “recomenda vídeos”, “recomenda vídeos de carros antigos”, “mostra outros vídeos”, “abre o segundo”.
- **Ver e tirar:** “quais são meus gostos”, “tira funk dos meus gostos”, ou a aba **Aprendi**.
- **Ela repara sozinha** no que você ouve ou pula no Spotify e nos vídeos que abre pelo painel. Fica só em `gostos.json`, no seu computador. “Para de aprender meus gostos” desliga.
- **Ensinar conversando:** “quero te ensinar uma coisa”; ela pergunta a frase e depois o que fazer.
- **Ensinar de uma vez:** “quando eu disser hora do show, abre o Spotify e coloca o volume em 30”. Também vale “toda vez que eu falar…”, “sempre que eu disser…”, “se eu disser…”. Ela repete o que entendeu e só guarda com o seu “pode”.
- **Ensinar sobre você:** “aprende que meu time é o Corinthians”.
- **Ver e apagar:** “o que eu te ensinei”, “esquece o atalho hora do show”.
- **Abas:** “abre o painel”, “abre a aba lembretes / vídeos / música / aprendi”.

## 14. Vídeos que você está vendo na tela (22/12/2026)

- **Pelo que está escrito na capa:** “clica nesse vídeo que está na capa escrito Bunny Girl”.
- **Pelo título ou canal, mesmo incompleto:** “abre o vídeo da despedida do Marcel”, “o vídeo do canal Nostalgia”.
- **Pelo que aparece na capa:** “clica no vídeo que tem um carro vermelho na capa”.
- **Descer a página:** “desce um pouco a tela”, “vai descendo”, “desce bastante”, “sobe tudo”. Vale para o programa que estiver na frente.
- **Procurar descendo:** “desce até achar o vídeo do Felipe Neto e clica nele”.
- **O que está aí:** “quais vídeos estão aparecendo na tela”. Com o mouse em cima: “clica nesse vídeo aí”.
- Se ela não achar, desce e procura de novo; depois oferece pesquisar. Se achar vários, pergunta qual: “o segundo”.

## 15. Escrever no lugar certo, Figma e desenhos (22/12/2026)

- **Na caixa de texto do programa:** “entra no Claude e na caixa de texto coloca que deu certo o teste”, “digita para o Claude na caixa de texto que deu certo”. Ela só escreve; se você disser “e envia”, pergunta antes.
- **Projeto novo no Figma:** “cria um novo projeto no Figma”, “cria um projeto no Figma de um dinossauro”. Precisa estar com a conta aberta no Chrome.
- **Desenhar no Figma:** “coloca um quadrado”, “desenha três estrelas azuis”, “cria um dinossauro roxo”, “coloca um texto escrito Promoção”. Sem projeto aberto, ela pergunta se cria um.
- **O que ela desenha:** quadrado, retângulo, círculo, oval, triângulo, losango, hexágono, linha, seta, estrela, coração, botão, sol, lua, nuvem, árvore, flor, casa, carro, rosto feliz, boneco, gato, cachorro, peixe, foguete, robô, montanha, dinossauro e texto. Aceita cor, tamanho e quantidade.
- **Abrir projeto do Figma:** “seleciona o projeto mais recente”, “abre o segundo projeto”, “seleciona o projeto com o nome Untitled”.

## 16. Vídeos recomendados na tela grande (22/12/2026)

- “Me recomenda 5 vídeos”, “me mostra 10 vídeos”, “recomenda 8 vídeos de tecnologia”: vem a quantidade pedida, até 12. Sem dizer quantos, 6.
- Mais de 3 abrem numa tela grande, como a das janelas. Clique ou diga “abre o terceiro”, “o último” ou um pedaço do título. “Fecha” sai. “Escolhe um” abre o primeiro da lista.

## 17. Conversar (22/12/2026)

- **Do boa noite à filosofia:** “boa noite”, “vamos conversar?”, “quero conversar sobre filosofia”, “existe livre arbítrio?”, “me explica derivada de um jeito simples”, “tô cansado hoje”. Em conversa, ela responde com mais calma e pode devolver uma pergunta; pedido para o computador continua curto.
- Depois que ela responde, você tem 2 minutos para continuar sem dizer o nome: “não entendi”, “discordo”, “me dá um exemplo”.
- Ela consulta fichas conferidas de filosofia, matemática, ciência e vida (`Papo.cs`) para errar menos. Ainda assim, pode errar.

## 18. E-mails de resumo do dia (22/12/2026)

Precisa do e-mail conectado (“conecta meu e-mail”) e do computador ligado. Ela só manda para o **seu próprio** endereço.

- **Sozinha, às 8h, 13h e 19h:** compromissos, tarefas abertas, quem mandou e-mail importante e o tempo. À tarde e à noite, só se houver novidade.
- **Lembrete com hora, com você longe do computador:** vai também por e-mail.
- “Me manda um resumo por e-mail” (na hora) · “muda os resumos para 9, 14 e 20 horas” · “que horas você me manda os resumos?” · “para de me mandar resumos” · “me manda e-mails durante o dia” (liga de novo).

## 19. Clicar pelo desenho do ícone (22/12/2026)

- “Clica no microfone”, “clica na engrenagem”, “na lupa”, “no sininho”, “nos três pontinhos”, “no clipe”, “na casinha”… Ela conhece uns 50 desenhos, mesmo quando o programa chama o botão por outro nome (“Ditar”, “Settings”).
- Pode dizer o motivo ou o programa: “clica no microfone pra eu falar com o Claude”. Se o Claude estiver atrás, ela traz para a frente.
- Botão sem nome nenhum: ela olha os ícones um a um com a inteligência local. Leva alguns segundos.
- Se achar mais de um, diz os nomes e pergunta. Lixeira, enviar e telefone: sempre pergunta antes.

## 20. Tradução ao vivo de vídeos (22/12/2026)

- **Sozinha:** vídeo no navegador em outro idioma ganha legenda em português embaixo da tela. Vídeo em português e clipe de música ficam sem.
- **Pedindo:** “traduz esse vídeo”, “liga a tradução ao vivo”, “traduz o que ele está falando”. Pedindo, vale para qualquer programa que esteja tocando som.
- **Tirar:** “para de traduzir”. **Só quando eu pedir:** “para de traduzir automaticamente”. **Voltar:** “ativa a tradução automática”.
- Ela escuta o som do computador, não o microfone. Nada é gravado nem sai do seu PC. A legenda aparece depois da frase, não junto.

## 21. Continuar o assunto sem repetir tudo (22/12/2026)

Depois do primeiro pedido, fale só o que muda. Ela fica ouvindo 4 minutos, ou 10 quando o assunto é som, música ou vídeo. Depois de 2 minutos calado, só atende pedido claro, para não se meter na conversa dos outros.

- **Som:** “abaixa o som do Spotify” → “abaixa mais um pouco” → “só em 30%” → “exagerou” → “volta como estava” → “tá bom assim”. Muda só o Spotify; “abaixa o do computador” muda o geral. Vale também para YouTube, Discord e outros programas que estejam com som.
- **Brilho, velocidade e página:** “aumenta o brilho” → “mais” → “tá muito claro”. “Desce a página” → “mais um pouco”.
- **Música:** “toca Coldplay” → “outra” → “volta aquela” → “pausa” → “solta”.
- **Programa:** “abre o Spotify” → “maximiza ele” → “fecha ele”.

## 22. Ponto da música ou do vídeo (22/12/2026)

- **Do começo:** “coloca do começo”, “volta a música pro início”, “toca essa música de novo”.
- **Voltar e avançar:** “volta 10 segundos”, “adianta a música 30 segundos” → “mais 10” → “passou”.
- **Ir para um ponto:** “vai pra 1:20 da música”, “coloca no minuto 2”, “vai pra metade da música”.
- **Pela letra:** “vai pra parte que fala eu te amo”, “volta na parte que diz saudade” → “de novo”.
- **Refrão, solo e introdução:** “vai pro refrão” → “o próximo” → “o último”, “vai pro segundo refrão”, “pula a introdução”, “vai pro solo de guitarra”.
- **Repetir um pedaço:** “repete essa parte” (volta 15 segundos), “fica repetindo só o refrão”, “toca essa duas vezes” → “para de repetir”.
- **Parar depois:** “quando essa música acabar, para”, “para a música daqui a 10 minutos” → “não para mais”.
- **Trocar:** “passa duas músicas”, “volta duas músicas”, “toca outra dessa banda”, “toca algo parecido”, “toca minhas curtidas”, “toca a playlist Nordeste”, “curte essa música”, “de que álbum é”.
- **Marcar um pedaço:** quando chegar nele, “marca essa parte como refrão”. A marca dele vale mais do que a que ela achar.
- **De onde vem:** o tempo de cada verso vem do site LRCLIB. Só vão para lá o nome da música e o do artista, e só quando ele pede um pedaço. Música sem letra lá: ela avisa e pede o minuto.
- **Outros:** “quanto falta pra acabar a música”, “deixa essa música repetindo”, “liga o modo aleatório”.

## 23. Tempo em qualquer cidade (22/12/2026)

- “Quantos graus está fazendo em Piracicaba?” → “e em São Luís do Maranhão?” → “e amanhã?” → “e aqui?”. “Está mais quente em Santos ou em Curitiba?” compara.

## 24. Cumprimentos (22/12/2026)

- “Boa noite”, “boa noite Íris, tudo bem?”, “bom dia”: ela cumprimenta de volta e conta só o que você tem hoje. Se você cumprimentar de novo na mesma hora, não repete a lista.
- “Vou dormir, boa noite”, “até amanhã”: ela se despede, diz o que você tem amanhã e para de ouvir.
- “Boa noite, abre o Spotify”: ela já faz o pedido.

## Ainda não sabe (dá para ensinar)

Os marcados com ⚠ dependem de um sim seu antes, porque baixam algo.

- ⚠ Responder em voz alta (Piper, vozes grátis em português).
- ⚠ Alerta de temperatura do processador, com os olhinhos suando. O Windows não mostra a temperatura sozinho: precisa de um programa grátis que lê os sensores (LibreHardwareMonitor).
- Silenciar os avisos do próprio Windows no modo reunião. O Windows não deixa um programa ligar o "Não incomodar" sozinho.
- Mandar a mensagem sem você apertar enviar. De propósito: ela só deixa escrito.

Detalhes de cada item em [PROXIMOS.md](PROXIMOS.md).

## 25. Perguntas do dia a dia, de muitos jeitos

- **Tempo:** "que horas vai chover?", "vai chover à noite em Santos?", "dá praia no fim de semana?", "com que roupa eu saio?", "quantos graus fez ontem?", "onde tá mais quente, Santos ou Campinas?", "que horas o sol se põe?". Ensine um lugar: "a casa da minha mãe fica em Codó" e depois "como tá o tempo na casa da minha mãe?".
- **Hora em outro lugar:** "que horas são no Japão?", "quantas horas de diferença pra Lisboa?".
- **Datas:** "que dia cai o Natal?", "quando é o próximo feriado?", "que dia vai ser daqui a 15 dias?".
- **Dinheiro e contas:** "quanto é 100 dólares em reais?", "80 reais com 25% de desconto", "se eu guardar 200 por mês, quanto dá em um ano?", "converte 5 polegadas pra centímetros", "raiz quadrada de 144".
- **Lugares:** "qual a distância até Santos?", "rota até o shopping", "onde fica Codó?", "procura uma farmácia no mapa".
- **Listas:** "adiciona leite e pão na lista de compras", "o que tem na lista?", "tira o leite da lista".
- **Alarme, timer e lembrete:** "coloca um alarme pras 6 e meia", "timer de 10 minutos pro bolo", "quanto falta?", "pausa o timer", "me lembra todo dia às 8 de tomar remédio", "toda segunda…", "adia o lembrete", "o que eu tenho amanhã?".
- **Computador:** "muta meu microfone" (pergunta antes), "abre uma guia anônima", "reabre a última aba", "vai pra segunda aba", "volta pra aba do YouTube", "zoom em 150", "fecha tudo menos o Chrome" (pergunta antes), "qual programa tá pesado?", "desliga o computador em 1 hora" (pergunta antes), "desliga a tela".

Depois de cada uma, dá para continuar sem repetir tudo: "e em Campinas?", "e amanhã?", "e o euro?", "pão também", "quanto falta?".

## 26. Mais coisas que ela aprendeu (22/12/2026)

- **YouTube:** "abre os Shorts", "passa o short", "entra no canal do Manual do Mundo", "abre os comentários", "copia o link desse vídeo", "coloca o vídeo em miniatura", "abre minha lista de assistir mais tarde".
- **Música:** "me recomenda uma música", "toca algo parecido com o que eu escuto", "não quero mais sertanejo", "quais artistas eu mais ouço", "mostra a letra dessa música" (abre a busca).
- **Arquivos:** "abre o último arquivo que eu baixei", "abre o último print", "mostra os últimos downloads". Com um arquivo marcado na pasta: "renomeia pra…", "compacta", "extrai", "qual o tamanho", "apaga esse arquivo" (pergunta antes e manda para a lixeira). Programas baixados ela só mostra na pasta, não abre.
- **Texto selecionado:** "corrige esse texto", "deixa mais formal", "resume", "traduz esse texto pro inglês". Também "coloca em negrito", "apaga a última palavra", "apaga a linha", "pula uma linha", "cola sem formatação".
- **Navegador:** "procura a palavra preço nessa página", "abre o histórico", "abre meus favoritos", "salva essa página nos favoritos".
- **Sobre você:** "meu nome é…", "meu aniversário é dia…", "quantos anos eu tenho?", "gastei 50 reais no mercado", "quanto eu gastei esse mês?", "apaga o último gasto".
- **Computador:** "qual minha placa de vídeo?", "quantos hertz tem meu monitor?", "coloca essa janela por cima de todas", "grava a tela", "instala o Discord" (abre a loja; quem clica é você), "faltam quantas horas para as 6?".
- **Ela mesma:** "fica em modo anônimo" (põe óculos e chapéu e não guarda a conversa), "sai do modo anônimo", "dança", "some da tela".

- **Jogar e sugerir:** "faz um quiz de história comigo" (também geografia, ciência e cultura; responda "letra b" ou a própria resposta; "chega" para parar), "que filme eu assisto hoje?", "me indica uma série de suspense", "algo mais leve", "outro".

Ainda não faz: trocar a qualidade do vídeo, colocar música numa playlist, ver a temperatura do processador.

## 27. As mesmas funções, de mais jeitos (22/12/2026)

A lista inteira foi revista, função por função. Alguns exemplos do que passou a valer:

- **Vídeo e páginas:** "dá play no segundo vídeo", "bota o vídeo na tela toda", "velocidade dobrada", "pula essa publicidade", "abre outra aba", "fecha a aba do YouTube", "volta pra trás", "a letra tá muito pequena".
- **Procurar dentro de um site:** "procura fone de ouvido na Amazon", "pesquisa tênis no Mercado Livre", "pesquisa Matrix na Netflix". Também Shopee, Magalu, OLX, KaBuM, GitHub, Wikipédia, Pinterest, Steam, TikTok, Twitch e Prime Video.
- **Janelas e programas:** "preciso do Word", "liga a calculadora", "o Chrome travou, fecha ele", "divide a tela", "centraliza essa janela", "abre de volta o que eu minimizei", "volta pro que eu tava fazendo", "abre o disco C".
- **Som e música:** "qual o volume?", "tira do mudo", "deixa o Discord mais baixo", "quem tá cantando?", "não gostei dessa, passa", "embaralha as músicas".
- **Computador:** "tá muito escura a tela", "vou sair, bloqueia aí", "recorta um pedaço da tela", "não acho o PDF da prova", "há quanto tempo o PC tá ligado?", "desliga daqui a meia hora" (pergunta antes).
- **Mensagens:** "fala pro Rodrigo que eu vou atrasar", "chama o Rodrigo no WhatsApp". Ela só deixa escrito; quem envia é você.
- **Seu dia:** "tô livre amanhã?", "não me deixa esquecer da prova sexta", "quanta água eu bebi?", "bebi dois copos d'água", "apaga a tarefa do pão", "cancela o despertador", "conta 10 minutos".
- **Documentos:** "faz um trabalho sobre a segunda guerra", "cria um currículo", "abre a última planilha que você fez".
- **Lousa:** "pega a caneta vermelha", "troca pra cor verde", "para de desenhar".

Ela fica quieta em frases da casa, como "fecha a porta", "tira o lixo" e "desliga a luz". Apagar todos os lembretes ou todas as tarefas agora pergunta antes.

## 28. Vendo um vídeo no YouTube (22/12/2026)

- **Comentários:** "lê os comentários", "qual o comentário mais curtido", "o que o pessoal tá falando do vídeo", "mostra os mais recentes", "traduz o primeiro comentário", "abre as respostas do primeiro comentário", "curte o segundo comentário".
- **Responder e comentar:** "responde o segundo comentário dizendo que eu concordo", "responde esse comentário agradecendo" (ela pensa no texto), "comenta que o vídeo ficou muito bom". Ela escreve e pergunta antes de publicar.
- **Trocar de vídeo:** "escolhe outro vídeo", "desce e escolhe outro", "não gostei desse, escolhe outro", "escolhe outro mais curto", "coloca outro do mesmo canal", "quais vídeos tem do lado", "abre o segundo recomendado". Ela pula o que você já viu e o que você não gosta.
- **Entender o vídeo:** "resume esse vídeo", "em que parte ele fala de gravidade", "vai pra parte que ele fala de gravidade", "quais os capítulos", "vai pro próximo capítulo".
- **Imagem, som e legenda:** "coloca em 1080p", "o vídeo tá borrado", "coloca a legenda em português", "destaca a voz do vídeo", "modo teatro", "desliga a reprodução automática", "para o vídeo daqui a 30 minutos", "repete esse vídeo".
- **Guardar, mandar e canal:** "salva esse vídeo pra ver depois", "salva na playlist treino", "manda esse vídeo pro Rodrigo" (deixa escrito no WhatsApp), "copia o link nesse minuto", "ativa o sininho", "cancela a inscrição" (pergunta antes), "abre esse canal", "gosto desse canal", "não me mostra mais esse canal".
- **Informações:** "quem postou esse vídeo", "quantas visualizações tem", "quando saiu", "abre a descrição".

## 29. Músicas novas e recomendações

- **Músicas:** "recomenda 5 músicas", "toca algo que eu não conheço", "recomenda músicas parecidas com Racionais", "recomenda músicas de trap", "me mostra um artista novo", "tem lançamento dos meus artistas?". Depois: "toca a segunda", "recomenda outra". Estilo que você disse que não quer fica de fora.
- **Vídeos:** "recomenda um vídeo curto", "tenho 15 minutos, me recomenda um vídeo", "quero um vídeo novo de tecnologia", "recomenda vídeos diferentes do que eu vejo".

**O gosto de hoje:** "coloca uma música" escolhe pelo que você tem ouvido nas últimas semanas; o que você ouvia antes vai perdendo força sozinho.

- **Contar que mudou:** "eu escutava sertanejo, mas hoje não escuto mais", "enjoei de Jorge e Mateus", "ultimamente eu tô ouvindo trap", "voltei a ouvir rock", "hoje em dia só escuto rap". Vale para vídeos: "parei de assistir futebol".
- **Reclamar da que está tocando:** "essa música não tem nada a ver comigo", "isso é funk, eu não gosto". Ela anota e troca.
- **Perguntar:** "por que você escolheu essa música?", "o que eu tenho escutado ultimamente?".
- **Recomeçar:** "esquece o que eu ouvia antes" (pergunta antes).

## 30. Ela entende em que programa você está (22/12/2026)

O mesmo pedido muda de sentido conforme a janela da frente. "Próxima" numa foto é a próxima foto; no PowerPoint é o próximo slide; no Spotify é a próxima música.

- **Em qualquer programa ou site:** "o que é isso?", "resume isso", "explica essa parte", "traduz isso", "do que fala esse documento?", "quanto custa isso?", "tem no tamanho 42 aqui?", "onde eu tô?", "o que dá pra fazer aqui?". Também dá para falar o nome de um botão que está na tela: "adiciona no carrinho", "exportar". Botões que enviam, apagam ou compram perguntam antes.
- **Word:** "coloca em negrito", "centraliza", "letra 14", "deixa isso em vermelho", "coloca como título", "cria uma tabela 3 por 4", "vai pra página 10", "troca João por Maria", "escreve uma introdução sobre cachorros", "quantas palavras tem?", "salva em PDF", "salva como relatório final".
- **Excel:** "soma essa coluna", "qual a média?", "qual o maior valor?", "coloca 200 na A1", "coloca em reais", "cria um gráfico", "ordena por nome" (pergunta antes), "coloca filtro", "congela a primeira linha", "quem vendeu mais nessa planilha?".
- **PowerPoint:** "próximo", "volta", "vai pro slide 5", "novo slide", "coloca o título Vendas de março", "duplica esse slide", "começa a apresentação".
- **WhatsApp, Discord e outras conversas:** "o que ela falou?", "resume essa conversa", "o que eu respondo?", "responde que eu já vou" (escreve e pergunta antes de enviar), "abre a segunda conversa", "próxima conversa", "manda uma foto".
- **Chamadas (Meet, Discord, Teams, Zoom):** "desliga meu microfone", "liga a câmera", "compartilha a tela", "levanta a mão", "atende", "sai da reunião" (pergunta antes).
- **E-mail aberto no navegador:** "resume esse e-mail", "responde dizendo que confirmo", "encaminha", "próximo e-mail", "marca como não lido".
- **Claude e ChatGPT:** "conversa nova", "pergunta pra ele qual a capital da Austrália" (escreve e pergunta antes de enviar), "resume essa resposta", "copia a resposta".
- **Navegador e PDF:** "resume essa página", "traduz essa página", "procura preço aqui", "aumenta a letra", "vai pra página 30".
- **VS Code e terminal:** "roda o código", "comenta essa linha", "vai pra linha 20", "procura login no projeto", "o que esse código faz?", "por que deu esse erro?".
- **Blender:** "gira 90 graus", "aumenta o objeto", "mexe pra cima", "duplica isso", "coloca um cubo", "vista de cima", "modo de edição", "renderiza".
- **Figma e Canva:** "duplica isso", "agrupa", "deixa mais pra direita", "aproxima".
- **Fotos e pastas:** "próxima foto", "gira a foto", "abre o segundo arquivo", "volta uma pasta", "cria uma pasta chamada Viagem", "ordena por data", "quantos arquivos tem aqui?".
- **Séries:** "próximo episódio", "pula a abertura".

**Vários pedidos na mesma frase:** "coloca em negrito, centraliza e salva", "abre a segunda conversa e responde que eu já vou", "liga a câmera e o microfone", "soma essa coluna e cria um gráfico". Ela faz um de cada vez, na ordem, e para se algum não der certo. O texto de uma mensagem não é cortado: "responde que eu vou e levo o bolo" continua sendo uma mensagem só.

E dá para continuar sem repetir: "mais", "menos", "ficou grande", "desfaz", "e quando chega?", "explica melhor".

## 31. As animações dela (22/12/2026)

São 43 animações, no mesmo traço dos olhinhos. Elas aparecem sozinhas:

- **Quando você fala com ela:** "bom dia" (café), "oi" e "tchau" (acena), "obrigado" (fica com vergonha), "eu te amo" (corações), "boa noite" (lua e estrelas), "conseguimos" (confete), "feliz Natal" (gorro).
- **Enquanto trabalha:** lupa quando procura, lápis quando escreve, engrenagens quando faz várias coisas, três pontinhos quando pensa.
- **Quando termina:** foguete ao abrir, aviãozinho ao enviar, pasta ao salvar, lixeira ao apagar, câmera na foto da tela, relógio no lembrete, faixa na testa no foco, fone na música, óculos escuros quando dá conta de vários pedidos. Se não conseguir, fica triste; se não entender, aparece um "?".
- **No clima:** guarda-chuva, sol, cachecol ou leque, conforme o tempo.
- **Parada:** de vez em quando pisca, espia, dá um pulinho, boceja ou segue uma borboleta. Dorme com "zzz" e se sacode ao acordar.
- **Enquanto você fala:** os olhos se mexem com o som da sua voz.

Para pedir: "acena pra mim", "manda um beijo", "dança", "faz pose", "fica brava", "chama a borboleta", "faz uma careta". "Mostra suas animações" faz um desfile.

Para desligar: "para com as animações". Para voltar: "volta com as animações". Ela também respeita a opção do Windows de reduzir animações, e não brinca sozinha durante o foco nem em reunião.

### As telas cheias também se mexem

**Galáxia** ("modo galáxia", "abre a galáxia", "quero ver as estrelas", ou sozinha depois de 10 minutos parado):

- A galáxia nasce do centro quando abre e é sugada para dentro dela quando fecha.
- O rosto faz as mesmas animações: café de manhã, lua à noite, gorro no Natal, dança quando toca música, sono se você demora, e acorda quando o mouse se mexe.
- As estrelas se juntam e escrevem "Boa noite" com o seu nome, ou desenham coração, lua, nota, pinheiro, estrela e sorriso.
- Passam estrelas cadentes, e ela olha. Dois planetas dão a volta nela.
- Com música, tudo pulsa no ritmo.
- Clicar perto dela dá um susto. Quatro cliques seguidos deixam ela tonta.

**Tela da pintura** ("abre a tela de bloqueio", "modo descanso"): o quadro se aproxima devagar, as estrelas piscam, a lua dá a volta no sol, passa uma luz de uma mão à outra, a capa da música gira e os cartões chegam um de cada vez.

São telas da Íris: não pedem senha. Para trancar o computador de verdade, diga "bloqueia a tela".

### As fantasias dela

- **Janela anônima:** quando você abre uma no Chrome ou no Edge, os óculos deslizam para o rosto e o chapéu cai na cabeça. Ela fica disfarçada até você sair da janela e, enquanto isso, não aprende gostos nem anota conversas.
- **Conforme o que você abre** (por uns segundos): hacker no VS Code, boina e pincel no Figma e no Paint, capacete de obra no Blender, viseira no Excel, óculos e pena no Word, gravata borboleta no PowerPoint, carteira no e-mail, balões no WhatsApp, robô no Claude, óculos 3D na Netflix, pipoca no YouTube, fone nos jogos.
- **Conforme o assunto da página ou do vídeo:** receita (chef), compras (sacola), mapa e viagem (avião), futebol (bola), aula (chapéu de formatura), notícias (jornal), música (DJ), espaço (astronauta).
- **Datas:** Natal, Ano Novo, Carnaval, Páscoa, festa junina e Halloween.
- **No computador:** avisa com o rosto quando a internet cai ou volta, e quando você coloca um pen drive.
- **Por voz:** "se fantasia de pirata" (também rainha, heroína, mágica, ninja, astronauta, bruxa, chef…), "troca de roupa", "tira a fantasia", "chega de fantasias", "volta com as fantasias".

### Tradução ao vivo: no painel ou embaixo

- **Música em outro idioma** (Spotify ou clipe no YouTube): ela traduz sozinha, verso por verso, no painel, onde ela responde. Música em português ela deixa quieta.
- **Vídeo em outro idioma:** também aparece no painel. Se o vídeo estiver em tela cheia, vai para baixo, porque o painel fica escondido.
- **Embaixo, como legenda:** "coloca a legenda na parte de baixo", "vou assistir um filme", "vou assistir um filme na Netflix".
- **De volta para o painel:** "coloca a tradução no painel", "sobe a legenda".
- **Tamanho da legenda de baixo:** "legenda maior", "legenda menor".
- **Pedir ou parar:** "traduz essa música", "o que essa música fala", "para de traduzir", "só traduz quando eu pedir".
- Para achar a letra, o nome da música e do artista são enviados ao LRCLIB, um site aberto de letras. A tradução é feita no seu computador.

### Mouse e tela cheia

- "Tira o mouse da frente", "esconde o mouse", "leva o mouse pra direita", "mais um pouco", "coloca o mouse no meio", "cadê o mouse", "volta o mouse pra onde tava".
- "Tira do tela cheia", "sai do modo tela cheia", "não quero mais tela cheia", "diminui a tela".
- "Diminui a luz da tela" muda o brilho.

### Criar no Excel, PowerPoint e Word

- **Planos de dinheiro, com as contas certas:** "monta um plano para comprar uma casa de 300 mil com entrada de 60 mil guardando 2 mil por mês", "faz um plano para juntar 10 mil em um ano", "monta um plano para quitar uma dívida de 8 mil pagando 700 por mês". O que você não disser entra como exemplo, em amarelo: troque e tudo recalcula.
- **Ajustar o plano pronto:** "coloca a entrada de 90 mil", "e se for em 20 anos?", "com parcela fixa".
- **Apresentação:** "monta uma apresentação sobre El Niño", "faz 6 slides sobre a Revolução Francesa".
- **Word:** "escreve um relatório no Word sobre energia solar". Sai com títulos, listas, tabelas e número de página.
- Confira os fatos dos textos e dos slides: quem escreve é a inteligência dela, sem pesquisar na internet.

## Tarefas na tela, com você no comando (23/12/2026)
- Enquanto ela trabalha, aparece um cartão com o objetivo, o plano, o que está fazendo e se o microfone está ouvindo. Nele dá para **pausar**, **parar** e **pausar o microfone**.
- “para”, “pera aí”, “não, não é esse”: ela segura as mãos na hora, solta teclas e botões e guarda onde parou.
- “continua”, “continua, mas com o nome Bia”: retoma de onde estava, já com a correção.
- “como tá indo?”, “que horas são?”: responde sem largar a tarefa.
- Se você mexer no mouse ou no teclado, ela para e espera. Senha e “prove que não é robô” são sempre com você.
- “responde falando” liga a voz dela para tudo; “fica muda” desliga. Sem pedir nada, ela só fala nas tarefas começadas por voz.

## Desenhar e escrever por cima da tela (23/12/2026)
- “circula o botão de salvar em vermelho”, “sublinha essa linha”, “põe uma seta apontando para o menu”, “destaca o preço”.
- “coloca uma caixa de texto escrito revisar depois, no canto direito”, “desenha um foguete na tela”.
- “move a caixa um pouco para a direita”, “deixa a seta mais grossa”, “muda o texto para pronto”, “apaga o círculo”, “limpa a tela”.
- É só por cima: nada muda dentro do programa, e o clique passa através das marcas. Dentro do Word, Figma, Paint e outros editores, diga “na tela”.

## Falar do seu jeito (23/12/2026)
- Pode hesitar, repetir e mudar de ideia no meio. Vale a última correção: “abre o Chrome, não, o Spotify”; “volume em 30, não, 40”; “às 3, não, às 4 e meia”.
- “abre o Chrome… deixa, toca uma música” faz só a música. “apaga isso, não, esquece” não faz nada.
- Se a frase parar no meio (“bota pro…”), ela espera o resto e junta.
- “esse botão”, “a do meio”, “fecha ele”: ela olha a tela e o que acabou de acontecer.
- Um pedaço solto, sem pedido, não mexe em nada: ela pergunta ou fica quieta.

## Pesquisar e aconselhar (23/12/2026)
- “qual celular até 2 mil vale mais a pena?”, “me ajuda a escolher um monitor para editar vídeo”, “descobre quando sai o próximo GTA”.
- Ela pesquisa, lê algumas páginas, compara, diz qual escolheria e por quê, e mostra as fontes. Leva uns 10 segundos. Confira antes de comprar.
- “joga no Google …” continua só abrindo a página do Google.

## Procurar com filtros (28/12/2026)

Fale do seu jeito, com todos os detalhes. Ela separa o que é o assunto e o que é filtro, abre a busca do próprio site **já filtrada**, lê os títulos que apareceram e conta os primeiros.

| Para | Diga |
|---|---|
| Vagas | "procura vagas no LinkedIn de inteligência artificial postadas há menos de 30 horas", "vagas de analista de dados remotas em São Paulo dessa semana", "vagas de estágio em Marketing em Belo Horizonte" |
| Produtos | "procura um notebook gamer no Mercado Livre até 4 mil reais", "uma cadeira na Amazon entre 500 e 900 reais", "acha um iPhone 15 usado na OLX em Curitiba" |
| Notícias, vídeos e projetos | "busca notícias sobre a Selic das últimas 24 horas", "vídeos de machine learning dessa semana com mais de 20 minutos no YouTube", "projetos de assistente de voz em Python no GitHub com mais de 500 estrelas" |
| Viagem | "procura voos de São Paulo para Lisboa em março", "procura hotel em Gramado para o Carnaval" |
| Afinar a mesma busca | "só as remotas", "agora em Curitiba", "das últimas 24 horas", "até 3 mil", "e no Indeed?", "e de ciência de dados?" |
| Abrir | "abre a segunda", "pega a vaga 2", "abre a da Raízen" (pelo nome da empresa), "abre as três primeiras", "as outras" |

- **Vagas sem dizer o site:** LinkedIn. **Sem dizer o lugar:** Brasil.
- **Sites com filtro próprio:** LinkedIn, Indeed, Gupy, Mercado Livre, Amazon, OLX, Shopee, YouTube, GitHub, Google Acadêmico, Reddit, X, Udemy e Google. Em Catho, InfoJobs, Webmotors, Zap Imóveis, QuintoAndar, KaBuM e Magalu, ela procura dentro do site pelo Google.
- **Quando o site não deixa filtrar** (a OLX não filtra por data, o Indeed só conta por dias), ela avisa em vez de fingir.
- **Sem site certo** ("acha uma receita de bolo de cenoura sem glúten que fique pronta em menos de uma hora"): ela lê as páginas e responde com os links.
- Para o site vão só as palavras da busca. Ela nunca se candidata, compra nem manda mensagem.

## O que aparece no vídeo de lançamento (28/12/2026)

| Para | Diga | O que ela faz |
|---|---|---|
| Arrumar a base e montar o painel | "arruma a base de vendas e monta o painel no Power BI", "arruma essa planilha" | acha a planilha, conserta datas, números, nomes e linhas repetidas numa **cópia** "(arrumada)", monta o painel em `Documentos\Íris\Painéis` e confere o total. Sem o Power BI no PC, o painel sai numa página |
| Pesquisar a fundo | "pesquisa a fundo: por que o café ficou tão caro?" (junte "sem abrir as páginas" se não quiser vê-las) | procura, lê, vai atrás do que faltou, abre até 4 páginas e responde com a conclusão primeiro |
| Fazer um programa | "faz um programa em Python que avisa o que vai acabar no estoque" | escreve, testa, conserta o próprio erro e salva em `Documentos\Íris\Programas`. Precisa do Python. "Roda o programa" usa de novo. Programa que mexe em arquivos, internet ou outros programas ela recusa |
| Ouvir algo do seu gosto | "toca algo que eu gosto" | escolhe pelo que você ouve e diz por quê |
| Vídeos de dois assuntos | "me recomenda 6 vídeos de clima e inteligência artificial" | dois de cada, e dois que cruzam |
| Um vídeo qualquer | "coloca um vídeo pra mim no YouTube" | escolhe pelo seu gosto e abre |
| Tradução ao vivo | "traduz esse vídeo" | diz de que idioma está traduzindo e avisa se ele mudar |
| Pensar numa decisão | "tô pensando em mudar o preço do meu curso de 200 pra 250" … "será que perco muito aluno?" … "e se eu fizer isso só pros novos?" | junta tudo, mostra o que entendeu e pesquisa a ideia inteira. O fio vale por 10 minutos |
| Várias coisas ao mesmo tempo | peça uma coisa demorada e, sem esperar, peça outra | um cartão no canto mostra cada uma. "O que você está fazendo?", "para a pesquisa", "mostra o painel" |
| Temperatura do mundo | "compara a temperatura do mundo em 1975 e hoje" → "e projeta os próximos 10 anos" | baixa medições públicas, monta o relatório e testa a projeção contra o passado |
| Outras IAs | "pergunta pro ChatGPT …", "o que o Claude acha de …", "pergunta isso pro Gemini", "pergunta pra todas as IAs …" | abre o site com a sua pergunta. Vai só o que você pediu para perguntar |
| Ver por dentro | "mostra o seu cérebro" | uma constelação com as partes dela e o caminho dos seus últimos pedidos |

### Ela aprende com o uso
- O que ela precisou pensar para fazer, na segunda vez igual ela aprende e passa a fazer direto. De dois pedidos parecidos, ela cria um jeito que serve para qualquer nome.
- **Errou?** "Não era isso", logo depois, e ela desaprende.
- **Ver e apagar:** "o que você aprendeu sozinha?", "esquece o que você aprendeu sozinha".
- **Se adiantar (começa desligado):** "pode se adiantar". Ela oferece o que você costuma pedir naquela hora e deixa arrumada uma cópia da base que mudou. Só oferece. Para desligar: "para de se adiantar".
- Mensagem, e-mail, apagar, fechar, escrever e clicar nunca viram atalho sozinhos. Tudo fica em `aprendido.json`, só no seu computador.
