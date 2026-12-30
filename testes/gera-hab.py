# Gera Iris/habilidades.json. Uso: python gera-hab.py <pasta Iris> <frases.txt>
import json, sys
H = []
def h(id, grupo, oque, faz, alvo='', num=0, *diz): H.append(dict(id=id, grupo=grupo, oque=oque, faz=faz, alvo=alvo, num=num, diz=list(dict.fromkeys(diz))))

# ---- Computador: o que ele já pediu para mim nesta conversa vem primeiro
G = 'Computador'
h('medir internet', G, 'Mede a velocidade e mostra os MB', 'internet', '', 0, 'quanto está minha internet', 'a internet está rápida', 'a internet está lenta', 'como está a internet', 'mede a velocidade da internet', 'testa a internet', 'testa a velocidade', 'velocidade da internet', 'quantos mega tem minha internet', 'quantos MB tem a internet', 'faz um speed test', 'minha internet caiu de velocidade', 'a internet está ruim', 'a internet está travando', 'qual a velocidade da internet', 'desempenho da internet', 'quão rápida está a internet', 'quanto que está minha internet')
h('status da rede', G, 'Diz se a rede está bem e sem falhas', 'rede', '', 0, 'verifica o status da rede', 'status da rede', 'verifica a rede', 'como está a rede', 'a internet está funcionando', 'estou conectado', 'tem internet', 'a internet caiu', 'estou sem internet', 'testa o ping', 'qual o meu ping', 'como está o ping', 'verifica a conexão', 'status da internet', 'a rede está estável', 'estou no wifi ou no cabo')
h('meu ip', G, 'Diz o IP na rede de casa', 'ip', '', 0, 'qual é o meu ip', 'meu ip', 'me fala o ip do computador', 'endereço ip')
h('limpar computador', G, 'Apaga temporários velhos (pergunta antes)', 'limpeza', '', 0, 'faz uma limpa no meu computador', 'limpa o computador', 'faz uma limpeza no computador', 'limpa os arquivos temporários', 'apaga os temporários', 'limpa o lixo do computador', 'libera espaço no computador', 'libera espaço no disco', 'faz uma faxina no computador', 'tira o lixo do computador', 'dá uma limpada no pc', 'limpa o cache do computador')
h('esvaziar lixeira', G, 'Esvazia a lixeira (pergunta antes)', 'lixeira', '', 0, 'esvazia a lixeira', 'limpa a lixeira', 'apaga a lixeira', 'apaga tudo da lixeira', 'joga fora o lixo da lixeira')
h('ver lixeira', G, 'Abre a lixeira', 'lixeira-ver', '', 0, 'abre a lixeira', 'mostra a lixeira', 'o que tem na lixeira')
h('organizar downloads', G, 'Separa os Downloads em pastas (pergunta antes)', 'organizar', 'downloads', 0, 'organiza a pasta de downloads', 'organiza os downloads', 'organiza minhas pastas', 'organiza as pastas', 'arruma os downloads', 'arruma a pasta de downloads', 'organiza meus arquivos', 'separa os downloads em pastas', 'organiza os arquivos baixados', 'meus downloads estão uma bagunça', 'arruma a bagunça dos downloads', 'organizar pastas')
h('organizar area de trabalho', G, 'Separa a Área de Trabalho em pastas (pergunta antes)', 'organizar', 'mesa', 0, 'organiza a área de trabalho', 'arruma a área de trabalho', 'organiza o desktop', 'arruma o desktop', 'limpa a área de trabalho', 'minha área de trabalho está uma bagunça')
h('desfazer organizacao', G, 'Devolve os arquivos para onde estavam', 'organizar-desfaz', '', 0, 'desfaz a organização', 'volta os arquivos como estavam', 'desfaz a arrumação', 'devolve os arquivos', 'bota os arquivos de volta')
h('desempenho do computador', G, 'Processador, memória e espaço', 'computador', '', 0, 'como está o computador', 'o computador está lento', 'meu pc está travando', 'desempenho do computador', 'quanto está o uso da memória', 'uso do processador', 'como está a memória', 'quanto de memória está usando', 'como está o processador', 'o computador está pesado', 'saúde do computador', 'status do computador', 'verifica o computador', 'o pc está engasgando')
h('espaco no disco', G, 'Espaço livre', 'disco', '', 0, 'quanto espaço eu tenho', 'quanto espaço livre tem no disco', 'espaço no disco', 'espaço livre', 'o disco está cheio', 'quanto espaço sobrou', 'tenho espaço no computador', 'quanto falta para encher o disco')
h('tirar print', G, 'Captura a tela', 'print', '', 0, 'tira um print', 'print da tela', 'captura a tela', 'tira uma foto da tela', 'faz uma captura de tela')
h('bloquear', G, 'Tranca a tela', 'bloquear', '', 0, 'bloqueia o computador', 'tranca a tela', 'trava o computador', 'vou sair da mesa', 'bloqueia a tela')
h('suspender', G, 'Coloca para dormir (pergunta antes)', 'suspender', '', 0, 'suspende o computador', 'coloca o computador para dormir', 'põe o pc para dormir', 'hiberna o computador')
h('desligar', G, 'Desliga (pergunta antes)', 'desligar', '', 0, 'desliga o computador', 'desliga o pc', 'pode desligar a máquina', 'encerra o computador')
h('reiniciar', G, 'Reinicia (pergunta antes)', 'reiniciar', '', 0, 'reinicia o computador', 'reinicia o pc', 'reinicia a máquina', 'liga de novo o computador')
h('cancelar desligamento', G, 'Desiste de desligar', 'desligar-cancela', '', 0, 'cancela o desligamento', 'não desliga o computador', 'cancela a reinicialização', 'cancela desligar')
h('sair da conta', G, 'Sai do Windows (pergunta antes)', 'sair', '', 0, 'sai da minha conta do windows', 'faz logoff', 'encerra a sessão do windows', 'desloga do windows')

