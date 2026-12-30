# Segunda leva de habilidades: só dados, com ações que a Íris já conhece. gera-hab.py lê este arquivo.
G = 'Sites'
for l in '''Outlook|outlook.live.com|abre o outlook;email da microsoft
OneDrive|onedrive.live.com|abre o onedrive
Google Forms|docs.google.com/forms|abre o google forms;quero criar um formulário
Apresentações Google|slides.google.com|abre o google slides;quero fazer uma apresentação
Google Contatos|contacts.google.com|abre os contatos do google
Google Notícias|news.google.com|abre o google notícias
Google Acadêmico|scholar.google.com|abre o google acadêmico;artigos científicos
Google Analytics|analytics.google.com|abre o analytics
Google Ads|ads.google.com|abre o google ads
Search Console|search.google.com/search-console|abre o search console
Meta Business|business.facebook.com|abre o meta business;gerenciador de anúncios
YouTube Studio|studio.youtube.com|abre o youtube studio
YouTube Music|music.youtube.com|abre o youtube music
Vídeos para ver depois|youtube.com/playlist?list=WL|vídeos para assistir mais tarde;minha lista de assistir depois
Mensagens do Instagram|instagram.com/direct/inbox|abre o direct;mensagens do instagram
WhatsApp no navegador|web.whatsapp.com|abre o whatsapp no navegador;whatsapp web
Messenger|messenger.com|abre o messenger
Bluesky|bsky.app|abre o bluesky
Slack|app.slack.com|abre o slack
Microsoft Teams|teams.microsoft.com|abre o teams
Zoom|zoom.us|abre o zoom
Linear|linear.app|abre o linear
Asana|app.asana.com|abre o asana
ClickUp|app.clickup.com|abre o clickup
Miro|miro.com|abre o miro
Excalidraw|excalidraw.com|abre o excalidraw;quero fazer um diagrama
Framer|framer.com|abre o framer
Webflow|webflow.com|abre o webflow
WordPress|wordpress.com|abre o wordpress
Google Fonts|fonts.google.com|abre o google fonts;procurar uma fonte
Coolors|coolors.co|abre o coolors;paleta de cores
Unsplash|unsplash.com|abre o unsplash;fotos grátis
Pexels|pexels.com|abre o pexels
Freepik|freepik.com|abre o freepik
Awwwards|awwwards.com|abre o awwwards;sites premiados
Sketchfab|sketchfab.com|abre o sketchfab;modelos 3d prontos
Poly Haven|polyhaven.com|abre o poly haven;texturas grátis
Remover fundo|remove.bg|tirar o fundo de uma imagem;imagem sem fundo
Juntar PDF|ilovepdf.com|juntar pdf;converter pdf;abre o ilovepdf
Photopea|photopea.com|abre o photopea;editar foto no navegador
CapCut no navegador|capcut.com|abre o capcut no navegador
Meus repositórios da Íris|github.com/joaovictorss04/iris-windows|abre o repositório da íris;código da íris
GitHub novo repositório|github.com/new|cria um repositório novo
Pull requests|github.com/pulls|meus pull requests
NPM|npmjs.com|abre o npm
PyPI|pypi.org|abre o pypi
MDN|developer.mozilla.org|abre a mdn;documentação de javascript
Documentação do Python|docs.python.org|documentação do python
Documentação do React|react.dev|documentação do react
Documentação do Next|nextjs.org/docs|documentação do next
Documentação do Tailwind|tailwindcss.com/docs|documentação do tailwind
Documentação do Claude|docs.claude.com|documentação do claude
CodePen|codepen.io|abre o codepen
Regex|regex101.com|testar regex;abre o regex101
JSON|jsonlint.com|validar um json
Cloudflare|dash.cloudflare.com|abre a cloudflare
Railway|railway.app|abre o railway
Render|render.com|abre o render
AWS|console.aws.amazon.com|abre a aws
Google Cloud|console.cloud.google.com|abre o google cloud
Azure|portal.azure.com|abre o azure
Product Hunt|producthunt.com|abre o product hunt;produtos novos de tecnologia
Hacker News|news.ycombinator.com|abre o hacker news
Devpost|devpost.com|abre o devpost;procurar hackathon
DataCamp|datacamp.com|abre o datacamp
Our World in Data|ourworldindata.org|abre o our world in data
IBGE|www.ibge.gov.br|abre o ibge;dados do brasil
Dados abertos|dados.gov.br|dados abertos do governo
Rocketseat|rocketseat.com.br|abre a rocketseat
freeCodeCamp|freecodecamp.org|abre o freecodecamp
Domínio Público|dominiopublico.gov.br|livros grátis
Skoob|skoob.com.br|abre o skoob
Letterboxd|letterboxd.com|abre o letterboxd
IMDb|imdb.com|abre o imdb;nota de um filme
JustWatch|justwatch.com/br|onde assistir um filme;abre o justwatch
Letras|letras.mus.br|abre o letras;letra de música
Cifra Club|cifraclub.com.br|abre o cifra club;cifra de violão
SoundCloud|soundcloud.com|abre o soundcloud
Rádios|radio.garden|abre o radio garden;ouvir rádio do mundo
Steam na web|store.steampowered.com|loja da steam;promoções de jogos
Epic Games|epicgames.com/store|abre a epic games;jogo grátis da semana
Xadrez|chess.com|quero jogar xadrez;abre o chess
Jogo da palavra|term.ooo|abre o termo;jogo de palavras
CNN Brasil|cnnbrasil.com.br|abre a cnn
Folha|folha.uol.com.br|abre a folha
Estadão|estadao.com.br|abre o estadão
Canaltech|canaltech.com.br|abre o canaltech
Olhar Digital|olhardigital.com.br|abre o olhar digital
InfoMoney|infomoney.com.br|notícias de economia;abre o infomoney
Cotação do dólar|google.com/finance/quote/USD-BRL|quanto está o dólar;cotação do dólar
Cotação do euro|google.com/finance/quote/EUR-BRL|quanto está o euro;cotação do euro
Reclame Aqui|reclameaqui.com.br|abre o reclame aqui;reclamar de uma empresa
Comparar preços|zoom.com.br|comparar preços
Buscapé|buscape.com.br|abre o buscapé
KaBuM|kabum.com.br|abre a kabum;comprar peça de computador
Pichau|pichau.com.br|abre a pichau
AliExpress|pt.aliexpress.com|abre o aliexpress
OLX|olx.com.br|abre a olx
Booking|booking.com|abre o booking;procurar hotel
Passagens|google.com/travel/flights|procurar passagem;passagem de avião
Decolar|decolar.com|abre a decolar
Waze|waze.com/pt-BR/live-map|como está o trânsito;abre o waze
Receitas|tudogostoso.com.br|quero uma receita;o que eu faço para comer
Hora certa|time.is/pt|hora certa do mundo;fuso horário
Testar microfone|mictests.com|site para testar o microfone
Testar câmera|webcamtests.com|site para testar a câmera
Receita Federal|gov.br/receitafederal|abre a receita federal
Carteira de trabalho|gov.br/trabalho-e-emprego|carteira de trabalho digital
CEP|buscacepinter.correios.com.br|procurar um cep;qual é o cep
Vagas|linkedin.com/jobs|procurar vaga de emprego;vagas no linkedin
Gupy|portal.gupy.io|abre a gupy
Freelas|99freelas.com.br|procurar freela'''.split('\n'): n, u, d = l.split('|'); h('site ' + n, G, 'Abre ' + n, 'site', u, 0, *d.split(';'))

