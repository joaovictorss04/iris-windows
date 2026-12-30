# Íris

**Uma assistente de voz para Windows que mora no topo da tela.** Uma barrinha preta com dois olhos: você fala em português, do seu jeito, e ela age no computador: abre programas, monta planilhas no Excel, modela objetos no Blender, pesquisa, toca música e lembra do que você pediu.

Ela usa **IA generativa** rodando no seu próprio PC, de graça e sem mensalidade.

![A Íris ouvindo um pedido](imagens/ouvindo.png)

> [!WARNING]
> **A Íris está em beta. Não é um produto pronto.**
>
> Ela foi testada num único computador. Pode entender errado, clicar no lugar errado, travar ou nem abrir no seu PC. Antes de testar, salve o que estiver aberto, e não a use em nada importante por enquanto.
>
> Quebrou? [Conte o que aconteceu](../../issues/new). É assim que ela melhora.

## Apoie o projeto

<img src="imagens/pix.png" alt="QR Code do Pix para apoiar a Íris" width="170" align="right">

A Íris é grátis e feita por uma pessoa só. Se ela te ajudou, ou se você quer vê-la crescer, **contribua com o valor que quiser, por Pix**: aponte o aplicativo do seu banco para o QR Code ou copie a chave aleatória:

```text
b4cd1182-c346-4d15-9862-d4c9480f1ac3
```

Não pode ajudar com dinheiro? Uma estrela no repositório e um relato do que quebrou ajudam muito.

<br clear="right">

## Instalar

Precisa de **Windows 10 ou 11 de 64 bits**. Não pede senha de administrador.

1. Baixe o **`Instalar-Iris.exe`** na [página de versões](../../releases) e abra.
2. Leia o aviso de beta, escolha a pasta e o que instalar. Ele baixa o resto e mostra o andamento.
3. Quando terminar, olhe para o topo da tela.

**O Windows vai avisar "O Windows protegeu o computador".** Isso acontece porque o instalador não tem assinatura digital, que é paga. Para continuar, clique em *Mais informações* e em *Executar assim mesmo*. Se preferir não confiar num `.exe`, monte você mesmo, logo abaixo.

### O que o seu computador precisa ter

Você escolhe até onde ir. **Num computador mais simples, instale só o programa, ou o programa com a voz.**

| Parte | O que você ganha | Espaço em disco | Memória (RAM) | Placa de vídeo |
|---|---|---|---|---|
| **1. Programa** | Painel, lembretes, janelas, música, clima e os pedidos da lista, escrevendo | cerca de 10 MB | 4 GB | não precisa |
| **2. Voz** (Whisper) | Falar com ela, sem o áudio sair do PC | cerca de 1 GB | 8 GB | não precisa; com uma NVIDIA fica bem mais rápido e pode usar o modelo maior (mais 2,8 GB) |
| **3. IA local** (Qwen3-VL 8B) | Conversa livre, Blender, textos, tarefas de vários passos | cerca de 6 GB | 16 GB, e de preferência um SSD | recomendo 8 GB de memória de vídeo ou mais; sem placa ela responde, mas bem devagar |

Completa, ela ocupa perto de **7 GB**; com o modelo de voz maior, perto de 10 GB. A memória recomendada é uma estimativa minha, a partir do que medi: se rodar bem (ou mal) no seu PC, [me conte](../../issues/new).

### É seguro? Tem vírus?