G = 'Janelas'
h('mostrar janelas', G, 'Mostra as janelas abertas', 'janelas', '', 0, 'mostra as janelas abertas', 'que janelas estão abertas', 'quais programas estão abertos', 'o que está aberto', 'mostra os aplicativos ativos', 'mostra tudo que está aberto', 'minhas janelas')
h('fechar esta janela', G, 'Fecha a janela da frente', 'fechar-atual', '', 0, 'fecha essa janela', 'fecha esta janela', 'fecha a janela', 'fecha isso', 'fecha a janela da frente', 'pode fechar isso aqui', 'fecha a janela atual')
h('fechar tudo', G, 'Fecha todas (pergunta antes)', 'fechar-tudo', '', 0, 'fecha tudo', 'fecha todas as janelas', 'fecha todos os programas', 'fecha tudo que está aberto', 'fecha todos os aplicativos')
h('area de trabalho', G, 'Mostra a pintura, escondendo as janelas', 'mesa', '', 0, 'mostra a área de trabalho', 'minimiza tudo', 'minimiza todas as janelas', 'esconde as janelas', 'esconde tudo', 'mostra a pintura', 'vai para a área de trabalho', 'mostra o desktop', 'volta as janelas')
h('minimizar janela', G, 'Abaixa a janela da frente', 'minimizar', '', 0, 'minimiza essa janela', 'minimiza a janela', 'abaixa essa janela', 'esconde essa janela', 'minimiza isso')
h('maximizar janela', G, 'Aumenta a janela da frente', 'maximizar', '', 0, 'maximiza a janela', 'maximiza essa janela', 'deixa a janela grande', 'aumenta essa janela', 'coloca a janela em tela cheia')
h('janela na esquerda', G, 'Encosta na metade esquerda', 'esquerda', '', 0, 'joga a janela para a esquerda', 'coloca a janela na esquerda', 'janela na metade esquerda', 'põe essa janela do lado esquerdo')
h('janela na direita', G, 'Encosta na metade direita', 'direita', '', 0, 'joga a janela para a direita', 'coloca a janela na direita', 'janela na metade direita', 'põe essa janela do lado direito')

G = 'Som e música'
for v, d in [(100, ['volume no máximo', 'som no talo', 'coloca o som no máximo', 'volume total']), (75, ['volume alto', 'deixa o som alto']), (50, ['volume na metade', 'som na metade', 'volume médio']), (20, ['volume baixinho', 'deixa o som baixinho', 'som bem baixo']), (5, ['volume no mínimo', 'som no mínimo'])]:
    h('volume em %d' % v, G, 'Volume em %d' % v, 'volume', '', v, *d)