G = 'Som e música'
for q, d in {'pagode': 'toca um pagode', 'forró': 'toca um forró', 'funk': 'toca um funk', 'rap nacional': 'toca um rap', 'hip hop': 'toca um hip hop', 'reggae': 'toca um reggae', 'blues': 'toca um blues', 'soul': 'toca um soul', 'bossa nova': 'toca uma bossa nova', 'música gospel': 'toca um gospel', 'música pop': 'toca um pop', 'indie': 'toca um indie', 'metal': 'toca um metal', 'k-pop': 'toca um kpop', 'synthwave': 'toca um synthwave', 'house': 'toca um house', 'techno': 'toca um techno', 'música barroca': 'música barroca', 'música renascentista': 'música renascentista', 'piano calmo': 'toca um piano', 'violão': 'toca um violão', 'trilha de videogame': 'música de videogame', 'anos 80': 'música dos anos 80', 'anos 90': 'música dos anos 90', 'anos 2000': 'música dos anos 2000', 'músicas para cozinhar': 'música para cozinhar', 'músicas para viajar': 'música para viajar', 'músicas para correr': 'música para correr', 'músicas para estudar': 'música para estudar', 'músicas para programar': 'música para programar', 'músicas para meditar': 'música para meditar', 'músicas tristes': 'música triste', 'músicas românticas': 'música romântica', 'sons do mar': 'som do mar', 'sons da floresta': 'som da floresta', 'podcast de tecnologia': 'podcast de tecnologia', 'podcast de notícias': 'podcast de notícias', 'top brasil': 'músicas mais tocadas do brasil'}.items(): h('buscar ' + q, G, 'Abre no Spotify', 'spotify', q, 0, d)