**Não tem vírus, propaganda, mineração nem coleta dos seus dados.** O pouco que vai para a internet está listado em [Privacidade](#privacidade). E você não precisa acreditar só na minha palavra:

- **Todo o código está aqui**, aberto, para qualquer pessoa conferir.
- **O instalador é montado a partir deste código** e testado num Windows limpo pelo [GitHub Actions](.github/workflows/instalador.yml), onde também passa pelo Microsoft Defender. Na versão atual, ele não encontrou nada.
- **Não pede senha de administrador** e se remove pelo próprio Windows, como qualquer programa.
- **Pergunta antes** do que é sério: apagar, desinstalar, mexer em contas, enviar e-mail.

O que eu não posso prometer é que ela não erre: é uma beta e mexe no mouse e no teclado. Por isso, salve o que estiver aberto antes de testar.

### Montar a partir do código

[Baixe o ZIP](../../archive/refs/heads/main.zip), extraia e dê dois cliques em **`INSTALAR.cmd`**. Ele monta o programa na hora, com o compilador que já vem no Windows, e pergunta o que baixar. Pelo terminal:

```powershell
git clone https://github.com/joaovictorss04/iris-windows.git
cd iris-windows
.\INSTALAR.cmd -SoBasico   # só o programa
.\INSTALAR.cmd -Tudo       # as três, sem perguntar
.\INSTALAR.cmd -Conferir   # mostra o que está pronto e o que falta
```

## Primeiros pedidos

Aperte **Ctrl+Alt+G**, clique na barrinha ou chame **"Íris"**.

**Trabalho e análise**

- "monta uma planilha de vendas": cria o arquivo do Excel com colunas, fórmulas e total
- "monta um plano para comprar uma casa de 300 mil com entrada de 60 mil guardando 2 mil por mês": as contas são fórmulas, então mudou um valor, tudo recalcula
- "soma essa coluna", "cria um gráfico", "quem vendeu mais nessa planilha?" (com o Excel aberto)
- "monta uma apresentação sobre energia solar", "escreve um relatório no Word sobre El Niño"
- "faz uma pesquisa sobre energia solar", "pesquisa a fundo: por que o café ficou tão caro?"
- "arruma a base de vendas e monta o painel no Power BI"

**Criação**

- "modela uma cadeira no Blender": a IA escreve o código do modelo, testa num Blender escondido, corrige os próprios erros e abre pronto
- "circula o botão de salvar em vermelho": ela desenha por cima da tela

**Dia a dia**

- "mostra minhas janelas abertas", "clica no terceiro vídeo"
- "pesquisa no LinkedIn vagas de inteligência artificial das últimas 30 horas", depois "só as remotas" e "abre a segunda": ela usa o filtro do próprio site e lê a lista
- "qual a máxima hoje?", "e a mínima?"
- "seleciona a opção A": escolhe numa pergunta aberta na tela
- "toca um lo-fi" (com o Spotify instalado), e ela ouve você mesmo com música tocando
- "me lembra daqui a dez minutos de beber água"
- "quando eu disser cinema, abre o YouTube", e ela aprende

Blender, Excel e textos longos ficam melhores com a parte 3 instalada, e precisam do programa correspondente no seu PC.

São 416 habilidades em [`habilidades.json`](Iris/habilidades.json). O guia completo está em [COMANDOS.md](COMANDOS.md).

| | |
|---|---|
| ![Painel com o dia, a música e o clima](imagens/painel.png) | ![Lembretes e tarefas](imagens/lembretes.png) |

![As janelas abertas, em grade](imagens/telas.png)

## O que ela pergunta antes

- **Faz direto:** abrir, som, música, foco, lembretes, fechar uma janela.
- **Só com o seu sim:** desinstalar, apagar, organizar pastas, fechar tudo, desligar, mexer em contas e enviar mensagem ou e-mail.
- **Nunca:** escrever em campo de senha.

## Privacidade

O áudio, a memória das conversas e a IA ficam no seu computador. Alguns pedidos precisam da internet e falam direto com estes serviços:

| Para | Serviço | O que vai |
|---|---|---|
| Clima e nome da cidade | Open-Meteo, BigDataCloud | sua posição, arredondada |
| Pesquisa e vídeos | Google, DuckDuckGo, YouTube e as páginas que ela lê para responder | o que você pediu |
| Vagas, produtos e outras buscas com filtro | o site que você citou: LinkedIn, Indeed, Gupy, Mercado Livre, Amazon, OLX, Shopee, GitHub, Reddit e outros | só as palavras da busca e os filtros |
| Perguntar para outra IA, **só se você pedir** | ChatGPT, Claude, Gemini, Copilot, Perplexity | a pergunta que você mandou fazer |
| Temperatura do mundo | Copernicus, ECMWF, Met Office | só a consulta |
| Letra e dados de música | LRCLIB, Deezer | nome da música e do artista |
| Câmbio e teste de internet | Frankfurter, Cloudflare | só a consulta |
| E-mail, se você conectar | o seu provedor | a senha de app fica trancada pelo Windows no seu PC |
| IA na nuvem, **só se você tiver uma chave** | Anthropic (`ANTHROPIC_API_KEY`) | o pedido daquela tarefa |

Na primeira vez, o Windows pode perguntar se ela pode ver a sua localização: é só para o clima, e você pode dizer não. Para fixar outra cidade, diga "minha cidade é Recife". Para ela não guardar conversas, diga "não guarda nossas conversas".

## Se der problema

**O antivírus barrou.** O Microsoft Defender já marcou versões anteriores como `Bearfoos.A!ml`, uma detecção automática que parece ser alarme falso: a Íris lê a tela, move o mouse e usa o teclado, como um programa malicioso também faria. Todo o código está em [`Iris/codigo`](Iris/codigo) para você conferir, e o instalador é montado e testado num Windows limpo pelo [GitHub Actions](.github/workflows/instalador.yml). Se não se sentir seguro, não libere.

**Ela não me ouve.** Rode o instalador de novo e veja se a parte de voz está marcada. Confira o microfone padrão em *Configurações → Sistema → Som → Entrada*. O roteiro em [TESTE-MICROFONE.md](TESTE-MICROFONE.md) ajuda a achar o que ela erra.

**A voz ou a IA não baixou.** Rode o instalador de novo: ele continua de onde parou. O motivo fica em `instalacao.log`, na pasta da Íris.

**Quero tirar do início do Windows.** Rode o instalador de novo e desmarque *Abrir a Íris junto com o Windows*.

**Quero remover.** *Configurações → Aplicativos → Íris → Desinstalar*. Ele pergunta se você quer apagar também lembretes e conversas. Se instalou pelo `INSTALAR.cmd`, rode `powershell -ExecutionPolicy Bypass -File "$env:USERPROFILE\Iris\instalar.ps1" -Tirar`, feche a Íris e apague a pasta `%USERPROFILE%\Iris`. O Python, o llama.cpp e os modelos do Whisper (em `%USERPROFILE%\.cache\huggingface`) saem à parte.

## Por dentro

| Em números | |
|---|---|
| Código | 20.813 linhas de C# e WPF, em 112 módulos e mais de 1.800 funções |
| Habilidades | 416, com mais de 900 jeitos de pedir |
| Ferramentas que a IA pode chamar | 47 |
| IA local | Qwen3-VL, 8 bilhões de parâmetros |
| Bibliotecas de terceiros no programa | nenhuma |

```
sua voz → Whisper → regras e habilidades → ação no Windows
                        └ não reconheceu → Qwen3-VL local → ferramentas → ação
```

**Que tipo de IA é essa?**

- **Generativa e multimodal:** o Qwen3-VL lê texto e imagem, conversa, escreve e decide o próximo passo. Roda no llama.cpp, quantizado em 4 bits para caber numa placa de vídeo comum.
- **Reconhecimento de fala:** o Whisper é uma rede neural que transforma áudio em texto. Roda pelo faster-whisper, com detecção de voz para saber quando você terminou.
- **Estatística por baixo:** os dois funcionam prevendo a palavra mais provável. Mas a Íris não é uma "IA preditiva" no sentido de prever vendas ou risco.

**Como foi construída**

- **Híbrida:** primeiro um motor de regras em português, que responde na hora e sempre igual. A IA só entra no que ele não reconhece.
- **Agente com ferramentas (*function calling*):** a IA escolhe entre 47 ações, executa uma, olha o resultado e decide a seguinte. Dá para pausar, corrigir e continuar no meio.
- **Visão da tela:** lê botões e campos pela acessibilidade do Windows (UI Automation) e só usa imagem quando precisa.
- **Código que se corrige:** no Blender, a IA escreve um script em Python, o programa barra comandos perigosos, testa em segundo plano e devolve o erro para ela consertar, até três vezes.
- **Office por dentro:** conversa com Excel, Word e PowerPoint por COM, e monta arquivos `.xlsx`, `.docx` e `.pptx` sem biblioteca externa.
- **Travas no código, não na IA:** o que é sério pede o seu sim, e quem decide isso é o programa. Texto vindo da internet é tratado como dado, nunca como ordem.
- **Entrega:** instalador em Inno Setup, montado e testado do zero num Windows limpo a cada mudança.

| Pasta | O que tem |
|---|---|
| [`Iris/`](Iris) | código, habilidades, configuração e downloads |
| [`instalador/`](instalador) | o instalador com janela (Inno Setup) e as provas dele |
| [`Windows/`](Windows) | papel de parede e cores do Windows, com o desfazer (opcional) |
| [`Cérebro/`](Cérebro), [`Galáxia/`](Galáxia) | dois cofres do Obsidian com plugins próprios (opcional) |
| [`prototipo/`](prototipo) | o protótipo interativo que veio antes do programa |
| [`testes/`](testes) | frases, vozes sintéticas e roteiros de tela |

Mudou o código? Remonte com `powershell -NoProfile -ExecutionPolicy Bypass -File Iris\codigo\montar.ps1`. O compilador do Windows aceita só C# 5. Para ensinar um jeito novo de pedir algo que ela já faz, basta editar o `habilidades.json`.

O que vem depois está em [PROXIMOS.md](PROXIMOS.md).

## Licença

[MIT](LICENSE): pode usar, modificar e distribuir, mantendo o aviso de autoria. O Whisper, o Qwen3-VL, o llama.cpp e o Python são baixados à parte e têm as próprias licenças. Os logotipos de outros programas são marcas dos seus donos.

---

Feita por [João Victor da Silva](https://github.com/joaovictorss04), com ajuda do Claude Code.