h('aumentar som', G, 'Sobe o volume', 'volume-passo', '', 10, 'aumenta o som', 'sobe o volume', 'não estou ouvindo direito', 'está muito baixo o som', 'mais alto', 'aumenta aí')
h('abaixar som', G, 'Desce o volume', 'volume-passo', '', -10, 'abaixa o som', 'diminui o volume', 'está muito alto o som', 'mais baixo', 'abaixa aí')
h('mudo', G, 'Tira ou volta o som', 'mudo', '', 0, 'tira o som', 'deixa no mudo', 'sem som', 'silencia o computador', 'corta o som', 'volta o som', 'tira do mudo')
h('tocar', G, 'Continua a música', 'tocar', '', 0, 'continua a música', 'dá play', 'solta o som', 'volta a tocar', 'despausa a música', 'retoma a música')
h('pausar', G, 'Pausa a música', 'pausar', '', 0, 'pausa a música', 'dá um pause', 'segura a música')
h('proxima musica', G, 'Pula a música', 'proxima', '', 0, 'próxima música', 'pula essa música', 'troca de música', 'passa para a próxima', 'não gostei dessa música', 'outra música')
h('musica anterior', G, 'Volta a música', 'anterior', '', 0, 'música anterior', 'volta a música', 'toca a anterior', 'repete a música anterior')
for q, d in {'músicas para focar': ['música para focar', 'quero me concentrar com música', 'música de concentração'], 'músicas para trabalhar': ['música para trabalhar', 'põe uma música de trabalho'], 'músicas calmas': ['música calma', 'música para relaxar', 'quero relaxar com música'], 'músicas animadas': ['música animada', 'me anima com uma música'], 'músicas para treinar': ['música para treinar', 'música de academia'], 'música clássica': ['música clássica', 'toca um clássico'], 'músicas para dormir': ['música para dormir', 'som para dormir'], 'lo-fi': ['toca um lofi', 'coloca lo-fi'], 'sons de chuva': ['som de chuva', 'barulho de chuva'], 'jazz': ['toca um jazz'], 'mpb': ['toca uma mpb'], 'rock': ['toca um rock'], 'samba': ['toca um samba'], 'sertanejo': ['toca um sertanejo'], 'música eletrônica': ['toca uma eletrônica'], 'trilhas sonoras de filmes': ['trilha sonora de filme'], 'músicas de festa': ['música de festa'], 'ruído branco': ['ruído branco']}.items():
    h('buscar ' + q, G, 'Abre no Spotify', 'spotify', q, 0, *d)

G = 'Dia a dia'
h('horas', G, 'Diz a hora', 'hora', '', 0, 'que horas são', 'me diz a hora', 'sabe que horas são', 'horário agora')
h('data', G, 'Diz o dia', 'data', '', 0, 'que dia é hoje', 'qual a data de hoje', 'data de hoje', 'que dia da semana é hoje', 'em que dia estamos', 'que mês é esse')
h('clima', G, 'Clima de agora', 'tempo', '', 0, 'como está o tempo', 'vai chover hoje', 'preciso de guarda-chuva', 'está frio lá fora', 'qual a temperatura', 'previsão do tempo', 'preciso de casaco', 'vai fazer sol')
h('resumo do dia', G, 'Clima, agenda, tarefas e água', 'resumo', '', 0, 'como está meu dia', 'resumo do dia', 'o que eu tenho de tarefa', 'me atualiza', 'me dá um resumo')
h('lembretes', G, 'Mostra o que está agendado', 'lembretes', '', 0, 'meus lembretes', 'o que eu tenho agendado', 'quais são meus compromissos', 'mostra minha agenda', 'quais são meus prazos')
h('videos', G, 'Sugere vídeos dos seus canais', 'videos', '', 3, 'me indica uns vídeos', 'o que eu posso assistir', 'recomenda vídeos', 'quero ver um vídeo', 'sugere um vídeo')
h('descanso', G, 'Pintura em tela cheia com a hora', 'descanso', '', 0, 'modo descanso', 'mostra o relógio grande', 'tela de descanso')
h('beber agua', G, 'Anota um copo de água', 'agua', '', 200, 'bebi água', 'tomei um copo de água', 'bebi um copo', 'anota que bebi água')
for m, d in [(15, ['foco rápido', 'foco curto']), (25, ['começa o foco', 'modo foco', 'quero focar', 'preciso me concentrar', 'hora de trabalhar', 'começa um pomodoro']), (50, ['foco longo', 'foco profundo']), (5, ['pausa de descanso', 'pausa curta', 'intervalo rápido'])]: h('foco de %d minutos' % m, G, '%d minutos no relógio' % m, 'foco', '', m, *d)
h('encerrar foco', G, 'Para o foco', 'foco-fim', '', 0, 'cancela o foco', 'terminei o foco', 'encerra o pomodoro')
h('limpar prateleira', G, 'Esvazia a prateleira de arquivos', 'prateleira-limpa', '', 0, 'limpa a prateleira', 'esvazia a prateleira')