G = 'Conversa'
for id, fala, *d in [
 ('fome', 'Então vai comer, o computador espera.|Com fome ninguém pensa direito. Vai lá.', 'estou morrendo de fome'),
 ('sono', 'Vai dormir. Eu fico de vigia na borda.|Os olhinhos também estão pesando aqui.', 'estou com sono', 'que sono'),
 ('tedio', 'Posso te indicar um vídeo. É só pedir.|Que tal uma piada? Pede que eu conto.', 'estou entediado', 'que tédio', 'não tenho nada para fazer'),
 ('feliz', 'Que bom! Já fechei até os olhinhos.|Eba! Aproveita.', 'estou feliz', 'deu certo', 'consegui', 'funcionou'),
 ('triste', 'Poxa. Vai com calma hoje, estou por aqui.|Sinto muito. Quer uma música calma? É só pedir.', 'estou triste', 'meu dia foi ruim'),
 ('nervoso', 'Respira: puxa o ar em quatro segundos, solta em seis. Repete três vezes.', 'estou nervoso', 'estou estressado', 'estou ansioso'),
 ('respirar', 'Puxa o ar em quatro segundos, segura dois e solta em seis. Faz isso cinco vezes.', 'me ajuda a respirar', 'exercício de respiração'),
 ('alongar', 'Solta os ombros, gira o pescoço devagar e estica os braços para cima por dez segundos.', 'me ajuda a alongar', 'hora de alongar', 'minhas costas estão doendo de ficar sentado'),
 ('olhos', 'Olha para algo longe por vinte segundos. Eu fico olhando por você.', 'meus olhos estão cansados', 'vista cansada'),
 ('idade', 'Nasci em dezembro de 2026. Sou novinha.', 'quantos anos você tem', 'quando você nasceu'),
 ('onde mora', 'Na borda de cima da sua tela. Vista ótima.', 'onde você mora', 'onde você fica'),
 ('humana', 'Não, sou um programa. Mas capricho no olhar.', 'você é humana', 'você é de verdade', 'você é um robô'),
 ('dorme', 'Durmo quando você desliga o computador.', 'você dorme', 'você fica cansada'),
 ('senha', 'Eu? Imagina. Só uma olhadinha de canto. E nunca leio o que você digita.', 'você viu minha senha', 'você olha minha senha'),
 ('privacidade', 'Seu áudio não é gravado, e quem pensa é um modelo aqui no seu PC.', 'você guarda minhas conversas', 'onde ficam meus dados'),
 ('cor favorita', 'Terracota, igual ao manto da pintura.', 'qual sua cor favorita'),
 ('pintor favorito', 'Michelangelo. Mas não conta para o Rafael.', 'qual seu pintor favorito'),
 ('conselho', 'Salva o arquivo. Esse conselho nunca falha.|Faz a parte chata primeiro.|Se travou há uma hora, levanta e anda cinco minutos.', 'me dá um conselho', 'me dá uma dica'),
 ('elogio para ele', 'Você tem bom gosto: pôs uma pintura no computador.|Você começa coisas difíceis. Isso é raro.', 'me elogia', 'fala uma coisa boa sobre mim'),
 ('charada', 'O que é que quanto mais se tira, maior fica? O buraco.|O que tem dentes mas não morde? O pente.|O que sobe quando a chuva desce? O guarda-chuva.', 'conta uma charada', 'faz uma charada', 'me faz uma adivinha'),
 ('numero', 'Pensei no 7.|Pensei no 42.|Pensei no 13.|Pensei no 88.|Pensei no 21.', 'fala um número', 'escolhe um número', 'sorteia um número'),
 ('pedra papel tesoura', 'Pedra!|Papel!|Tesoura!', 'pedra papel tesoura', 'joga jokenpô'),
 ('desculpa', 'Tudo certo, já esqueci.', 'desculpa', 'foi mal'),
 ('parabens', 'Parabéns! Hoje eu deixo passar até bolo no teclado.', 'hoje é meu aniversário'),
 ('canta', 'Lá, lá, lá… melhor deixar com o Spotify.', 'canta para mim', 'canta uma música'),
 ('sentido da vida', 'Dizem que é 42. Eu acho que é terminar o que começou.', 'qual o sentido da vida'),
 ('melhor time', 'Nessa eu fico em cima do muro. Quer dizer, da tela.', 'qual é o melhor time'),
 ('cafe', 'Café eu não faço, mas apoio a ideia.', 'faz um café', 'quero um café'),
 ('jarvis', 'Ele tem a armadura, eu tenho a pintura.', 'você é melhor que o jarvis', 'você conhece o jarvis')]: h(id, G, 'Responde', 'fala', fala, 0, *d)
