#!/bin/sh
# Confere se o código C# compila, fora do Windows (numa sessão na nuvem, por exemplo). Não gera um Iris.exe que funcione.
# Precisa do .NET SDK (apt-get install dotnet-sdk-8.0). Usa as peças de referência do .NET Framework 4.8 e a regra do C# 5.
# As partes do Windows que não existem fora dele (fala, mídia) são só imitadas em WinRT.cs, então Ouvido.cs, Janela.cs, Chamado.cs e Local.cs
# sempre mostram uns erros a mais: compare com o que aparecia antes da mudança. Erros em outros arquivos são de verdade.
cd "$(dirname "$0")" && dotnet build -nologo -v q 2>&1 | grep -E "error" | sed -E 's#.*/([A-Za-z]+\.cs)\(#\1(#; s/ \[.*//' | sort -u