G = 'Pastas e programas'
for a, n, d in [('downloads', 'downloads', ['abre os downloads', 'pasta de downloads', 'o que eu baixei', 'mostra meus downloads']), ('documentos', 'documentos', ['abre os documentos', 'pasta de documentos', 'meus documentos']), ('imagens', 'imagens', ['abre as imagens', 'pasta de imagens', 'abre minhas fotos', 'pasta de fotos']), ('', 'arquivos', ['abre os arquivos', 'explorador de arquivos', 'abre minhas pastas'])]: h('pasta ' + n, G, 'Abre a pasta', 'pasta', a, 0, *d)
for a, d in {'Calculadora': ['abre a calculadora', 'preciso fazer uma conta', 'quero fazer um cálculo'], 'Bloco de Notas': ['abre o bloco de notas', 'quero escrever um texto rápido'], 'Paint': ['abre o paint', 'quero desenhar'], 'Câmera': ['abre a câmera', 'quero me ver na câmera'], 'Ferramenta de Captura': ['abre a ferramenta de captura', 'quero recortar a tela'], 'Gerenciador de Tarefas': ['abre o gerenciador de tarefas', 'o que está pesando no computador'], 'Relógio': ['abre o relógio do windows'], 'Mapa de Caracteres': ['abre o mapa de caracteres', 'quero um símbolo especial'], 'Microsoft Store': ['abre a loja do windows', 'quero instalar um aplicativo'], 'Gravador de Som': ['abre o gravador de som', 'quero gravar minha voz'], 'Spotify': ['abre o spotify', 'abre minhas músicas'], 'WhatsApp': ['abre o whatsapp', 'abre o zap', 'quero mandar mensagem'], 'Claude': ['abre o claude'], 'ChatGPT': ['abre o chatgpt', 'abre o gpt'], 'Visual Studio Code': ['abre o vs code', 'quero programar'], 'Blender': ['abre o blender', 'quero modelar em 3d'], 'Obsidian': ['abre o obsidian', 'abre meu cérebro', 'abre minha galáxia'], 'Figma': ['abre o figma'], 'Discord': ['abre o discord'], 'Steam': ['abre a steam', 'quero jogar']}.items(): h('abrir ' + a, G, 'Abre ' + a, 'app', a, 0, *d)

