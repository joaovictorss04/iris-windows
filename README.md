# Íris

**Uma assistente de voz para Windows que mora no topo da tela.** Uma barrinha preta com dois olhos: você fala em português, do seu jeito, e ela age no computador. A voz e a IA rodam no seu próprio PC, de graça.

![A Íris ouvindo um pedido](imagens/ouvindo.png)

> [!WARNING]
> **A Íris está em beta. Não é um produto pronto.**
>
> Ela foi testada num único computador. Pode entender errado, clicar no lugar errado, travar ou nem abrir no seu PC. Antes de testar, salve o que estiver aberto, e não a use em nada importante por enquanto.
>
> Quebrou? [Conte o que aconteceu](../../issues/new). É assim que ela melhora.

## Instalar

Precisa de **Windows 10 ou 11 de 64 bits**. O resto o instalador baixa, perguntando antes.

1. [Baixe o ZIP](../../archive/refs/heads/main.zip) e extraia numa pasta.
2. Dê dois cliques em **`INSTALAR.cmd`**.
3. Leia o aviso de beta, confirme e responda às perguntas. Quando terminar, olhe para o topo da tela.

O instalador monta o programa na hora, a partir do código, com o compilador que já vem no Windows. Você escolhe até onde ir:

| Etapa | O que você ganha | Download | Precisa de |
|---|---|---|---|
| **1. Programa** | Painel, lembretes, janelas, música, clima e os pedidos da lista, escrevendo | nada | só o Windows |
| **2. Ouvido** (Whisper) | Falar com ela, sem o áudio sair do PC | cerca de 1 GB | funciona sem placa de vídeo; com uma NVIDIA é bem mais rápido |
| **3. IA local** (Qwen3-VL 8B) | Conversa livre, pesquisa, tarefas de vários passos | cerca de 6 GB | recomendo placa de vídeo com 8 GB ou mais |

Prefere o terminal?

```powershell
git clone https://github.com/joaovictorss04/iris-windows.git
cd iris-windows
.\INSTALAR.cmd -SoBasico   # só a etapa 1
.\INSTALAR.cmd -Tudo       # as três, sem perguntar
.\INSTALAR.cmd -Conferir   # mostra o que está pronto e o que falta
```

## Primeiros pedidos

Aperte **Ctrl+Alt+G**, clique na barrinha ou chame **"Íris"**.

- "abre a calculadora"
- "mostra minhas janelas abertas"
- "me lembra daqui a dez minutos de beber água"
- "toca um lo-fi" (com o Spotify instalado)
- "clica no terceiro vídeo" (com o YouTube aberto)
- "quando eu disser cinema, abre o YouTube", e ela aprende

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

O áudio, a memória das conversas e a IA ficam no seu computador, na pasta `%USERPROFILE%\Iris`. Alguns pedidos precisam da internet e falam direto com estes serviços:

| Para | Serviço | O que vai |
|---|---|---|
| Clima e nome da cidade | Open-Meteo, BigDataCloud | sua posição, arredondada |
| Pesquisa e vídeos | Google, DuckDuckGo, YouTube | o que você pediu |
| Letra e dados de música | LRCLIB, Deezer | nome da música e do artista |
| Câmbio e teste de internet | Frankfurter, Cloudflare | só a consulta |
| E-mail, se você conectar | o seu provedor | a senha de app fica trancada pelo Windows no seu PC |
| IA na nuvem, **só se você tiver uma chave** | Anthropic (`ANTHROPIC_API_KEY`) | o pedido daquela tarefa |

A posição do Windows é consultada quando ela abre. Para fixar outra cidade, diga "minha cidade é Recife". Para ela não guardar conversas, diga "não guarda nossas conversas".

## Se der problema

**O antivírus barrou.** O Microsoft Defender já marcou versões anteriores como `Bearfoos.A!ml`, uma detecção automática que parece ser alarme falso: a Íris lê a tela, move o mouse e usa o teclado, como um programa malicioso também faria. O repositório não traz nenhum `.exe`, e todo o código está em [`Iris/codigo`](Iris/codigo) para você conferir. Se não se sentir seguro, não libere.

**Ela não me ouve.** Confira o microfone padrão em *Configurações → Sistema → Som → Entrada* e rode `INSTALAR.cmd -Conferir`. O roteiro em [TESTE-MICROFONE.md](TESTE-MICROFONE.md) ajuda a achar o que ela erra.

**Quero tirar do início do Windows:**

```powershell
powershell -ExecutionPolicy Bypass -File "$env:USERPROFILE\Iris\instalar.ps1" -Tirar
```

Para remover de vez, faça isso, feche a Íris e apague a pasta `%USERPROFILE%\Iris`. O Python, o llama.cpp e os modelos do Whisper (em `%USERPROFILE%\.cache\huggingface`) saem à parte.

## Por dentro

Cerca de 18 mil linhas de C# e WPF, sem nenhuma biblioteca de terceiros no programa, mais o Whisper em Python e o Qwen3-VL no llama.cpp.

```
sua voz → Whisper → regras e habilidades → ação no Windows
                        └ não reconheceu → Qwen3-VL local → ferramentas → ação
```

| Pasta | O que tem |
|---|---|
| [`Iris/`](Iris) | código, instaladores, habilidades e configuração |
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