G = 'Sites'
S = '''YouTube|youtube.com|entra no youtube
Histórico do YouTube|youtube.com/feed/history|abre o histórico do youtube;meu histórico de vídeos
Inscrições do YouTube|youtube.com/feed/subscriptions|abre as inscrições do youtube;meus canais do youtube
Gmail|mail.google.com|abre o gmail;abre meu email;quero ver meus emails;entra no email
Google Agenda|calendar.google.com|abre a agenda do google;abre o calendário
Google Drive|drive.google.com|abre o drive;abre o google drive
Google Docs|docs.google.com|abre o google docs;documento novo no google
Planilhas Google|sheets.google.com|abre as planilhas do google;abre o google sheets
Google Fotos|photos.google.com|abre o google fotos
Google Maps|google.com/maps|abre o mapa;abre o google maps;quero ver o mapa
Google Tradutor|translate.google.com|abre o tradutor;quero traduzir uma coisa
Google Meet|meet.google.com|abre o meet;entra no google meet
Google Keep|keep.google.com|abre o google keep
Instagram|instagram.com|abre o instagram;entra no insta
Facebook|facebook.com|abre o facebook
X|x.com|abre o twitter
TikTok|tiktok.com|abre o tiktok
LinkedIn|linkedin.com|abre o linkedin
Pinterest|pinterest.com|abre o pinterest;quero ver referências
Reddit|reddit.com|abre o reddit
Threads|threads.net|abre o threads
Telegram|web.telegram.org|abre o telegram
Claude no navegador|claude.ai|abre o claude no navegador;claude na web
ChatGPT no navegador|chatgpt.com|abre o chatgpt no navegador
Gemini|gemini.google.com|abre o gemini
Perplexity|perplexity.ai|abre o perplexity
Hugging Face|huggingface.co|abre o hugging face
GitHub|github.com|abre o github;meus repositórios
Stack Overflow|stackoverflow.com|abre o stack overflow
Vercel|vercel.com|abre a vercel
Netlify|netlify.com|abre a netlify
Supabase|supabase.com|abre o supabase
Figma no navegador|figma.com|abre o figma no navegador
Canva|canva.com|abre o canva;quero fazer um post
Behance|behance.net|abre o behance
Dribbble|dribbble.com|abre o dribbble
Notion|notion.so|abre o notion
Trello|trello.com|abre o trello
Kaggle|kaggle.com|abre o kaggle
Google Colab|colab.research.google.com|abre o colab
Power BI|app.powerbi.com|abre o power bi
Looker Studio|lookerstudio.google.com|abre o looker studio
Netflix|netflix.com|abre a netflix;quero ver um filme
Prime Video|primevideo.com|abre o prime video
Disney Plus|disneyplus.com|abre o disney plus
Max|max.com|abre a hbo max
Globoplay|globoplay.globo.com|abre o globoplay
Crunchyroll|crunchyroll.com|abre o crunchyroll;quero ver anime
Twitch|twitch.tv|abre a twitch
Amazon|amazon.com.br|abre a amazon
Mercado Livre|mercadolivre.com.br|abre o mercado livre
Shopee|shopee.com.br|abre a shopee
Magalu|magazineluiza.com.br|abre o magalu
iFood|ifood.com.br|abre o ifood;estou com fome;quero pedir comida
Uber|uber.com|abre o site da uber
Airbnb|airbnb.com.br|abre o airbnb
G1|g1.globo.com|abre as notícias;quais são as notícias;abre o g1
UOL|uol.com.br|abre o uol
BBC Brasil|bbc.com/portuguese|abre a bbc
Globo Esporte|ge.globo.com|abre o globo esporte;notícias de futebol;resultado do jogo
Tecnoblog|tecnoblog.net|notícias de tecnologia
Wikipédia|pt.wikipedia.org|abre a wikipedia
Coursera|coursera.org|abre a coursera
Udemy|udemy.com|abre a udemy
Duolingo|duolingo.com|abre o duolingo;quero praticar inglês
Khan Academy|pt.khanacademy.org|abre a khan academy
Alura|alura.com.br|abre a alura
Speedtest|speedtest.net|abre o site do speedtest
Gov.br|gov.br|abre o gov br
Correios|correios.com.br|abre os correios;rastrear encomenda
Dicionário|dicio.com.br|abre o dicionário
Previsão completa|climatempo.com.br|abre o climatempo'''
for l in S.split('\n'): n, u, d = l.split('|'); h('site ' + n, G, 'Abre ' + n, 'site', u, 0, *d.split(';'))

G = 'Configurações do Windows'
C = '''todas|ms-settings:|abre as configurações;configurações do windows;abre os ajustes do windows
tela|ms-settings:display|configura a tela;ajusta o brilho da tela;muda a resolução;configuração do monitor;muda o brilho
luz noturna|ms-settings:nightlight|liga a luz noturna;a tela está muito azul;luz noturna
som|ms-settings:sound|configura o som;troca a saída de som;muda o fone;configuração de áudio;muda a caixa de som
microfone|ms-settings:sound-devices|configura o microfone;troca o microfone;o microfone não funciona
volume por programa|ms-settings:apps-volume|volume de cada programa;mixer de volume
notificações|ms-settings:notifications|configura as notificações;desliga as notificações;não perturbe
energia|ms-settings:powersleep|configura a energia;tempo para a tela apagar;plano de energia
armazenamento|ms-settings:storagesense|configura o armazenamento;o que está ocupando espaço;sensor de armazenamento
multitarefa|ms-settings:multitasking|configura as janelas lado a lado;configura o alt tab
sobre o computador|ms-settings:about|sobre o computador;qual é a configuração do meu pc;quanta memória meu pc tem instalada
área de transferência|ms-settings:clipboard|histórico da área de transferência;configura o copiar e colar
projetar tela|ms-settings:project|projeta para este computador;espelha a tela aqui
bluetooth|ms-settings:bluetooth|configura o bluetooth;liga o bluetooth;conecta o fone bluetooth;parear bluetooth
impressora|ms-settings:printers|configura a impressora;adiciona uma impressora;a impressora não funciona
mouse|ms-settings:mousetouchpad|configura o mouse;muda a velocidade do mouse
digitação|ms-settings:typing|configura a digitação;corretor automático do windows
usb|ms-settings:usb|configura o usb
wi-fi|ms-settings:network-wifi|configura o wifi;troca de wifi;redes wifi disponíveis;conecta no wifi
cabo de rede|ms-settings:network-ethernet|configura o cabo de rede;configuração da ethernet
vpn|ms-settings:network-vpn|configura a vpn;liga a vpn
proxy|ms-settings:network-proxy|configura o proxy
modo avião|ms-settings:network-airplanemode|modo avião;liga o modo avião
ponto de acesso|ms-settings:network-mobilehotspot|compartilha a internet do computador;ponto de acesso móvel
uso de dados|ms-settings:datausage|quanto de dados eu usei;uso de dados da internet
papel de parede|ms-settings:personalization-background|muda o papel de parede;troca o fundo da tela;troca a pintura
cores|ms-settings:colors|muda a cor do windows;modo escuro;modo claro
tela de bloqueio|ms-settings:lockscreen|muda a tela de bloqueio
temas|ms-settings:themes|troca o tema do windows
barra de tarefas|ms-settings:taskbar|configura a barra de tarefas
menu iniciar|ms-settings:personalization-start|configura o menu iniciar
fontes|ms-settings:fonts|fontes instaladas;configura as fontes
aplicativos|ms-settings:appsfeatures|aplicativos instalados;lista de programas instalados;quero desinstalar um programa
programas padrão|ms-settings:defaultapps|muda o navegador padrão;programas padrão
início automático|ms-settings:startupapps|programas que abrem com o windows;o que abre sozinho quando ligo o pc;configura a inicialização
minha conta|ms-settings:yourinfo|configura minha conta do windows;muda minha foto do windows
entrada e senha|ms-settings:signinoptions|muda a senha do windows;configura o pin;opções de entrada
data e hora|ms-settings:dateandtime|acerta o relógio do windows;configura a data e hora
idioma|ms-settings:regionlanguage|muda o idioma;troca o idioma do teclado;idioma do windows
modo jogo|ms-settings:gaming-gamemode|modo jogo;liga o modo jogo
barra de jogo|ms-settings:gaming-gamebar|configura a barra de jogo
tamanho do texto|ms-settings:easeofaccess-display|aumenta a letra;a letra está pequena;aumenta o tamanho do texto
lupa|ms-settings:easeofaccess-magnifier|configura a lupa;amplia a tela com a lupa
legendas|ms-settings:easeofaccess-closedcaptioning|configura as legendas do windows;legenda ao vivo
permissão do microfone|ms-settings:privacy-microphone|quem usa meu microfone;permissões do microfone;privacidade do microfone
permissão da câmera|ms-settings:privacy-webcam|quem usa minha câmera;permissões da câmera
localização|ms-settings:privacy-location|configura a localização
atualizações|ms-settings:windowsupdate|atualiza o windows;tem atualização do windows;verifica as atualizações
segurança|ms-settings:windowsdefender|segurança do windows;verifica se tem vírus;abre o antivírus
recuperação|ms-settings:recovery|recuperação do windows;restaurar o windows
ativação|ms-settings:activation|o windows está ativado
encontrar dispositivo|ms-settings:findmydevice|encontrar meu dispositivo
solução de problemas|ms-settings:troubleshoot|solução de problemas do windows;conserta um problema do windows
área de trabalho remota|ms-settings:remotedesktop|acesso remoto;área de trabalho remota'''
for l in C.split('\n'): n, u, d = l.split('|'); h('configurar ' + n, G, 'Abre a tela de ' + n, 'config', u, 0, *d.split(';'))

G = 'Conversa'
for id, fala, *d in [
 ('ajuda', None, 'o que você sabe fazer', 'o que você faz', 'ajuda', 'me ajuda', 'quais são suas habilidades', 'o que posso te pedir', 'como você funciona'),
 ('oi', 'Oi! Estou por aqui.|Opa, fala comigo.|Oi, tudo certo por aqui.', 'oi', 'olá', 'e aí', 'opa', 'fala'),
 ('tudo bem', 'Tudo ótimo por aqui. E com você?|Firme e forte, grudada na borda.', 'tudo bem', 'como você está', 'tudo certo com você', 'como vai'),
 ('obrigado', 'De nada!|Sempre que precisar.|Imagina.', 'obrigado', 'valeu', 'muito obrigado', 'brigado'),
 ('tchau', 'Até já.|Vou ficar aqui em cima.|Até mais!', 'tchau', 'até mais', 'até amanhã', 'falou'),
 ('quem e voce', 'Sou a Íris. Moro na borda de cima da sua tela.', 'quem é você', 'qual é o seu nome', 'como você se chama'),
 ('quem te fez', 'Você me imaginou e o Claude me montou.', 'quem te fez', 'quem te criou'),
 ('gratis', 'De graça, e quase tudo roda dentro do seu computador.', 'você é de graça', 'você custa dinheiro'),
 ('me ouve', 'Fico atenta só ao meu nome. Quando você diz “Íris”, eu ouço o pedido. Nada é gravado, e “para de me ouvir” me desliga.', 'você fica me ouvindo', 'você está me ouvindo o tempo todo', 'você grava minha voz'),
 ('piada', 'O que o computador foi fazer no médico? Estava com vírus.|Por que o livro de matemática vivia triste? Tinha muitos problemas.|O que o zero disse para o oito? Belo cinto!|Qual é o café mais perigoso? O ex-presso.|O que a impressora falou para a outra? Essa folha é sua ou é impressão minha?', 'conta uma piada', 'me faz rir', 'fala uma piada', 'conta outra piada', 'quero rir'),
 ('moeda', 'Deu cara.|Deu coroa.', 'cara ou coroa', 'joga uma moeda'),
 ('dado', 'Deu 1.|Deu 2.|Deu 3.|Deu 4.|Deu 5.|Deu 6.', 'joga um dado', 'rola um dado'),
 ('sim ou nao', 'Sim.|Não.|Vai com tudo.|Melhor esperar.|Dorme e decide amanhã.', 'decide por mim', 'sim ou não', 'devo ou não devo'),
 ('motivacao', 'Um passo de cada vez. O próximo já conta.|A Capela Sistina levou quatro anos. Você está indo bem.|Feito hoje vale mais que perfeito um dia.', 'me motiva', 'estou desanimado', 'me dá uma motivação', 'estou com preguiça'),
 ('cansado', 'Então para cinco minutos. Eu fico de olho aqui.|Respira, bebe uma água e volta depois.', 'estou cansado', 'que dia cansativo', 'estou exausto'),
 ('elogio', 'Assim eu fico sem graça.|Obrigada! Você tem bom gosto.', 'você é muito boa', 'gostei de você', 'você é linda', 'mandou bem', 'bom trabalho'),
 ('bravo', 'Desculpa. Fala de outro jeito que eu tento de novo.', 'você errou', 'não era isso', 'você não entendeu'),
 ('curiosidade', 'Michelangelo pintou o teto da Sistina em pé, não deitado.|Um polvo tem três corações.|O primeiro mouse de computador era de madeira.|O mel praticamente não estraga.', 'me conta uma curiosidade', 'fala uma coisa interessante', 'me ensina alguma coisa')]:
    h(id, G, 'Responde', 'ajuda' if fala is None else 'fala', fala or '', 0, *d)

import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'mais-hab.py'), encoding='utf-8').read())
assert not [d for x in H for d in x['diz'] if d.startswith('para ')]  # 'para' também é preposição e some na comparação
assert len({x['id'] for x in H}) == len(H)
open(sys.argv[1] + '/habilidades.json', 'w', encoding='utf-8', newline='\n').write('[\n' + ',\n'.join(json.dumps(x, ensure_ascii=False) for x in H) + '\n]\n')
open(sys.argv[2], 'w', encoding='utf-8', newline='\n').write('\n'.join(d for x in H for d in x['diz']) + '\n')
json.dump([[d, x['faz'], x['alvo'], x['num']] for x in H for d in x['diz']], open(sys.argv[2] + '.json', 'w', encoding='utf-8'), ensure_ascii=False)
print(len(H), 'habilidades,', sum(len(x['diz']) for x in H), 'jeitos de pedir')
